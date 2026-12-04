using System;
using PandinhaX.Core;

internal static class RewardSmoke
{
    private const long Start = 1800000000;
    private static void Check(bool result, string message)
    {
        if (!result) throw new Exception(message);
    }

    public static void Run()
    {
        var save = GameSave.Create(Start);
        var economy = new EconomyService(save, new PandaSimulation(save.Panda));
        var rewards = economy.Rewards;
        Check(rewards.DailyMissions.Count == 5 && rewards.LifetimeAchievements.Count == 7, "Catálogo de recompensas.");
        Check(rewards.IsGiftAvailable(Start) && rewards.NextGiftDay == 1, "Primeiro prêmio.");
        Check(rewards.CalendarCollectedDays(Start) == 0 && rewards.GiftCoinsForDay(1) == 30 && rewards.GiftGemsForDay(7) == 2, "Calendário inicial.");
        Check(rewards.ClaimGift(Start) == RewardResult.Success && save.Wallet.Coins == 230, "Coleta diária.");
        Check(rewards.ClaimGift(Start + 1) == RewardResult.AlreadyClaimed, "Prêmio duplicado.");
        var restarted = new RewardService(save);
        Check(restarted.ClaimGift(Start + 1) == RewardResult.AlreadyClaimed, "Prêmio duplicado após recriar serviço.");
        Check(rewards.ClaimMission("feed_daily", Start) == RewardResult.NotReady, "Missão incompleta.");
        Check(economy.Use("apple", Start) == EconomyResult.NoBenefit, "Ação inválida.");
        Check(rewards.ProgressOf("feed_daily", false, Start) == 0, "Ação inválida contou.");
        save.Panda.Satiety = 20;
        Check(economy.Use("apple", Start) == EconomyResult.Success, "Primeira refeição.");
        Check(rewards.ClaimAchievement("first_meal", Start) == RewardResult.Success, "Conquista.");
        Check(rewards.ClaimAchievement("first_meal", Start) == RewardResult.AlreadyClaimed, "Conquista repetida.");
        Check(economy.Use("apple", Start) == EconomyResult.Success, "Segunda refeição.");
        Check(rewards.ClaimMission("feed_daily", Start) == RewardResult.Success, "Missão concluída.");
        Check(rewards.ClaimMission("feed_daily", Start) == RewardResult.AlreadyClaimed, "Missão repetida.");
        Check(save.Wallet.Coins == 275, "Saldo após recompensas.");

        long next = Start + 86400L * 3;
        Check(rewards.IsGiftAvailable(next) && rewards.NextGiftDay == 2, "Ausência não reinicia calendário.");
        Check(rewards.ProgressOf("feed_daily", false, next) == 0, "Missão diária não zerou.");
        Check(rewards.ProgressOf("first_meal", true, next) == 2 &&
            rewards.IsClaimed("first_meal", true, next), "Histórico perdido.");
        Check(rewards.ClaimGift(Start) == RewardResult.ClockInvalid, "Relógio regressivo.");
        for (int day = 2; day <= 7; day++)
        {
            Check(rewards.NextGiftDay == day, "Dia incorreto.");
            Check(rewards.ClaimGift(next) == RewardResult.Success, "Coleta do ciclo.");
            next += 86400;
        }
        Check(rewards.NextGiftDay == 1 && save.Wallet.Gems == 12, "Prêmio final e reinício.");
        Check(rewards.CalendarCollectedDays(next - 86400) == 7, "Exibir ciclo completo no sétimo dia.");
        Check(rewards.CalendarCollectedDays(next) == 0, "Novo ciclo no dia seguinte.");
        save.Wallet.Coins = WalletState.MaxBalance;
        Check(rewards.ClaimGift(next) == RewardResult.WalletFull && rewards.IsGiftAvailable(next), "Prêmio perdido por carteira cheia.");

        var legacy = GameSave.Create(Start);
        legacy.Version = 3;
        legacy.Rewards = null;
        legacy.Progression.TotalXp = 100;
        legacy.Wallet.Coins = 88;
        legacy.Validate();
        Check(legacy.Version == GameSave.CurrentVersion && legacy.Progression.TotalXp == 100 &&
            legacy.Wallet.Coins == 88 && legacy.Rewards.LastGiftDay == -1, "Migração v3.");
        legacy.Rewards.LastGiftDay = 10;
        bool rejected = false;
        try { legacy.Validate(); } catch (SaveDataException) { rejected = true; }
        Check(rejected, "Estado de recompensas inválido aceito.");
        Console.WriteLine("Pandinha X: testes de recompensas concluídos.");
    }
}
