using System;
using PandinhaX.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    public sealed class UnityGiftCalendar : MonoBehaviour
    {
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private Text[] days;
        [SerializeField] private Image[] tiles;
        [SerializeField] private Text status;
        [SerializeField] private Button collect;
        private float nextRefresh;
        private static readonly Color Done = new Color32(179, 230, 213, 255);
        private static readonly Color Ready = new Color32(255, 201, 102, 255);
        private static readonly Color Pending = new Color32(255, 255, 255, 255);

        private void OnEnable() { Refresh(); }
        private void Update()
        {
            if (Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + .5f;
            Refresh();
        }

        private void Refresh()
        {
            if (saves == null || saves.Session == null) return;
            var service = saves.Session.Rewards;
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            bool valid = service.Refresh(now);
            bool available = valid && service.IsGiftAvailable(now);
            int collected = service.CalendarCollectedDays(now);
            for (int i = 0; i < 7; i++)
            {
                int day = i + 1;
                bool done = day <= collected;
                bool ready = available && day == service.NextGiftDay;
                if (days != null && i < days.Length && days[i] != null)
                    days[i].text = "Dia " + day + "\n" + service.GiftCoinsForDay(day) + " moedas" +
                        (service.GiftGemsForDay(day) > 0 ? "\n+ 2 diamantes" : "") +
                        "\n" + (done ? "Coletado" : ready ? "Disponível" : "Aguardando");
                if (tiles != null && i < tiles.Length && tiles[i] != null)
                    tiles[i].color = done ? Done : ready ? Ready : Pending;
            }
            if (collect != null) collect.interactable = available;
            if (status != null) status.text = !valid ? "Confira o horário do aparelho." :
                available ? "Seu presente está disponível!" :
                "Próxima coleta: " + DateTimeOffset.FromUnixTimeSeconds((now / 86400 + 1) * 86400).ToLocalTime().ToString("dd/MM HH:mm");
        }
    }
}
