using System;
using System.Collections.Generic;

namespace PandinhaX.Core
{
    public enum ItemKind { Food, Drink, Hygiene, Toy, Outfit }
    public enum Currency { Coins, Gems }

    // Catálogo lógico completo planejado; a associação de imagens genéricas será feita
    // após identificação visual. Preços e benefícios são provisórios.
    public sealed class ItemDefinition
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public ItemKind Kind { get; private set; }
        public Currency Currency { get; private set; }
        public int Price { get; private set; }
        public float Satiety { get; private set; }
        public float Hydration { get; private set; }
        public float Hygiene { get; private set; }
        public float Joy { get; private set; }
        public bool Reusable { get; private set; }
        public bool Unique { get { return Reusable || Kind == ItemKind.Outfit; } }

        internal ItemDefinition(string id, string name, ItemKind kind, int price,
            Currency currency = Currency.Coins, float satiety = 0f,
            float hydration = 0f, float hygiene = 0f, float joy = 0f, bool reusable = false)
        {
            Id = id; Name = name; Kind = kind; Price = price; Currency = currency;
            Satiety = satiety; Hydration = hydration; Hygiene = hygiene; Joy = joy;
            Reusable = reusable || kind == ItemKind.Toy || kind == ItemKind.Outfit;
        }
    }

    public sealed class ItemCatalog
    {
        private readonly Dictionary<string, ItemDefinition> items =
            new Dictionary<string, ItemDefinition>(StringComparer.Ordinal);

        public ItemCatalog()
        {
            Register(new ItemDefinition("apple", "Maçã", ItemKind.Food, 10, satiety: 15));
            Register(new ItemDefinition("bamboo", "Bambu", ItemKind.Food, 5, satiety: 10));
            Register(new ItemDefinition("banana", "Banana", ItemKind.Food, 12, satiety: 20));
            Register(new ItemDefinition("strawberry", "Morango", ItemKind.Food, 10, satiety: 12, joy: 2));
            Register(new ItemDefinition("watermelon", "Melancia", ItemKind.Food, 16, satiety: 16, hydration: 8));
            Register(new ItemDefinition("grapes", "Uva", ItemKind.Food, 12, satiety: 15));
            Register(new ItemDefinition("carrot", "Cenoura", ItemKind.Food, 8, satiety: 12));
            Register(new ItemDefinition("broccoli", "Brócolis", ItemKind.Food, 10, satiety: 16));
            Register(new ItemDefinition("corn", "Milho", ItemKind.Food, 12, satiety: 18));
            Register(new ItemDefinition("salad", "Salada", ItemKind.Food, 18, satiety: 25));
            Register(new ItemDefinition("burger", "Hambúrguer", ItemKind.Food, 25, satiety: 35, joy: 3));
            Register(new ItemDefinition("pizza", "Pizza", ItemKind.Food, 28, satiety: 35, joy: 4));
            Register(new ItemDefinition("fries", "Batata frita", ItemKind.Food, 15, satiety: 18, joy: 2));
            Register(new ItemDefinition("sandwich", "Sanduíche", ItemKind.Food, 20, satiety: 28));
            Register(new ItemDefinition("pasta", "Macarrão", ItemKind.Food, 24, satiety: 32));
            Register(new ItemDefinition("donut", "Donut", ItemKind.Food, 16, satiety: 15, joy: 5));
            Register(new ItemDefinition("cupcake", "Cupcake", ItemKind.Food, 18, satiety: 15, joy: 6));
            Register(new ItemDefinition("ice_cream", "Sorvete", ItemKind.Food, 20, satiety: 12, joy: 8));
            Register(new ItemDefinition("chocolate", "Chocolate", ItemKind.Food, 15, satiety: 10, joy: 5));
            Register(new ItemDefinition("cake", "Bolo", ItemKind.Food, 25, satiety: 25, joy: 6));
            Register(new ItemDefinition("water", "Água", ItemKind.Drink, 5, hydration: 20));
            Register(new ItemDefinition("milk", "Leite", ItemKind.Drink, 12, hydration: 15, satiety: 5));
            Register(new ItemDefinition("orange_juice", "Suco de laranja", ItemKind.Drink, 14, hydration: 25));
            Register(new ItemDefinition("milkshake", "Milkshake", ItemKind.Drink, 22, hydration: 20, satiety: 10, joy: 5));
            Register(new ItemDefinition("bamboo_juice", "Suco de bambu", ItemKind.Drink, 18, hydration: 30, joy: 3));
            Register(new ItemDefinition("soap", "Sabonete", ItemKind.Hygiene, 8, hygiene: 25));
            Register(new ItemDefinition("shampoo", "Shampoo", ItemKind.Hygiene, 15, hygiene: 35));
            Register(new ItemDefinition("sponge", "Esponja", ItemKind.Hygiene, 35, hygiene: 10, reusable: true));
            Register(new ItemDefinition("toothbrush", "Escova de dentes", ItemKind.Hygiene, 30, hygiene: 8, reusable: true));
            Register(new ItemDefinition("toothpaste", "Pasta de dentes", ItemKind.Hygiene, 8, hygiene: 12));
            Register(new ItemDefinition("towel", "Toalha", ItemKind.Hygiene, 35, hygiene: 8, reusable: true));
            Register(new ItemDefinition("hair_dryer", "Secador", ItemKind.Hygiene, 80, hygiene: 8, reusable: true));
            Register(new ItemDefinition("bath_foam", "Espuma de banho", ItemKind.Hygiene, 12, hygiene: 20));
            Register(new ItemDefinition("ball", "Bola", ItemKind.Toy, 60, joy: 8));
            Register(new ItemDefinition("teddy_bear", "Ursinho", ItemKind.Toy, 55, joy: 7));
            Register(new ItemDefinition("toy_car", "Carrinho", ItemKind.Toy, 65, joy: 9));
            Register(new ItemDefinition("rubber_duck", "Patinho", ItemKind.Toy, 40, joy: 6));
            Register(new ItemDefinition("ring_stack", "Torre de argolas", ItemKind.Toy, 45, joy: 7));
            Register(new ItemDefinition("drum", "Tambor", ItemKind.Toy, 75, joy: 10));
            Register(new ItemDefinition("kite", "Pipa", ItemKind.Toy, 65, joy: 9));
            Register(new ItemDefinition("toy_rocket", "Foguete", ItemKind.Toy, 85, joy: 11));
            Register(new ItemDefinition("toy_train", "Trenzinho", ItemKind.Toy, 90, joy: 12));
            Register(new ItemDefinition("rubiks_cube", "Cubo mágico", ItemKind.Toy, 70, joy: 10));
            Register(new ItemDefinition("robot", "Robô", ItemKind.Toy, 100, joy: 13));
            Register(new ItemDefinition("toy_plane", "Avião", ItemKind.Toy, 85, joy: 11));
            Register(new ItemDefinition("skate", "Skate", ItemKind.Toy, 5, Currency.Gems, joy: 12));
            Register(new ItemDefinition("guitar", "Violão", ItemKind.Toy, 100, joy: 13));
            Register(new ItemDefinition("game_controller", "Controle de videogame", ItemKind.Toy, 8, Currency.Gems, joy: 15));
            Register(new ItemDefinition("astronauta", "Astronauta", ItemKind.Outfit, 150));
            Register(new ItemDefinition("casual", "Casual", ItemKind.Outfit, 60));
            Register(new ItemDefinition("chuva", "Chuva", ItemKind.Outfit, 80));
            Register(new ItemDefinition("cozinheiro", "Cozinheiro", ItemKind.Outfit, 95));
            Register(new ItemDefinition("esportivo_x", "Esportivo X", ItemKind.Outfit, 110));
            Register(new ItemDefinition("futebol", "Futebol", ItemKind.Outfit, 100));
            Register(new ItemDefinition("inverno", "Inverno", ItemKind.Outfit, 110));
            Register(new ItemDefinition("ninja", "Ninja", ItemKind.Outfit, 8, Currency.Gems));
            Register(new ItemDefinition("pirata", "Pirata", ItemKind.Outfit, 120));
            Register(new ItemDefinition("super_heroi", "Super-herói", ItemKind.Outfit, 12, Currency.Gems));
            Register(new ItemDefinition("surfista", "Surfista", ItemKind.Outfit, 100));
            Register(new ItemDefinition("terno", "Terno", ItemKind.Outfit, 130));
        }

        private void Register(ItemDefinition item) { items.Add(item.Id, item); }
        public ItemDefinition Find(string id)
        {
            ItemDefinition value;
            return id != null && items.TryGetValue(id, out value) ? value : null;
        }
        public IEnumerable<ItemDefinition> All { get { return items.Values; } }
    }
}
