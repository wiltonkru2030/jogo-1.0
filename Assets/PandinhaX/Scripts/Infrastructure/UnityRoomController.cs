using System;
using System.Collections;
using System.Collections.Generic;
using PandinhaX.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    [Serializable]
    public sealed class RoomSpriteBinding
    {
        public string id;
        public Sprite background;
        public Sprite icon;
    }

    // Referências reais de sprites atribuídas no Editor; nenhum caminho Assets
    // é usado para carregar arquivos no APK.
    public sealed class UnityRoomController : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private Text roomTitle;
        [SerializeField] private CanvasGroup backgroundFade;
        [SerializeField] private RoomSpriteBinding[] bindings;
        [SerializeField] private UnitySaveController saves;
        [SerializeField, Min(0f)] private float fadeSeconds = 0.15f;
        private readonly Dictionary<string, RoomSpriteBinding> map = new Dictionary<string, RoomSpriteBinding>();
        private GameSession session;
        private bool transitioning;

        public bool Prepare(GameSession loaded)
        {
            session = null;
            map.Clear();
            if (loaded == null || background == null || bindings == null) return false;
            foreach (var entry in bindings)
            {
                if (entry == null || !NavigationService.IsKnown(entry.id) ||
                    entry.background == null || map.ContainsKey(entry.id)) return false;
                map.Add(entry.id, entry);
            }
            foreach (var room in loaded.Navigation.AvailableRooms)
                if (!map.ContainsKey(room.Id)) return false;
            session = loaded;
            return true;
        }

        public bool ShowCurrentImmediately()
        {
            if (session == null) return false;
            RoomSpriteBinding entry;
            if (!map.TryGetValue(session.Navigation.Current.Id, out entry) || background == null || entry.background == null) return false;
            background.sprite = entry.background;
            background.preserveAspect = true;
            if (roomTitle != null) roomTitle.text = session.Navigation.Current.Name;
            if (backgroundFade != null) backgroundFade.alpha = 1f;
            return true;
        }

        public void SelectRoom(string id) { Navigate(() => session.Navigation.Select(id)); }
        public void NextRoom() { Navigate(() => session.Navigation.Next()); }
        public void PreviousRoom() { Navigate(() => session.Navigation.Previous()); }

        private void Navigate(Func<bool> select)
        {
            if (session == null || transitioning || !isActiveAndEnabled || !select()) return;
            bool saved = saves == null || saves.TrySave();
            UnityGameAudio.Play(saved ? FeedbackCue.Navigate : FeedbackCue.Error);
            StartCoroutine(Transition());
        }

        private IEnumerator Transition()
        {
            transitioning = true;
            yield return Fade(1f, 0f);
            ShowCurrentImmediately();
            if (backgroundFade != null) backgroundFade.alpha = 0f;
            yield return Fade(0f, 1f);
            transitioning = false;
        }

        private IEnumerator Fade(float from, float to)
        {
            if (backgroundFade == null || fadeSeconds <= 0f)
            {
                if (backgroundFade != null) backgroundFade.alpha = to;
                yield break;
            }
            float elapsed = 0f;
            while (elapsed < fadeSeconds)
            {
                backgroundFade.alpha = Mathf.Lerp(from, to, elapsed / fadeSeconds);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            backgroundFade.alpha = to;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            transitioning = false;
            if (session != null) ShowCurrentImmediately();
        }
    }
}
