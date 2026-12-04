using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    [Serializable]
    public sealed class PandaEffectBinding
    {
        public string id;
        public Sprite[] frames;
    }

    // Pool fixo de imagens UI, sem instanciar objetos a cada toque.
    public sealed class UnityPandaVfx : MonoBehaviour
    {
        public static UnityPandaVfx Instance { get; private set; }
        [SerializeField] private UnityOpeningController opening;
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private Image[] slots;
        [SerializeField] private PandaEffectBinding[] effects;
        private readonly Dictionary<string, Sprite[]> map = new Dictionary<string, Sprite[]>();
        private float[] starts;
        private int cursor;
        private bool paused;

        private void Awake()
        {
            if (Instance != null && Instance != this) { enabled = false; return; }
            Instance = this;
            starts = new float[slots == null ? 0 : slots.Length];
            if (effects != null)
                foreach (var e in effects)
                    if (e != null && !string.IsNullOrEmpty(e.id) && e.frames != null && e.frames.Length > 0)
                        map[e.id] = e.frames;
            Clear();
        }

        public static void Show(string id)
        {
            if (Instance != null && id != null) Instance.Emit(id);
        }

        private void Emit(string id)
        {
            Sprite[] sprites;
            if (paused || starts == null || starts.Length == 0 || opening == null ||
                opening.Flow.Screen != PandinhaX.Core.OpeningScreen.Lobby || !map.TryGetValue(id, out sprites)) return;
            int count = saves != null && saves.Session != null &&
                saves.Session.Progress.Settings.GraphicsQuality == "low" ? 1 : 2;
            for (int j = 0; j < count; j++)
            {
                int i = cursor++ % starts.Length;
                var image = slots[i];
                if (image == null) continue;
                image.sprite = sprites[j % sprites.Length];
                image.color = Color.white;
                image.raycastTarget = false;
                image.rectTransform.localScale = Vector3.one;
                starts[i] = Time.unscaledTime;
                image.enabled = image.sprite != null;
            }
        }

        private void Update()
        {
            if (starts == null || paused) return;
            for (int i = 0; i < starts.Length; i++)
            {
                var image = slots[i];
                if (image == null || !image.enabled) continue;
                float t = (Time.unscaledTime - starts[i]) / 1.1f;
                if (t >= 1f) { image.enabled = false; continue; }
                image.color = new Color(1,1,1,1 - Mathf.Clamp01(t));
                image.rectTransform.localScale = Vector3.one * (.8f + .35f * t);
            }
        }

        private void Clear()
        {
            if (slots == null) return;
            foreach (var image in slots) if (image != null) image.enabled = false;
        }
        private void OnApplicationPause(bool value) { paused = value; Clear(); }
        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
