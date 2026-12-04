using System;
using PandinhaX.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    [Serializable]
    public sealed class RewardCardBinding
    {
        public Text title, detail, buttonText;
        public Slider progress;
        public Button claim;
    }

    // Painéis de missões e conquistas leem o domínio, sem prêmios definidos na UI.
    public sealed class UnityRewardPanel : MonoBehaviour
    {
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private UnityOpeningController opening;
        [SerializeField] private bool achievements;
        [SerializeField] private RewardCardBinding[] cards;
        [SerializeField] private Text feedback;
        private bool wired;
        private float nextRefresh;
        private GameSession Session { get { return saves == null ? null : saves.Session; } }
        private static long Now { get { return DateTimeOffset.UtcNow.ToUnixTimeSeconds(); } }

        private void OnEnable()
        {
            if (!wired && cards != null)
            {
                for (int i = 0; i < cards.Length; i++)
                {
                    int slot = i;
                    if (cards[i] != null && cards[i].claim != null) cards[i].claim.onClick.AddListener(() => Claim(slot));
                }
                wired = true;
            }
            if (feedback != null) feedback.text = "";
            Refresh();
        }

        private void Update()
        {
            if (Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + .5f;
            Refresh();
        }

        private void Refresh()
        {
            var session = Session;
            if (session == null || cards == null) return;
            var service = session.Rewards;
            long now = Now;
            bool valid = service.Refresh(now);
            var list = achievements ? service.LifetimeAchievements : service.DailyMissions;
            for (int i = 0; i < cards.Length && i < list.Count; i++)
            {
                var c = cards[i]; var d = list[i];
                int count = Math.Min(d.Target, service.ProgressOf(d.Id, achievements, now));
                bool claimed = service.IsClaimed(d.Id, achievements, now);
                if (c.title != null) c.title.text = d.Name;
                if (c.detail != null) c.detail.text = count + "/" + d.Target + "  ·  " + d.Coins + " moedas" +
                    (d.Gems > 0 ? " + " + d.Gems + " diamantes" : "");
                if (c.progress != null) c.progress.normalizedValue = (float)count / d.Target;
                if (c.claim != null) c.claim.interactable = valid && !claimed && count >= d.Target;
                if (c.buttonText != null) c.buttonText.text = claimed ? "Coletado" : count >= d.Target ? "Coletar" : "Em progresso";
            }
        }

        private void Claim(int slot)
        {
            var s = Session;
            if (s == null || opening == null || opening.Flow.Screen != OpeningScreen.Lobby ||
                opening.Flow.Modal != (achievements ? LobbyModal.Achievements : LobbyModal.Missions)) return;
            var list = achievements ? s.Rewards.LifetimeAchievements : s.Rewards.DailyMissions;
            if (slot < 0 || slot >= list.Count) return;
            var result = achievements ? s.Rewards.ClaimAchievement(list[slot].Id, Now) : s.Rewards.ClaimMission(list[slot].Id, Now);
            bool saved = result == RewardResult.Success && saves.TrySave();
            UnityGameAudio.Play(saved ? FeedbackCue.Reward : FeedbackCue.Error);
            if (feedback != null) feedback.text = result == RewardResult.Success ?
                (saved ? "Recompensa coletada!" : saves.LastError) :
                result == RewardResult.WalletFull ? "Carteira cheia." :
                result == RewardResult.AlreadyClaimed ? "Recompensa já coletada." :
                result == RewardResult.ClockInvalid ? "Confira o horário do aparelho." : "Objetivo ainda não concluído.";
            Refresh();
        }
    }
}
