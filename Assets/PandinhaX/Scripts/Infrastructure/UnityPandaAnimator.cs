using System;
using System.Collections.Generic;
using PandinhaX.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    [Serializable]
    public sealed class PandaPoseBinding
    {
        public string id;
        public Sprite[] frames;
    }

    // Único responsável pela apresentação do Panda. Não altera necessidades,
    // recompensas, inventário ou roupa e não depende do volume de áudio.
    public sealed class UnityPandaAnimator : MonoBehaviour
    {
        public static UnityPandaAnimator Instance { get; private set; }
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private UnityOpeningController opening;
        [SerializeField] private Image panda;
        [SerializeField] private Sprite neutral;
        [SerializeField] private PandaPoseBinding[] poses;
        [SerializeField] private OutfitSpriteBinding[] outfits;
        private readonly Dictionary<string, Sprite[]> map = new Dictionary<string, Sprite[]>();
        private readonly Dictionary<string, Sprite> wardrobe = new Dictionary<string, Sprite>();
        private string active;
        private float started, until, nextBlink, blinkUntil;
        private int lastLevel;
        private bool paused;

        private void Awake()
        {
            if (Instance != null && Instance != this) { enabled = false; return; }
            Instance = this;
            if (poses != null)
                foreach (var pose in poses)
                    if (pose != null && !string.IsNullOrEmpty(pose.id) && pose.frames != null && pose.frames.Length > 0)
                        map[pose.id] = pose.frames;
            if (outfits != null)
                foreach (var outfit in outfits)
                    if (outfit != null && outfit.sprite != null && !string.IsNullOrEmpty(outfit.id))
                        wardrobe[outfit.id] = outfit.sprite;
            nextBlink = Time.unscaledTime + 3f;
        }

        public static void React(FeedbackCue cue)
        {
            if (Instance != null) Instance.Begin(cue);
        }

        private void Begin(FeedbackCue cue)
        {
            if (paused || opening == null || opening.Flow.Screen != OpeningScreen.Lobby) return;
            active = PandaReactionPolicy.Animation(cue);
            started = Time.unscaledTime;
            until = started + 1.15f;
            UnityPandaVfx.Show(PandaReactionPolicy.Effect(cue));
        }

        private void Update()
        {
            if (paused || saves == null || saves.Session == null || panda == null ||
                opening == null || opening.Flow.Screen != OpeningScreen.Lobby) return;
            var s = saves.Session;
            var state = s.Progress.Panda;
            float now = Time.unscaledTime;
            int level = s.Progression.Level;
            if (lastLevel > 0 && level > lastLevel) Begin(FeedbackCue.LevelUp);
            lastLevel = level;
            bool reacting = active != null && now < until && !state.Sleeping;
            if (!reacting) active = null;
            Sprite sprite = neutral;
            string outfit = s.Wardrobe.Equipped;
            bool dressed = outfit != WardrobeService.DefaultOutfit && wardrobe.TryGetValue(outfit, out sprite);
            if (!dressed)
            {
                var mood = PandaReactionPolicy.Mood(state);
                if (mood == PandaMood.Sleep) sprite = Frame("blink", 0);
                else if (reacting) sprite = Frame(active, (int)((now - started) * 4));
                else if (mood == PandaMood.Tired) sprite = Frame("tired", 0);
                else if (mood == PandaMood.Sad) sprite = Frame("sad", 0);
                else if (mood == PandaMood.Concerned) sprite = Frame("concerned", 0);
                else
                {
                    if (now >= nextBlink) { blinkUntil = now + .12f; nextBlink = now + 4f; }
                    sprite = now < blinkUntil ? Frame("blink", 0) : neutral;
                }
            }
            if (sprite == null) sprite = neutral;
            if (panda.sprite != sprite) panda.sprite = sprite;
            // Retângulo fixo e aspecto preservado; escala suave, sem deslocar HUD.
            float breathing = (state.Sleeping ? .004f : .008f) * Mathf.Sin(now * 2f);
            float pulse = reacting ? .025f * Mathf.Sin(Mathf.PI * Mathf.Clamp01((now - started) / 1.15f)) : 0f;
            float scale = 1f + breathing + pulse;
            panda.rectTransform.localScale = new Vector3(scale, scale, 1f);
        }

        private Sprite Frame(string key, int index)
        {
            Sprite[] frames;
            if (key == null || !map.TryGetValue(key, out frames)) return neutral;
            return frames[Math.Max(0, index) % frames.Length] ?? neutral;
        }

        private void OnApplicationPause(bool value)
        {
            paused = value;
            active = null;
            blinkUntil = 0;
            nextBlink = Time.unscaledTime + 3f;
        }
        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
