using System;
using PandinhaX.Core;

internal static class ProgressionSmoke
{
    private const long Start = 1800000000;
    private static void Check(bool result, string message)
    {
        if (!result) throw new Exception(message);
    }

    public static void Run()
    {
        var save = GameSave.Create(Start);
        var sim = new PandaSimulation(save.Panda);
        var economy = new EconomyService(save, sim);
        var progression = economy.Progression;
        var wardrobe = new WardrobeService(save, economy.Catalog);
        Check(progression.Level == 1 && progression.XpToNextLevel == 100, "Nível inicial.");
        Check(wardrobe.Equip("astronauta") == EconomyResult.NotOwned, "Traje não adquirido.");
        Check(wardrobe.PreviewSpritePath("astronauta", "surprised").EndsWith("/admirado.png"), "Variante ausente.");
        Check(wardrobe.Equipped == "default", "Prévia alterou traje.");
        Check(economy.Purchase("astronauta", 1) == EconomyResult.Success, "Compra do traje.");
        Check(wardrobe.Equipped == "default", "Compra equipou automaticamente.");
        Check(wardrobe.Equip("astronauta") == EconomyResult.Success, "Equipar traje.");
        Check(wardrobe.EquippedSpritePath("sad").EndsWith("/astronauta/principal.png"), "Fallback perdeu roupa.");
        Check(wardrobe.Equip("apple") == EconomyResult.WrongAction, "Item não é roupa.");
        sim.StartSleep(Start);
        Check(wardrobe.Equip("default") == EconomyResult.Sleeping, "Troca durante sono.");
        sim.Wake(Start);
        Check(wardrobe.Equip("default") == EconomyResult.Success, "Remover roupa.");

        save.Panda.Satiety = 10;
        Check(economy.Use("apple", Start) == EconomyResult.Success && progression.TotalXp == 10, "XP de alimentação.");
        Check(economy.Use("unknown", Start) == EconomyResult.UnknownItem && progression.TotalXp == 10, "XP de ação inválida.");
        progression.AddXp(90);
        Check(progression.Level == 2 && progression.XpToNextLevel == 200 && save.Wallet.Coins == 100, "Recompensa de nível 2.");
        progression.AddXp(ProgressionService.Threshold(5) - progression.TotalXp);
        Check(progression.Level == 5 && save.Wallet.Coins == 400 && save.Wallet.Gems == 11, "Recompensa multinível.");
        progression.AwardPet(Start);
        progression.AwardPet(Start + 1);
        Check(progression.TotalXp == 1002, "Limite de XP por carinho.");
        progression.AwardPet(Start + 60);
        Check(progression.TotalXp == 1004, "XP de carinho após intervalo.");
        progression.AddXp(int.MaxValue);
        Check(progression.Level == 50 && progression.TotalXp == ProgressionService.MaxXp && progression.XpToNextLevel == 0, "Limite máximo.");
        int coins = save.Wallet.Coins;
        progression.AddXp(10);
        Check(save.Wallet.Coins == coins, "Recompensa repetida no limite.");

        var legacy = GameSave.Create(Start);
        legacy.Version = 2;
        legacy.Progression = null;
        legacy.Wallet.Coins = 88;
        legacy.Inventory.Add("ninja", 1);
        legacy.EquippedOutfit = "ninja";
        legacy.Validate();
        Check(legacy.Version == GameSave.CurrentVersion && legacy.Wallet.Coins == 88 && legacy.EquippedOutfit == "ninja" &&
            legacy.Progression.TotalXp == 0, "Migração v2 preservou progresso.");
        legacy.EquippedOutfit = "apple";
        legacy.Validate();
        Check(legacy.EquippedOutfit == "default", "Traje inválido persistido.");
        Console.WriteLine("Pandinha X: testes de progressão e guarda-roupa concluídos.");
    }
}
