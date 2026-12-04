using System;
using System.Linq;
using PandinhaX.Core;

internal static class ItemPresentationSmoke
{
    public static void Run()
    {
        var catalog = new ItemCatalog();
        var items = catalog.All.ToArray();
        var mapped = items.Select(ItemPresentation.SpritePath).Where(x => x != null).ToArray();
        if (mapped.Length != 59 || mapped.Distinct().Count() != 59 || ItemPresentation.SpritePath(catalog.Find("cupcake")) != null)
            throw new Exception("Mapeamento de arte inválido.");
        foreach (var item in items)
        {
            string room = ItemPresentation.RoomFor(item.Kind);
            if (!NavigationService.IsKnown(room) || !ItemPresentation.CanUseHere(item.Kind, room) ||
                ItemPresentation.CanUseHere(item.Kind, "bedroom"))
                throw new Exception("Regra de cômodo inválida: " + item.Id);
        }
        if (ItemPresentation.SpritePath(catalog.Find("apple")) != "Assets/PandinhaX/Art/Food/maca.png" ||
            !ItemPresentation.SpritePath(catalog.Find("ninja")).EndsWith("/ninja/principal.png"))
            throw new Exception("Arte de item incorreta.");
        Console.WriteLine("Pandinha X: mapeamento e regras de cômodo concluídos.");
    }
}
