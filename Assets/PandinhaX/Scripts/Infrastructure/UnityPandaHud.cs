using System;
using PandinhaX.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    [Serializable]
    public sealed class OutfitSpriteBinding
    {
        public string id;
        public Sprite sprite;
    }

    // HUD inicial: apenas ações que já possuem regras reais de domínio.
    public sealed class UnityPandaHud : MonoBehaviour
    {
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private UnityOpeningController opening;
        [SerializeField] private Image panda;
        [SerializeField] private Sprite defaultSprite, blinkSprite;
        [SerializeField] private OutfitSpriteBinding[] outfits;
        [SerializeField] private Text coins, gems, level, feedback;
        [SerializeField] private Slider xp;
        [SerializeField] private Slider[] needs;
        [SerializeField] private Button sleepButton, petButton;
        [SerializeField] private Text sleepLabel;
        [SerializeField] private float refreshSeconds = 0.25f;
        private float refreshAt;
        private bool initialized;

        private void Update()
        {
            if (saves == null || saves.Session == null || opening == null ||
                opening.Flow.Screen != OpeningScreen.Lobby) return;
            if (panda != null)
            {
                var session = saves.Session;
                bool awake = !session.Progress.Panda.Sleeping;
                float scale = awake ? 1f + 0.008f * Mathf.Sin(Time.unscaledTime * 2f) : 1f;
                panda.rectTransform.localScale = new Vector3(scale, scale, 1f);
                Sprite sprite = defaultSprite;
                if (session.Wardrobe.Equipped != WardrobeService.DefaultOutfit && outfits != null)
                {
                    foreach (var binding in outfits)
                        if (binding != null && binding.id == session.Wardrobe.Equipped && binding.sprite != null)
                        { sprite = binding.sprite; break; }
                }
                else if (awake && blinkSprite != null && Time.unscaledTime % 5f < 0.12f) sprite = blinkSprite;
                if (panda.sprite != sprite) panda.sprite = sprite;
            }
            if (!initialized || Time.unscaledTime >= refreshAt)
            {
                initialized = true;
                refreshAt = Time.unscaledTime + Mathf.Max(0.1f, refreshSeconds);
                Refresh();
            }
        }

        public void Refresh()
        {
            if (saves == null || saves.Session == null) return;
            var s = saves.Session;
            var p = s.Progress.Panda;
            if (coins != null) coins.text = s.Progress.Wallet.Coins.ToString();
            if (gems != null) gems.text = s.Progress.Wallet.Gems.ToString();
            if (level != null) level.text = "Nível " + s.Progression.Level;
            if (xp != null) xp.normalizedValue = s.Progression.LevelProgress;
            float[] values = {p.Satiety, p.Hydration, p.Energy, p.Hygiene, p.Joy, p.Health};
            if (needs != null)
                for (int i = 0; i < needs.Length && i < values.Length; i++)
                    if (needs[i] != null) needs[i].normalizedValue = values[i] / 100f;
            bool bedroom = s.Navigation.Current.Id == "bedroom";
            if (sleepButton != null) sleepButton.gameObject.SetActive(bedroom || p.Sleeping);
            if (sleepLabel != null) sleepLabel.text = p.Sleeping ? "Acordar" : "Dormir";
            if (petButton != null) petButton.interactable = !p.Sleeping;
        }

        private bool CanAct()
        {
            return saves != null && saves.Session != null && opening != null &&
                opening.Flow.Screen == OpeningScreen.Lobby && opening.Flow.Modal == LobbyModal.None;
        }

        public void Pet()
        {
            if (!CanAct()) return;
            if (saves.Session.Pet(DateTimeOffset.UtcNow.ToUnixTimeSeconds())) Saved("Panda adorou o carinho!", FeedbackCue.Pet);
            else Message("Panda precisa de um instante.");
        }

        public void ToggleSleep()
        {
            if (!CanAct()) return;
            var s = saves.Session;
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (s.Progress.Panda.Sleeping)
            {
                if (s.Panda.Wake(now)) Saved("Panda acordou!", FeedbackCue.Wake);
            }
            else if (s.Navigation.Current.Id == "bedroom" && s.Panda.StartSleep(now)) Saved("Boa noite, Panda!", FeedbackCue.Sleep);
        }

        private void Saved(string message, FeedbackCue cue)
        {
            bool saved = saves.TrySave();
            UnityGameAudio.Play(saved ? cue : FeedbackCue.Error);
            Message(saved ? message : saves.LastError);
            Refresh();
        }

        private void Message(string message) { if (feedback != null) feedback.text = message; }
    }
}
