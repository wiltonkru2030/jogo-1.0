using System;
using System.Linq;
using PandinhaX.Core;

internal static class CatalogSmoke
{
    private const long Start = 1800000000;
    private static void Check(bool result, string message)
    {
        if (!result) throw new Exception(message);
    }

    public static void Run()
    {
        var catalog = new ItemCatalog();
        var all = catalog.All.ToArray();
        Check(all.Length == 60, "Total do catálogo.");
        Check(all.Select(x => x.Id).Distinct().Count() == all.Length, "IDs duplicados.");
        Check(all.Count(x => x.Kind == ItemKind.Food) == 20, "Alimentos.");
        Check(all.Count(x => x.Kind == ItemKind.Drink) == 5, "Bebidas.");
        Check(all.Count(x => x.Kind == ItemKind.Hygiene) == 8, "Higiene.");
        Check(all.Count(x => x.Kind == ItemKind.Toy) == 15, "Brinquedos.");
        Check(all.Count(x => x.Kind == ItemKind.Outfit) == 12, "Trajes.");
        Check(all.All(x => x.Price > 0 && !string.IsNullOrWhiteSpace(x.Name)), "Preço ou nome inválido.");
        Check(all.Where(x => x.Kind == ItemKind.Toy || x.Kind == ItemKind.Outfit).All(x => x.Unique), "Itens únicos.");
        Check(all.Where(x => x.Kind != ItemKind.Outfit).All(x => x.Satiety > 0 || x.Hydration > 0 || x.Hygiene > 0 || x.Joy > 0), "Item sem benefício.");

        var save = GameSave.Create(Start);
        var service = new EconomyService(save, new PandaSimulation(save.Panda));
        Check(service.Purchase("sponge", 1) == EconomyResult.Success, "Compra de esponja.");
        Check(service.Purchase("sponge", 1) == EconomyResult.AlreadyOwned, "Ferramenta duplicada.");
        save.Panda.Hygiene = 30f;
        Check(service.Use("sponge", Start) == EconomyResult.Success && save.Inventory.QuantityOf("sponge") == 1 && save.Panda.Hygiene == 40f, "Ferramenta reutilizável.");
        Check(service.Use("sponge", Start + 1) == EconomyResult.Cooldown, "Intervalo de ferramenta.");
        Check(service.Use("soap", Start + 1) == EconomyResult.Success && save.Inventory.QuantityOf("soap") == 1, "Sabonete consumível.");
        Check(service.Purchase("ninja", 1) == EconomyResult.Success && save.Wallet.Gems == 2, "Traje por diamantes.");
        Console.WriteLine("Pandinha X: testes do catálogo concluídos.");
    }
}
