using System;
using PandinhaX.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    [Serializable]
    public sealed class LobbyModalBinding
    {
        public LobbyModal id;
        public GameObject panel;
    }

    // Colocar em objeto ativo, independente dos painéis que controla.
    public sealed class UnityLobbyModalController : MonoBehaviour
    {
        [SerializeField] private UnityOpeningController opening;
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private LobbyModalBinding[] panels;
        [SerializeField] private CanvasGroup lobbyControls;
        [SerializeField] private Text giftDescription, feedback, giftFeedback;
        [SerializeField] private Button collectGiftButton;
        private bool initialized;
        private LobbyModal rendered = LobbyModal.None;

        private void Start()
        {
            initialized = true;
            Render();
        }

        private void Update()
        {
            if (!initialized || opening == null || saves == null || saves.Session == null ||
                opening.Flow.Screen != OpeningScreen.Lobby) return;
            if (opening.Flow.Modal == LobbyModal.None && HasPanel(LobbyModal.DailyGift))
                opening.TryShowDailyGift();
            if (rendered != opening.Flow.Modal) Render();
        }

        public void OpenPuzzle() { Open(LobbyModal.Puzzle); }
        public void OpenDailyGift() { Open(LobbyModal.DailyGift); }
        public void OpenSettings() { Open(LobbyModal.Settings); }
        public void OpenAccount() { Open(LobbyModal.Account); }
        public void OpenInventory() { Open(LobbyModal.Inventory); }
        public void OpenShop() { Open(LobbyModal.Shop); }
        public void OpenMissions() { Open(LobbyModal.Missions); }
        public void OpenAchievements() { Open(LobbyModal.Achievements); }
        public void OpenHelp() { Open(LobbyModal.Help); }
        public void OpenPrivacy() { Open(LobbyModal.Privacy); }

        private void Open(LobbyModal modal)
        {
            if (opening == null || !HasPanel(modal)) return;
            if (opening.Flow.OpenModal(modal) || opening.Flow.OpenSettingsChild(modal))
            { UnityGameAudio.Play(FeedbackCue.Click); Render(); }
        }

        public void Close()
        {
            if (opening != null && opening.Flow.CloseModal()) Render();
        }

        public void CollectGift()
        {
            if (opening == null || saves == null || saves.Session == null ||
                opening.Flow.Modal != LobbyModal.DailyGift) return;
            var result = saves.Session.Rewards.ClaimGift(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            if (result == RewardResult.Success)
            {
                bool saved = saves.TrySave();
                Close();
                UnityGameAudio.Play(saved ? FeedbackCue.Reward : FeedbackCue.Error);
                if (saved) UnityPandaAnimator.React(FeedbackCue.Reward);
                if (feedback != null) feedback.text = saved ? "Presente coletado!" : saves.LastError;
            }
            else if (giftFeedback != null)
            {
                UnityGameAudio.Play(FeedbackCue.Error);
                giftFeedback.text = result == RewardResult.WalletFull ? "Carteira cheia." :
                    result == RewardResult.AlreadyClaimed ? "Presente já coletado." : "Presente indisponível.";
            }
        }

        private bool HasPanel(LobbyModal id)
        {
            if (panels == null) return false;
            foreach (var binding in panels)
                if (binding != null && binding.id == id && binding.panel != null) return true;
            return false;
        }

        private void Render()
        {
            rendered = opening == null ? LobbyModal.None : opening.Flow.Modal;
            if (panels != null)
                foreach (var binding in panels)
                    if (binding != null && binding.panel != null)
                        binding.panel.SetActive(rendered != LobbyModal.None && binding.id == rendered);
            if (lobbyControls != null)
            {
                lobbyControls.interactable = rendered == LobbyModal.None;
                lobbyControls.blocksRaycasts = rendered == LobbyModal.None;
            }
            if (rendered == LobbyModal.DailyGift && saves != null && saves.Session != null)
            {
                if (giftFeedback != null) giftFeedback.text = "";
                var rewards = saves.Session.Rewards;
                if (giftDescription != null)
                    giftDescription.text = "Sete coletas, sem perder seu progresso por faltar um dia.";
                if (collectGiftButton != null)
                    collectGiftButton.interactable = rewards.IsGiftAvailable(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            }
        }
    }
}
