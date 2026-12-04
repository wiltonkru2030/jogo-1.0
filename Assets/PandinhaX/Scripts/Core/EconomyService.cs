using System;

namespace PandinhaX.Core
{
    public enum EconomyResult
    {
        Success, UnknownItem, InvalidQuantity, InsufficientFunds, InventoryFull,
        AlreadyOwned, NotOwned, WrongAction, Sleeping, ClockInvalid, NoBenefit, Cooldown
    }

    // Uso sequencial na thread principal. A UI nunca fornece preço ou benefício.
    public sealed class EconomyService
    {
        private readonly GameSave save;
        private readonly PandaSimulation panda;
        private long lastReusableAt;
        public ItemCatalog Catalog { get; private set; }
        public ProgressionService Progression { get; private set; }
        public RewardService Rewards { get; private set; }

        public EconomyService(GameSave save, PandaSimulation panda)
        {
            this.save = save ?? throw new ArgumentNullException(nameof(save));
            this.panda = panda ?? throw new ArgumentNullException(nameof(panda));
            if (!ReferenceEquals(save.Panda, panda.State))
                throw new ArgumentException("Simulação e save precisam compartilhar o mesmo Panda.");
            save.Validate();
            Catalog = new ItemCatalog();
            Progression = new ProgressionService(save);
            Rewards = new RewardService(save);
        }

        public EconomyResult Purchase(string id, int quantity)
        {
            var item = Catalog.Find(id);
            if (item == null) return EconomyResult.UnknownItem;
            if (quantity <= 0 || quantity > InventoryState.MaxStack || (item.Unique && quantity != 1))
                return EconomyResult.InvalidQuantity;
            if (item.Unique && save.Inventory.QuantityOf(id) > 0) return EconomyResult.AlreadyOwned;
            if (!save.Inventory.CanAdd(id, quantity)) return EconomyResult.InventoryFull;
            long total = (long)item.Price * quantity;
            int balance = item.Currency == Currency.Coins ? save.Wallet.Coins : save.Wallet.Gems;
            if (total > balance) return EconomyResult.InsufficientFunds;
            save.Inventory.Add(id, quantity);
            if (item.Currency == Currency.Coins) save.Wallet.Coins -= (int)total;
            else save.Wallet.Gems -= (int)total;
            return EconomyResult.Success;
        }

        public EconomyResult Use(string id, long now)
        {
            var item = Catalog.Find(id);
            if (item == null) return EconomyResult.UnknownItem;
            if (save.Inventory.QuantityOf(id) == 0) return EconomyResult.NotOwned;
            if (item.Kind == ItemKind.Outfit) return EconomyResult.WrongAction;
            if (now < save.Panda.LastUpdatedUnixSeconds) return EconomyResult.ClockInvalid;
            panda.Advance(now);
            if (save.Panda.Sleeping) return EconomyResult.Sleeping;
            if (item.Reusable && lastReusableAt > 0 && now - lastReusableAt < 10)
                return EconomyResult.Cooldown;

            bool benefit = (item.Satiety > 0 && save.Panda.Satiety < 100f) ||
                           (item.Hydration > 0 && save.Panda.Hydration < 100f) ||
                           (item.Hygiene > 0 && save.Panda.Hygiene < 100f) ||
                           (item.Joy > 0 && save.Panda.Joy < 100f);
            if (!benefit) return EconomyResult.NoBenefit;
            if (!panda.ApplyCare(now, item.Satiety, item.Hydration, item.Hygiene, item.Joy, 0))
                return EconomyResult.WrongAction;
            if (item.Reusable) lastReusableAt = now;
            else save.Inventory.RemoveOne(id);
            Progression.AwardCare(item.Kind);
            switch (item.Kind)
            {
                case ItemKind.Food: Rewards.Record(CareActivity.Feed, now); break;
                case ItemKind.Drink: Rewards.Record(CareActivity.Drink, now); break;
                case ItemKind.Hygiene: Rewards.Record(CareActivity.Clean, now); break;
                case ItemKind.Toy: Rewards.Record(CareActivity.Play, now); break;
            }
            return EconomyResult.Success;
        }

        // Reservado para sistemas confiáveis de recompensas; nunca receber
        // valores arbitrários da interface. Não representa moeda real.
        internal bool Grant(int coins, int gems)
        {
            if (coins < 0 || gems < 0 || coins > WalletState.MaxBalance - save.Wallet.Coins ||
                gems > WalletState.MaxBalance - save.Wallet.Gems) return false;
            save.Wallet.Coins += coins;
            save.Wallet.Gems += gems;
            return true;
        }
    }
}
