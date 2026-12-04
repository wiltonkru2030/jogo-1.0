using System;

namespace PandinhaX.Core
{
    [Serializable]
    public sealed class ProgressionState
    {
        public int TotalXp;
        public long LastPetXpAt;

        public void Validate()
        {
            if (TotalXp < 0 || TotalXp > ProgressionService.MaxXp || LastPetXpAt < 0)
                throw new SaveDataException("Experiência inválida.");
        }
    }

    // Nível derivado do XP acumulado: não há segundo contador para divergir.
    public sealed class ProgressionService
    {
        public const int MaxLevel = 50;
        public const int MaxXp = 50 * (MaxLevel - 1) * MaxLevel;
        private readonly GameSave save;

        public ProgressionService(GameSave save)
        {
            this.save = save ?? throw new ArgumentNullException(nameof(save));
            save.Validate();
        }

        public int Level { get { return LevelFor(save.Progression.TotalXp); } }
        public int TotalXp { get { return save.Progression.TotalXp; } }
        public int XpInLevel { get { return TotalXp - Threshold(Level); } }
        public int XpToNextLevel { get { return Level == MaxLevel ? 0 : Threshold(Level + 1) - TotalXp; } }
        public float LevelProgress
        {
            get { return Level == MaxLevel ? 1f : (float)XpInLevel / (Threshold(Level + 1) - Threshold(Level)); }
        }

        public static int Threshold(int level)
        {
            if (level < 1 || level > MaxLevel) throw new ArgumentOutOfRangeException(nameof(level));
            return 50 * (level - 1) * level;
        }

        public static int LevelFor(int xp)
        {
            int level = 1;
            while (level < MaxLevel && xp >= Threshold(level + 1)) level++;
            return level;
        }

        // Apenas ações de domínio concedem XP, nunca valores enviados pela UI.
        internal void AwardCare(ItemKind kind)
        {
            switch (kind)
            {
                case ItemKind.Food: case ItemKind.Drink: AddXp(10); break;
                case ItemKind.Hygiene: AddXp(8); break;
                case ItemKind.Toy: AddXp(6); break;
            }
        }

        internal void AwardPet(long now)
        {
            if (now <= 0 || (save.Progression.LastPetXpAt > 0 &&
                now - save.Progression.LastPetXpAt < 60)) return;
            save.Progression.LastPetXpAt = now;
            AddXp(2);
        }

        internal void AddXp(int amount)
        {
            if (amount <= 0 || TotalXp >= MaxXp) return;
            int before = Level;
            save.Progression.TotalXp += Math.Min(amount, MaxXp - TotalXp);
            for (int level = before + 1; level <= Level; level++)
            {
                // Recompensa entregue na mesma mutação do XP. Limitar ao saldo máximo.
                save.Wallet.Coins += Math.Min(25 * level, WalletState.MaxBalance - save.Wallet.Coins);
                if (level % 5 == 0)
                    save.Wallet.Gems += Math.Min(1, WalletState.MaxBalance - save.Wallet.Gems);
            }
        }
    }
}
