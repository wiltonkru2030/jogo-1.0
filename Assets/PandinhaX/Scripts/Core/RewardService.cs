using System;
using System.Collections.Generic;

namespace PandinhaX.Core
{
    public enum RewardResult { Success, NotReady, AlreadyClaimed, ClockInvalid, WalletFull, UnknownReward }

    public sealed class RewardDefinition
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public int Target { get; private set; }
        public int Coins { get; private set; }
        public int Gems { get; private set; }
        public CareActivity? Activity { get; private set; }
        internal RewardDefinition(string id, string name, int target, int coins, int gems, CareActivity? activity)
        {
            Id = id; Name = name; Target = target; Coins = coins; Gems = gems; Activity = activity;
        }
    }

    // Somente ações válidas de domínio alimentam os contadores.
    // A interface consulta e solicita coleta por ID, sem definir valores.
    public sealed class RewardService
    {
        private readonly GameSave save;
        private static readonly int[] GiftCoins = { 30, 40, 50, 60, 80, 100, 150 };
        private static readonly RewardDefinition[] Missions = {
            new RewardDefinition("feed_daily", "Hora da comida", 2, 20, 0, CareActivity.Feed),
            new RewardDefinition("drink_daily", "Bem hidratado", 2, 15, 0, CareActivity.Drink),
            new RewardDefinition("clean_daily", "Panda limpinho", 1, 20, 0, CareActivity.Clean),
            new RewardDefinition("play_daily", "Hora de brincar", 2, 20, 0, CareActivity.Play),
            new RewardDefinition("pet_daily", "Muito carinho", 3, 15, 0, CareActivity.Pet)
        };
        private static readonly RewardDefinition[] Achievements = {
            new RewardDefinition("first_meal", "Primeira refeição", 1, 25, 0, CareActivity.Feed),
            new RewardDefinition("hydration_master", "Gotas de cuidado", 25, 75, 1, CareActivity.Drink),
            new RewardDefinition("clean_master", "Brilho impecável", 25, 75, 1, CareActivity.Clean),
            new RewardDefinition("play_master", "Melhores amigos", 50, 100, 2, CareActivity.Play),
            new RewardDefinition("pet_master", "Um mundo de carinho", 100, 100, 2, CareActivity.Pet),
            new RewardDefinition("level_5", "Pequeno explorador", 5, 100, 1, null),
            new RewardDefinition("level_10", "Grande companheiro", 10, 200, 2, null)
        };

        public RewardService(GameSave save)
        {
            this.save = save ?? throw new ArgumentNullException(nameof(save));
            save.Validate();
        }

        private RewardState State { get { return save.Rewards; } }
        public IReadOnlyList<RewardDefinition> DailyMissions { get { return Array.AsReadOnly(Missions); } }
        public IReadOnlyList<RewardDefinition> LifetimeAchievements { get { return Array.AsReadOnly(Achievements); } }
        public int NextGiftDay { get { return State.GiftsCollectedInCycle + 1; } }
        public int NextGiftCoins { get { return GiftCoins[State.GiftsCollectedInCycle]; } }
        public int NextGiftGems { get { return NextGiftDay == 7 ? 2 : 0; } }

        public int GiftCoinsForDay(int day)
        {
            if (day < 1 || day > GiftCoins.Length) throw new ArgumentOutOfRangeException(nameof(day));
            return GiftCoins[day - 1];
        }

        public int GiftGemsForDay(int day)
        {
            if (day < 1 || day > GiftCoins.Length) throw new ArgumentOutOfRangeException(nameof(day));
            return day == GiftCoins.Length ? 2 : 0;
        }

        // Após a sétima coleta, mostrar ciclo completo até o próximo dia.
        public int CalendarCollectedDays(long now)
        {
            if (!Refresh(now)) return State.GiftsCollectedInCycle;
            return State.GiftsCollectedInCycle == 0 && State.LastGiftDay == State.ObservedDay ? 7 : State.GiftsCollectedInCycle;
        }

        // Dia UTC; não depende do fuso configurado no dispositivo.
        // Não volta a uma data anterior nem renova missão ao atrasar o relógio.
        public bool Refresh(long now)
        {
            if (now <= 0 || now < save.Panda.LastUpdatedUnixSeconds) return false;
            long day = now / 86400L;
            if (day < State.ObservedDay) return false;
            if (day > State.ObservedDay)
            {
                State.ObservedDay = day;
                State.Daily = new CareCounts();
                State.DailyClaimMask = 0;
            }
            return true;
        }

        public bool IsGiftAvailable(long now)
        {
            return Refresh(now) && State.LastGiftDay < State.ObservedDay;
        }

        public RewardResult ClaimGift(long now)
        {
            if (!Refresh(now)) return RewardResult.ClockInvalid;
            if (State.LastGiftDay == State.ObservedDay) return RewardResult.AlreadyClaimed;
            if (!Credit(NextGiftCoins, NextGiftGems)) return RewardResult.WalletFull;
            State.LastGiftDay = State.ObservedDay;
            // Ausência não quebra o ciclo: sete dias de coleta, não sete dias consecutivos.
            State.GiftsCollectedInCycle = (State.GiftsCollectedInCycle + 1) % GiftCoins.Length;
            return RewardResult.Success;
        }

        internal void Record(CareActivity activity, long now)
        {
            if (!Refresh(now)) return;
            State.Daily.Increment(activity);
            State.Lifetime.Increment(activity);
        }

        public int ProgressOf(string id, bool achievement, long now)
        {
            if (!Refresh(now)) return 0;
            var list = achievement ? Achievements : Missions;
            int i = Find(list, id);
            if (i < 0) return 0;
            return Progress(list[i], achievement);
        }

        public bool IsClaimed(string id, bool achievement, long now)
        {
            if (!Refresh(now)) return false;
            int i = Find(achievement ? Achievements : Missions, id);
            return i >= 0 && ((achievement ? State.AchievementClaimMask : State.DailyClaimMask) & (1 << i)) != 0;
        }

        public RewardResult ClaimMission(string id, long now) { return Claim(id, false, now); }
        public RewardResult ClaimAchievement(string id, long now) { return Claim(id, true, now); }

        private RewardResult Claim(string id, bool achievement, long now)
        {
            if (!Refresh(now)) return RewardResult.ClockInvalid;
            var list = achievement ? Achievements : Missions;
            int i = Find(list, id);
            if (i < 0) return RewardResult.UnknownReward;
            int bit = 1 << i;
            int mask = achievement ? State.AchievementClaimMask : State.DailyClaimMask;
            if ((mask & bit) != 0) return RewardResult.AlreadyClaimed;
            var definition = list[i];
            if (Progress(definition, achievement) < definition.Target) return RewardResult.NotReady;
            if (!Credit(definition.Coins, definition.Gems)) return RewardResult.WalletFull;
            if (achievement) State.AchievementClaimMask |= bit;
            else State.DailyClaimMask |= bit;
            return RewardResult.Success;
        }

        private int Progress(RewardDefinition definition, bool achievement)
        {
            if (!definition.Activity.HasValue) return ProgressionService.LevelFor(save.Progression.TotalXp);
            return (achievement ? State.Lifetime : State.Daily).Get(definition.Activity.Value);
        }

        private static int Find(RewardDefinition[] list, string id)
        {
            return Array.FindIndex(list, x => x.Id == id);
        }

        private bool Credit(int coins, int gems)
        {
            if (coins > WalletState.MaxBalance - save.Wallet.Coins ||
                gems > WalletState.MaxBalance - save.Wallet.Gems) return false;
            save.Wallet.Coins += coins;
            save.Wallet.Gems += gems;
            return true;
        }
    }
}
