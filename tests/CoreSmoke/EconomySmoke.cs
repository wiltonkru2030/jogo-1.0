using System;
using PandinhaX.Core;

internal static class EconomySmoke
{
    private const long Start = 1800000000;
    private static void Check(bool result, string message)
    {
        if (!result) throw new Exception(message);
    }

    public static void Run()
    {
        var save = GameSave.Create(Start);
        var panda = new PandaSimulation(save.Panda);
        var economy = new EconomyService(save, panda);
        Check(save.Wallet.Coins == 200 && save.Wallet.Gems == 10, "Saldo inicial.");
        Check(save.Inventory.QuantityOf("apple") == 3, "Kit inicial.");
        Check(economy.Purchase("apple", 2) == EconomyResult.Success &&
            save.Wallet.Coins == 180 && save.Inventory.QuantityOf("apple") == 5, "Compra.");
        Check(economy.Purchase("apple", 999) == EconomyResult.InventoryFull, "Limite de pilha.");
        Check(economy.Purchase("apple", 0) == EconomyResult.InvalidQuantity, "Quantidade zero.");
        Check(economy.Purchase("apple", -1) == EconomyResult.InvalidQuantity, "Quantidade negativa.");
        Check(economy.Purchase("not_found", 1) == EconomyResult.UnknownItem, "ID desconhecido.");
        Check(economy.Purchase("apple", 20) == EconomyResult.InsufficientFunds, "Saldo insuficiente.");
        Check(save.Wallet.Coins == 180 && save.Inventory.QuantityOf("apple") == 5, "Compra recusada alterou estado.");
        Check(economy.Purchase("skate", 1) == EconomyResult.Success && save.Wallet.Gems == 5, "Compra com gemas.");
        Check(economy.Purchase("skate", 1) == EconomyResult.AlreadyOwned && save.Wallet.Gems == 5, "Duplicação.");

        Check(economy.Use("apple", Start) == EconomyResult.NoBenefit, "Consumo sem benefício.");
        save.Panda.Satiety = 50f;
        Check(economy.Use("apple", Start) == EconomyResult.Success &&
            save.Inventory.QuantityOf("apple") == 4 && save.Panda.Satiety == 65f, "Consumo.");
        panda.StartSleep(Start);
        Check(economy.Use("apple", Start) == EconomyResult.Sleeping &&
            save.Inventory.QuantityOf("apple") == 4, "Consumo durante sono.");
        panda.Wake(Start);
        save.Panda.Joy = 30f;
        Check(economy.Use("ball", Start) == EconomyResult.Success &&
            save.Inventory.QuantityOf("ball") == 1 && save.Panda.Joy == 38f, "Brinquedo reutilizável.");
        Check(economy.Use("ball", Start + 1) == EconomyResult.Cooldown, "Intervalo entre brincadeiras.");
        Check(economy.Use("shampoo", Start) == EconomyResult.NotOwned, "Uso sem estoque.");
        Check(economy.Purchase("astronauta", 1) == EconomyResult.Success &&
            economy.Use("astronauta", Start) == EconomyResult.WrongAction, "Traje não consumível.");
        Check(!economy.Grant(-1, 0), "Recompensa negativa.");

        var legacy = GameSave.Create(Start);
        legacy.Version = 1;
        legacy.Inventory = null;
        legacy.Wallet = null;
        legacy.Panda.Joy = 37f;
        legacy.Validate();
        Check(legacy.Version == GameSave.CurrentVersion && legacy.Panda.Joy == 37f && legacy.Wallet.Coins == 200,
            "Migração do save v1.");
        legacy.Wallet.Coins = 123;
        legacy.Validate();
        Check(legacy.Wallet.Coins == 123, "Migração repetiu kit inicial.");
        Console.WriteLine("Pandinha X: testes de economia concluídos.");
    }
}
