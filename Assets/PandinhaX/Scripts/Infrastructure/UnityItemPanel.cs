using System;
using System.Collections.Generic;
using System.Linq;
using PandinhaX.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    [Serializable]
    public sealed class ItemArtBinding
    {
        public string id;
        public Sprite sprite;
    }

    [Serializable]
    public sealed class ItemCardBinding
    {
        public GameObject root;
        public Image image;
        public Text title, details, actionLabel;
        public Button action;
    }

    // Mesmo controlador para loja e inventário; seis cartões reutilizados por página.
    // Toda transação passa pelo núcleo, nunca por um preço calculado pela interface.
    public sealed class UnityItemPanel : MonoBehaviour
    {
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private UnityOpeningController opening;
        [SerializeField] private bool shop;
        [SerializeField] private ItemArtBinding[] art;
        [SerializeField] private ItemCardBinding[] cards;
        [SerializeField] private Text title, wallet, pageLabel, feedback;
        [SerializeField] private Button previous, next;
        private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        private readonly List<ItemDefinition> visible = new List<ItemDefinition>();
        private ItemKind? category;
        private int page;
        private bool wired;
        private float nextActionAt;

        private GameSession Session { get { return saves == null ? null : saves.Session; } }

        private void OnEnable()
        {
            if (!wired)
            {
                if (art != null)
                    foreach (var binding in art)
                        if (binding != null && binding.sprite != null && !string.IsNullOrEmpty(binding.id))
                            sprites[binding.id] = binding.sprite;
                if (cards != null)
                    for (int i = 0; i < cards.Length; i++)
                    {
                        int slot = i;
                        if (cards[i] != null && cards[i].action != null)
                            cards[i].action.onClick.AddListener(() => Act(slot));
                    }
                wired = true;
            }
            page = 0;
            category = null;
            if (!shop && Session != null)
            {
                switch (Session.Navigation.Current.Id)
                {
                    case "bathroom": category = ItemKind.Hygiene; break;
                    case "wardrobe": category = ItemKind.Outfit; break;
                    case "living_room": category = ItemKind.Toy; break;
                }
            }
            Say("");
            Refresh();
        }

        public void FilterAll() { Filter(null); }
        public void FilterFood() { Filter(ItemKind.Food); }
        public void FilterDrink() { Filter(ItemKind.Drink); }
        public void FilterHygiene() { Filter(ItemKind.Hygiene); }
        public void FilterToy() { Filter(ItemKind.Toy); }
        public void FilterOutfit() { Filter(ItemKind.Outfit); }

        private void Filter(ItemKind? kind) { category = kind; page = 0; UnityGameAudio.Play(FeedbackCue.Click); Say(""); Refresh(); }
        public void Previous() { if (page > 0) { page--; Refresh(); } }
        public void Next() { if (cards != null && cards.Length > 0 && (page + 1) * cards.Length < visible.Count) { page++; Refresh(); } }

        private void Refresh()
        {
            var s = Session;
            if (s == null || cards == null || cards.Length == 0) return;
            visible.Clear();
            visible.AddRange(s.Economy.Catalog.All
                .Where(x => (!category.HasValue || x.Kind == category.Value) &&
                    (shop ? sprites.ContainsKey(x.Id) : s.Progress.Inventory.QuantityOf(x.Id) > 0))
                .OrderBy(x => x.Kind).ThenBy(x => x.Name, StringComparer.Ordinal));
            int pages = Math.Max(1, (visible.Count + cards.Length - 1) / cards.Length);
            page = Math.Max(0, Math.Min(page, pages - 1));
            if (title != null) title.text = (shop ? "Loja" : "Inventário") + (category.HasValue ? " · " + CategoryName(category.Value) : "");
            if (wallet != null) wallet.text = s.Progress.Wallet.Coins + " moedas  |  " + s.Progress.Wallet.Gems + " diamantes";
            if (pageLabel != null) pageLabel.text = visible.Count == 0 ? "Nenhum item nesta categoria" : (page + 1) + " / " + pages;
            if (previous != null) previous.interactable = page > 0;
            if (next != null) next.interactable = page + 1 < pages;
            for (int i = 0; i < cards.Length; i++)
            {
                var card = cards[i];
                int index = page * cards.Length + i;
                if (card == null || card.root == null) continue;
                card.root.SetActive(index < visible.Count);
                if (index >= visible.Count) continue;
                var item = visible[index];
                int count = s.Progress.Inventory.QuantityOf(item.Id);
                Sprite sprite;
                sprites.TryGetValue(item.Id, out sprite);
                if (card.image != null) { card.image.sprite = sprite; card.image.enabled = sprite != null; }
                if (card.title != null) card.title.text = item.Name;
                bool owned = item.Unique && count > 0;
                bool rightRoom = ItemPresentation.CanUseHere(item.Kind, s.Navigation.Current.Id);
                bool equipped = item.Kind == ItemKind.Outfit && s.Wardrobe.Equipped == item.Id;
                if (card.details != null)
                    card.details.text = shop
                        ? (owned ? "Adquirido" : item.Price + (item.Currency == Currency.Coins ? " moedas" : " diamantes")) + "\n" + Benefit(item)
                        : (item.Unique ? "Reutilizável" : "Quantidade: " + count) + "\n" + Benefit(item);
                if (card.actionLabel != null)
                    card.actionLabel.text = shop ? (owned ? "Adquirido" : "Comprar") :
                        equipped ? "Equipado" : !rightRoom ? "Vá ao cômodo" :
                        item.Kind == ItemKind.Outfit ? "Equipar" : item.Kind == ItemKind.Food ? "Alimentar" :
                        item.Kind == ItemKind.Drink ? "Beber" : item.Kind == ItemKind.Toy ? "Brincar" : "Usar";
                if (card.action != null) card.action.interactable = shop ? !owned : rightRoom && !equipped && !s.Progress.Panda.Sleeping;
            }
        }

        private void Act(int slot)
        {
            var s = Session;
            if (s == null || opening == null || opening.Flow.Screen != OpeningScreen.Lobby ||
                opening.Flow.Modal != (shop ? LobbyModal.Shop : LobbyModal.Inventory)) return;
            if (Time.unscaledTime < nextActionAt) return;
            nextActionAt = Time.unscaledTime + 0.35f;
            int index = page * cards.Length + slot;
            if (index < 0 || index >= visible.Count) return;
            var item = visible[index];
            EconomyResult result;
            if (shop) result = s.Economy.Purchase(item.Id, 1);
            else if (!ItemPresentation.CanUseHere(item.Kind, s.Navigation.Current.Id)) { Say("Use este item no cômodo correspondente."); return; }
            else if (item.Kind == ItemKind.Outfit) result = s.Wardrobe.Equip(item.Id);
            else result = s.Economy.Use(item.Id, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            Finish(result, shop ? "Compra realizada!" : item.Kind == ItemKind.Outfit ? "Traje equipado!" : "Cuidado realizado!",
                shop ? FeedbackCue.Purchase : FeedbackPolicy.ForCare(item.Kind));
        }

        public void RemoveOutfit()
        {
            var s = Session;
            if (shop || s == null || opening == null || opening.Flow.Modal != LobbyModal.Inventory ||
                s.Navigation.Current.Id != "wardrobe") { Say("Troque a roupa no guarda-roupa."); return; }
            Finish(s.Wardrobe.Equip(WardrobeService.DefaultOutfit), "Aparência original restaurada.", FeedbackCue.Dress);
        }

        private void Finish(EconomyResult result, string success, FeedbackCue cue)
        {
            bool saved = result == EconomyResult.Success && saves.TrySave();
            UnityGameAudio.Play(saved ? cue : FeedbackCue.Error);
            if (saved && !shop && opening != null && opening.Flow.CloseModal())
                UnityPandaAnimator.React(cue);
            Say(result == EconomyResult.Success ? (saved ? success : saves.LastError) : ItemPresentation.Message(result));
            Refresh();
        }
        private void Say(string message) { if (feedback != null) feedback.text = message; }

        private static string CategoryName(ItemKind kind)
        {
            switch (kind) {
                case ItemKind.Food: return "Alimentos"; case ItemKind.Drink: return "Bebidas";
                case ItemKind.Hygiene: return "Higiene"; case ItemKind.Toy: return "Brinquedos";
                default: return "Roupas";
            }
        }

        private static string Benefit(ItemDefinition item)
        {
            var parts = new List<string>();
            if (item.Satiety > 0) parts.Add("Fome +" + item.Satiety);
            if (item.Hydration > 0) parts.Add("Sede +" + item.Hydration);
            if (item.Hygiene > 0) parts.Add("Higiene +" + item.Hygiene);
            if (item.Joy > 0) parts.Add("Alegria +" + item.Joy);
            return parts.Count == 0 ? "Traje de corpo inteiro" : string.Join(" · ", parts);
        }
    }
}
