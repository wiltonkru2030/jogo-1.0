using System;

namespace PandinhaX.Core
{
    public enum CareActivity { Feed, Drink, Clean, Play, Pet }

    [Serializable]
    public sealed class CareCounts
    {
        public const int Limit = 1000000;
        public int Feed;
        public int Drink;
        public int Clean;
        public int Play;
        public int Pet;

        public int Get(CareActivity activity)
        {
            switch (activity)
            {
                case CareActivity.Feed: return Feed;
                case CareActivity.Drink: return Drink;
                case CareActivity.Clean: return Clean;
                case CareActivity.Play: return Play;
                case CareActivity.Pet: return Pet;
                default: throw new ArgumentOutOfRangeException(nameof(activity));
            }
        }

        internal void Increment(CareActivity activity)
        {
            if (Get(activity) >= Limit) return;
            switch (activity)
            {
                case CareActivity.Feed: Feed++; break;
                case CareActivity.Drink: Drink++; break;
                case CareActivity.Clean: Clean++; break;
                case CareActivity.Play: Play++; break;
                case CareActivity.Pet: Pet++; break;
            }
        }

        public void Validate()
        {
            foreach (CareActivity a in Enum.GetValues(typeof(CareActivity)))
                if (Get(a) < 0 || Get(a) > Limit)
                    throw new SaveDataException("Contagem de atividades inválida.");
        }
    }

    [Serializable]
    public sealed class RewardState
    {
        // Dias UTC a partir da época Unix. -1 significa nenhum dia registrado.
        public long ObservedDay = -1;
        public long LastGiftDay = -1;
        public int GiftsCollectedInCycle;
        public CareCounts Daily = new CareCounts();
        public CareCounts Lifetime = new CareCounts();
        public int DailyClaimMask;
        public int AchievementClaimMask;

        public void Validate()
        {
            if (ObservedDay < -1 || LastGiftDay < -1 || LastGiftDay > ObservedDay ||
                GiftsCollectedInCycle < 0 || GiftsCollectedInCycle > 6 ||
                (LastGiftDay == -1 && GiftsCollectedInCycle != 0) ||
                Daily == null || Lifetime == null ||
                DailyClaimMask < 0 || (DailyClaimMask & ~31) != 0 ||
                AchievementClaimMask < 0 || (AchievementClaimMask & ~127) != 0)
                throw new SaveDataException("Estado de recompensas inválido.");
            Daily.Validate();
            Lifetime.Validate();
            foreach (CareActivity a in Enum.GetValues(typeof(CareActivity)))
                if (Daily.Get(a) > Lifetime.Get(a))
                    throw new SaveDataException("Contagem diária superior ao histórico.");
        }
    }
}
