using PandinhaX.Core;
using PandinhaX.Infrastructure;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.EditorTools
{
    public static partial class PandinhaSceneBuilder
    {
        private static PandaPoseBinding Pose(string id, params string[] paths)
        {
            var frames = new Sprite[paths.Length];
            for (int i=0;i<paths.Length;i++) frames[i]=Import(Art+"Panda/"+paths[i]+".png",true);
            return new PandaPoseBinding { id=id, frames=frames };
        }

        private static PandaEffectBinding Effect(string id, params string[] paths)
        {
            var frames = new Sprite[paths.Length];
            for (int i=0;i<paths.Length;i++) frames[i]=Import(Art+"VFX/"+paths[i]+".png",true);
            return new PandaEffectBinding { id=id, frames=frames };
        }

        private static void BuildAnimations(GameObject controllers, Transform controls, Image panda, Sprite neutral,
            OutfitSpriteBinding[] outfits, UnitySaveController saves, UnityOpeningController opening)
        {
            var animator=controllers.AddComponent<UnityPandaAnimator>();
            var vfx=controllers.AddComponent<UnityPandaVfx>();
            Bind(animator,"saves",saves,"opening",opening,"panda",panda,"neutral",neutral);
            var poses=new[] {
                Pose("blink","olhos/fechados"),
                Pose("tired","expressoes/sonolento"),
                Pose("sad","expressoes/triste_chorando"),
                Pose("concerned","expressoes/pensativo"),
                Pose("happy","acoes/joinha_duplo","acoes/aceno_feliz_mao_cintura"),
                Pose("wave","acoes/aceno_sorriso","acoes/aceno_em_movimento"),
                Pose("dance","danca/braco_perna_elevados","danca/equilibrio_perna_elevada_01")
            };
            var so=new SerializedObject(animator);
            var list=so.FindProperty("poses");list.arraySize=poses.Length;
            for(int i=0;i<poses.Length;i++)
            {
                var el=list.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("id").stringValue=poses[i].id;
                var f=el.FindPropertyRelative("frames");f.arraySize=poses[i].frames.Length;
                for(int j=0;j<poses[i].frames.Length;j++) f.GetArrayElementAtIndex(j).objectReferenceValue=poses[i].frames[j];
            }
            list=so.FindProperty("outfits");list.arraySize=outfits.Length;
            for(int i=0;i<outfits.Length;i++)
            {
                var el=list.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("id").stringValue=outfits[i].id;
                el.FindPropertyRelative("sprite").objectReferenceValue=outfits[i].sprite;
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            var effects=new[] {
                Effect("hearts","coracoes_com_brilho","coracao_com_aura"),
                Effect("water","respingos_de_agua_01","respingos_de_agua_02"),
                Effect("bubbles","bolhas_de_sabao_01","bolhas_de_sabao_02"),
                Effect("sparkle","brilho_dourado_01","brilho_dourado_02"),
                Effect("stars","estrela_radiante","estrelas_douradas")
            };
            var layer=Box(controls,"Panda VFX",.23f,.27f,.77f,.84f);
            var slots=new Image[4];
            for(int i=0;i<4;i++)
            {
                float x=(i%2)*.68f;
                float y=(i/2)*.52f;
                slots[i]=ImageAt(layer.transform,"Effect "+i,null,x,y,x+.32f,y+.48f);
                slots[i].enabled=false;
            }
            Bind(vfx,"saves",saves,"opening",opening);
            so=new SerializedObject(vfx);
            list=so.FindProperty("slots");list.arraySize=slots.Length;
            for(int i=0;i<slots.Length;i++) list.GetArrayElementAtIndex(i).objectReferenceValue=slots[i];
            list=so.FindProperty("effects");list.arraySize=effects.Length;
            for(int i=0;i<effects.Length;i++)
            {
                var el=list.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("id").stringValue=effects[i].id;
                var f=el.FindPropertyRelative("frames");f.arraySize=effects[i].frames.Length;
                for(int j=0;j<effects[i].frames.Length;j++) f.GetArrayElementAtIndex(j).objectReferenceValue=effects[i].frames[j];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
