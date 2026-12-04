using System;
using System.Collections;
using PandinhaX.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    // Colocar em objeto sempre ativo da futura cena inicial, fora dos painéis.
    public sealed class UnityOpeningController : MonoBehaviour
    {
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private UnityRoomController rooms;
        [SerializeField] private GameObject splash, loading, welcome, lobby, error;
        [SerializeField] private Slider progress;
        [SerializeField] private Text status, errorText;
        [SerializeField, Min(0f)] private float splashSeconds = 1.25f;
        public OpeningFlow Flow { get; private set; } = new OpeningFlow();
        private bool running;
        private bool tutorialActive;
        private float lobbyEnteredAt;

        private IEnumerator Start()
        {
            Render();
            yield return new WaitForSecondsRealtime(splashSeconds);
            yield return LoadGame();
        }

        private IEnumerator LoadGame()
        {
            if (running || !Flow.BeginLoading()) yield break;
            running = true;
            Render();
            ShowProgress(0f, "Restaurando progresso...");
            yield return null;
            if (saves == null || !saves.TryInitialize() || !Flow.AcceptSession(saves.Session))
            {
                Flow.Fail(saves == null ? "Controlador de salvamento não configurado." : saves.LastError);
                Finish(); yield break;
            }
            ShowProgress(0.5f, "Preparando sua casa...");
            yield return null;
            if (rooms == null || !rooms.Prepare(saves.Session))
            {
                Flow.Fail("Não foi possível preparar os ambientes.");
                Finish(); yield break;
            }
            if (!Flow.LobbyPrepared() || !rooms.ShowCurrentImmediately())
            {
                // A preparação verifica todos os sprites antes de concluir.
                Debug.LogError("Não foi possível exibir o ambiente inicial.");
                Finish(); yield break;
            }
            ShowProgress(1f, "Tudo pronto!");
            yield return null;
            Finish();
        }

        private void Finish()
        {
            running = false;
            Render();
        }

        public void Retry()
        {
            if (!running && Flow.Screen == OpeningScreen.Error) StartCoroutine(LoadGame());
        }

        public void ContinueAsGuest()
        {
            if (!Flow.ContinueAsGuest()) return;
            saves.TrySave();
            Render();
        }

        public void SetTutorialActive(bool active) { tutorialActive = active; }

        public bool TryShowDailyGift()
        {
            if (Time.unscaledTime - lobbyEnteredAt < 1f) return false;
            return Flow.TryShowDailyGift(DateTimeOffset.UtcNow.ToUnixTimeSeconds(), tutorialActive);
        }

        private void Render()
        {
            Set(splash, Flow.Screen == OpeningScreen.Splash);
            Set(loading, Flow.Screen == OpeningScreen.Loading);
            Set(welcome, Flow.Screen == OpeningScreen.Welcome);
            Set(lobby, Flow.Screen == OpeningScreen.Lobby);
            Set(error, Flow.Screen == OpeningScreen.Error);
            if (errorText != null) errorText.text = Flow.ErrorMessage ?? "";
            if (Flow.Screen == OpeningScreen.Lobby) lobbyEnteredAt = Time.unscaledTime;
        }

        private void ShowProgress(float value, string message)
        {
            if (progress != null) progress.normalizedValue = value;
            if (status != null) status.text = message;
        }

        private static void Set(GameObject panel, bool visible)
        {
            if (panel != null) panel.SetActive(visible);
        }
    }
}
