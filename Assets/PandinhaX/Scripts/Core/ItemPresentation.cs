using System;
using System.Collections.Generic;

namespace PandinhaX.Core
{
    // IDs de domínio não dependem do nome do arquivo. Cupcake ainda sem arte.
    public static class ItemPresentation
    {
        private const string Root = "Assets/PandinhaX/Art/";
        private static readonly Dictionary<string, string> Art = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            {"apple","Food/maca"}, {"bamboo","Food/brotos_de_bambu"}, {"banana","Food/banana"},
            {"strawberry","Food/morango"}, {"watermelon","Food/melancia"}, {"grapes","Food/uva"},
            {"carrot","Food/cenoura"}, {"broccoli","Food/brocolis"}, {"corn","Food/milho"},
            {"salad","Food/salada"}, {"burger","Food/hamburguer"}, {"pizza","Food/pizza"},
            {"fries","Food/batata_frita"}, {"sandwich","Food/sanduiche"}, {"pasta","Food/macarrao"},
            {"donut","Food/donut_rosa"}, {"ice_cream","Food/sorvete_duplo"},
            {"chocolate","Food/chocolate"}, {"cake","Food/bolo_de_morango"},
            {"water","Drinks/agua"}, {"milk","Drinks/leite"}, {"orange_juice","Drinks/suco_de_laranja"},
            {"milkshake","Drinks/milkshake_de_morango"}, {"bamboo_juice","Drinks/bebida_de_bambu"},
            {"soap","Hygiene/sabonete"}, {"shampoo","Hygiene/shampoo"}, {"sponge","Hygiene/esponja"},
            {"toothbrush","Hygiene/escova_de_dentes"}, {"toothpaste","Hygiene/pasta_de_dentes"},
            {"towel","Hygiene/toalha"}, {"hair_dryer","Hygiene/secador_de_pelos"}, {"bath_foam","Hygiene/espuma_de_banho"},
            {"ball","Toys/bola"}, {"teddy_bear","Toys/ursinho"}, {"toy_car","Toys/carrinho"},
            {"rubber_duck","Toys/patinho"}, {"ring_stack","Toys/torre_de_argolas"}, {"drum","Toys/tambor"},
            {"kite","Toys/pipa"}, {"toy_rocket","Toys/foguete"}, {"toy_train","Toys/trem"},
            {"rubiks_cube","Toys/cubo_magico"}, {"robot","Toys/robo"}, {"toy_plane","Toys/aviao"},
            {"skate","Toys/skate"}, {"guitar","Toys/violao"}, {"game_controller","Toys/controle_de_videogame"}
        };

        public static string SpritePath(ItemDefinition item)
        {
            if (item == null) return null;
            if (item.Kind == ItemKind.Outfit) return Root + "Panda/roupas/" + item.Id + "/principal.png";
            string path;
            return Art.TryGetValue(item.Id, out path) ? Root + path + ".png" : null;
        }

        public static string RoomFor(ItemKind kind)
        {
            switch (kind)
            {
                case ItemKind.Food: case ItemKind.Drink: return "kitchen";
                case ItemKind.Hygiene: return "bathroom";
                case ItemKind.Toy: return "living_room";
                case ItemKind.Outfit: return "wardrobe";
                default: return null;
            }
        }

        public static bool CanUseHere(ItemKind kind, string room)
        {
            return RoomFor(kind) != null && RoomFor(kind) == room;
        }

        public static string Message(EconomyResult result)
        {
            switch (result)
            {
                case EconomyResult.Success: return "Tudo certo!";
                case EconomyResult.InsufficientFunds: return "Saldo insuficiente.";
                case EconomyResult.InventoryFull: return "Inventário cheio.";
                case EconomyResult.AlreadyOwned: return "Você já possui este item.";
                case EconomyResult.NotOwned: return "Você ainda não possui este item.";
                case EconomyResult.Sleeping: return "Panda está dormindo.";
                case EconomyResult.NoBenefit: return "Panda não precisa deste cuidado agora.";
                case EconomyResult.Cooldown: return "Aguarde um instante para usar novamente.";
                case EconomyResult.ClockInvalid: return "Confira o horário do aparelho.";
                case EconomyResult.InvalidQuantity: return "Quantidade inválida.";
                default: return "Este item não está disponível para esta ação.";
            }
        }
    }
}
