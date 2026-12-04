using System;
using System.Collections.Generic;

namespace PandinhaX.Core
{
    [Serializable]
    public sealed class ItemStack
    {
        public string Id;
        public int Quantity;
    }

    [Serializable]
    public sealed class InventoryState
    {
        public const int MaxStack = 999;
        public const int MaxEntries = 500;
        public List<ItemStack> Items = new List<ItemStack>();

        public void Validate()
        {
            if (Items == null || Items.Count > MaxEntries)
                throw new SaveDataException("Inventário inválido.");
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var item in Items)
                if (item == null || string.IsNullOrWhiteSpace(item.Id) || item.Id.Length > 80 ||
                    item.Quantity < 1 || item.Quantity > MaxStack || !seen.Add(item.Id))
                    throw new SaveDataException("Item ou quantidade inválida no inventário.");
        }

        public int QuantityOf(string id)
        {
            var item = Items.Find(x => x.Id == id);
            return item == null ? 0 : item.Quantity;
        }

        internal bool CanAdd(string id, int count)
        {
            if (string.IsNullOrWhiteSpace(id) || id.Length > 80 || count <= 0) return false;
            int current = QuantityOf(id);
            return count <= MaxStack - current && (current > 0 || Items.Count < MaxEntries);
        }

        internal void Add(string id, int count)
        {
            if (!CanAdd(id, count)) throw new InvalidOperationException("Limite de inventário.");
            var item = Items.Find(x => x.Id == id);
            if (item == null) Items.Add(new ItemStack { Id = id, Quantity = count });
            else item.Quantity += count;
        }

        internal void RemoveOne(string id)
        {
            var item = Items.Find(x => x.Id == id);
            if (item == null) throw new InvalidOperationException("Item indisponível.");
            if (--item.Quantity == 0) Items.Remove(item);
        }

        public static InventoryState Starter()
        {
            var inventory = new InventoryState();
            inventory.Add("apple", 3);
            inventory.Add("water", 3);
            inventory.Add("soap", 2);
            inventory.Add("ball", 1);
            return inventory;
        }
    }

    [Serializable]
    public sealed class WalletState
    {
        public const int MaxBalance = 1000000000;
        public int Coins = 200;
        public int Gems = 10;
        public void Validate()
        {
            if (Coins < 0 || Coins > MaxBalance || Gems < 0 || Gems > MaxBalance)
                throw new SaveDataException("Saldo inválido.");
        }
    }
}
