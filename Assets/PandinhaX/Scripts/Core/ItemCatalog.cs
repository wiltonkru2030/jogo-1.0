using System;
using System.Collections.Generic;

namespace PandinhaX.Core
{
    public enum ItemKind { Food, Drink, Hygiene, Toy, Outfit }
    public enum Currency { Coins, Gems }

    // Catálogo inicial lógico; a associação de imagens genéricas será feita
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
        public bool Unique { get { return Kind == ItemKind.Toy || Kind == ItemKind.Outfit; } }

        internal ItemDefinition(string id, string name, ItemKind kind, int price,
            Currency currency = Currency.Coins, float satiety = 0f,
            float hydration = 0f, float hygiene = 0f, float joy = 0f)
        {
            Id = id; Name = name; Kind = kind; Price = price; Currency = currency;
            Satiety = satiety; Hydration = hydration; Hygiene = hygiene; Joy = joy;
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
            Register(new ItemDefinition("water", "Água", ItemKind.Drink, 5, hydration: 20));
            Register(new ItemDefinition("milk", "Leite", ItemKind.Drink, 12, hydration: 15, satiety: 5));
            Register(new ItemDefinition("soap", "Sabonete", ItemKind.Hygiene, 8, hygiene: 25));
            Register(new ItemDefinition("shampoo", "Shampoo", ItemKind.Hygiene, 15, hygiene: 35));
            Register(new ItemDefinition("ball", "Bola", ItemKind.Toy, 60, joy: 8));
            Register(new ItemDefinition("skate", "Skate", ItemKind.Toy, 5, Currency.Gems, joy: 12));
            Register(new ItemDefinition("astronauta", "Astronauta", ItemKind.Outfit, 150));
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
