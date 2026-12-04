using System;
using System.Collections.Generic;

namespace PandinhaX.Core
{
    // Caminhos relativos para o futuro importador Unity. Não carregar Assets
    // diretamente no runtime. Cada traje é um sprite de corpo inteiro.
    public sealed class WardrobeService
    {
        public const string DefaultOutfit = "default";
        private readonly GameSave save;
        private readonly ItemCatalog catalog;
        private const string Root = "Assets/PandinhaX/Art/Panda/";
        private static readonly Dictionary<string, string> Variants = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "astronauta|surprised", "admirado" },
            { "casual|surprised", "surpreso" },
            { "cozinheiro|nauseous", "enjoado" },
            { "futebol|sad", "triste" },
            { "inverno|cold", "sentindo_frio" },
            { "ninja|scared", "assustado" },
            { "pirata|wink", "piscando" },
            { "super_heroi|angry", "bravo" },
            { "surfista|sleepy", "bocejando" },
            { "terno|embarrassed", "envergonhado" }
        };

        public WardrobeService(GameSave save, ItemCatalog catalog)
        {
            this.save = save ?? throw new ArgumentNullException(nameof(save));
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        }

        public string Equipped { get { return save.EquippedOutfit; } }

        public bool Owns(string id)
        {
            if (id == DefaultOutfit) return true;
            var item = catalog.Find(id);
            return item != null && item.Kind == ItemKind.Outfit && save.Inventory.QuantityOf(id) > 0;
        }

        // Comprar e equipar são operações distintas; prévia não muda o save.
        public EconomyResult Equip(string id)
        {
            if (id != DefaultOutfit)
            {
                var item = catalog.Find(id);
                if (item == null) return EconomyResult.UnknownItem;
                if (item.Kind != ItemKind.Outfit) return EconomyResult.WrongAction;
                if (!Owns(id)) return EconomyResult.NotOwned;
            }
            if (save.Panda.Sleeping) return EconomyResult.Sleeping;
            save.EquippedOutfit = id;
            return EconomyResult.Success;
        }

        public string PreviewSpritePath(string id, string expression = null)
        {
            if (id == DefaultOutfit) return Root + "base/frente_bracos_relaxados.png";
            var item = catalog.Find(id);
            if (item == null || item.Kind != ItemKind.Outfit) return null;
            string file;
            if (!Variants.TryGetValue(id + "|" + expression, out file)) file = "principal";
            return Root + "roupas/" + id + "/" + file + ".png";
        }

        public string EquippedSpritePath(string expression = null)
        {
            // Fallback sempre preserva o traje; não troca para um Panda sem roupa.
            return PreviewSpritePath(Equipped, expression) ?? PreviewSpritePath(DefaultOutfit);
        }
    }
}
