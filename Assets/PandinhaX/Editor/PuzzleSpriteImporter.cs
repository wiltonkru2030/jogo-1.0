using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace PandinhaX.Editor
{
    // Configura exclusivamente os PNGs do puzzle. Não altera sprites compartilhados.
    public static class PuzzleSpriteImporter
    {
        private const string Root = "Assets/PandinhaX/Art/Puzzle/Icons";

        [MenuItem("Pandinha X/Puzzle/Configurar sprites")]
        public static void Configure()
        {
            var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { Root })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => p.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                    && !p.EndsWith("/previa.png", StringComparison.OrdinalIgnoreCase))
                .Distinct().ToArray();
            int configured = 0, failed = 0;
            foreach (var path in paths)
            {
                try
                {
                    var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (importer == null) throw new InvalidOperationException("TextureImporter ausente");
                    bool changed = importer.textureType != TextureImporterType.Sprite
                        || importer.spriteImportMode != SpriteImportMode.Single
                        || importer.alphaSource != TextureImporterAlphaSource.FromInput
                        || !importer.alphaIsTransparency || importer.mipmapEnabled
                        || importer.wrapMode != TextureWrapMode.Clamp
                        || importer.filterMode != FilterMode.Bilinear
                        || importer.textureCompression != TextureImporterCompression.Uncompressed
                        || importer.maxTextureSize != 256
                        || !Mathf.Approximately(importer.spritePixelsPerUnit, 100f);
                    if (changed)
                    {
                        importer.textureType = TextureImporterType.Sprite;
                        importer.spriteImportMode = SpriteImportMode.Single;
                        importer.alphaSource = TextureImporterAlphaSource.FromInput;
                        importer.alphaIsTransparency = true;
                        importer.mipmapEnabled = false;
                        importer.wrapMode = TextureWrapMode.Clamp;
                        importer.filterMode = FilterMode.Bilinear;
                        importer.textureCompression = TextureImporterCompression.Uncompressed;
                        importer.maxTextureSize = 256;
                        importer.spritePixelsPerUnit = 100f;
                        importer.SaveAndReimport();
                    }
                    if (AssetDatabase.LoadAssetAtPath<Sprite>(path) == null)
                        throw new InvalidOperationException("Sprite não encontrado após importação");
                    configured++;
                }
                catch (Exception error)
                {
                    failed++;
                    Debug.LogError($"Puzzle: {path}: {error.Message}");
                }
            }
            Debug.Log($"Puzzle: {configured} sprites configurados; {failed} falhas; {paths.Length} encontrados (esperado: 48). A qualidade visual ainda requer revisão.");
        }
    }
}
