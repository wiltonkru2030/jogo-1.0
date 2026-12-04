using System;
using System.Collections.Generic;
using PandinhaX.Core;
using UnityEngine;

namespace PandinhaX.Infrastructure
{
    [Serializable]
    public sealed class AudioCueBinding
    {
        public FeedbackCue cue;
        public AudioClip clip;
    }

    // Serviço de áudio 2D único na cena inicial. Clips finais podem ser ligados
    // pelo Inspector; na ausência de arte sonora, sintetiza sons originais provisórios.
    public sealed class UnityGameAudio : MonoBehaviour
    {
        public static UnityGameAudio Instance { get; private set; }
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private UnityOpeningController opening;
        [SerializeField] private AudioClip ambientMusic;
        [SerializeField] private AudioCueBinding[] cues;
        private AudioSource music, effects;
        private readonly Dictionary<FeedbackCue, AudioClip> clips = new Dictionary<FeedbackCue, AudioClip>();
        private readonly List<AudioClip> owned = new List<AudioClip>();
        private bool paused, musicStarted;
        private float lastEffect = -10f, lastVibration = -10f;
        private int previousLevel;

        private GameSettings Settings { get { return saves == null || saves.Session == null ? null : saves.Session.Progress.Settings; } }

        private void Awake()
        {
            if (Instance != null && Instance != this) { enabled = false; return; }
            Instance = this;
            music = MakeSource(true);
            effects = MakeSource(false);
            if (cues != null)
                foreach (var entry in cues)
                    if (entry != null && entry.clip != null) clips[entry.cue] = entry.clip;
        }

        private AudioSource MakeSource(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0;
            source.volume = 0;
            return source;
        }

        private void Update()
        {
            if (Settings == null || paused || opening == null || opening.Flow.Screen != OpeningScreen.Lobby) return;
            ApplyPreferences();
            if (!musicStarted)
            {
                musicStarted = true;
                music.clip = ambientMusic != null ? ambientMusic : Own(ProceduralGameAudio.Ambient());
                if (music.clip != null && music.volume > 0f) music.Play();
            }
            else if (music.clip != null)
            {
                if (music.volume <= 0f && music.isPlaying) music.Pause();
                else if (music.volume > 0f && !music.isPlaying) music.UnPause();
                // Inicialmente mudo: UnPause não inicia uma fonte nunca tocada.
                if (music.volume > 0f && !music.isPlaying) music.Play();
            }
            int level = saves.Session.Progression.Level;
            if (previousLevel > 0 && level > previousLevel) PlayInternal(FeedbackCue.LevelUp, true);
            previousLevel = level;
        }

        private void ApplyPreferences()
        {
            var settings = Settings;
            if (settings == null) return;
            music.volume = Mathf.Clamp01(settings.MusicVolume) * .45f;
            effects.volume = Mathf.Clamp01(settings.EffectsVolume) * .65f;
        }

        public static void Play(FeedbackCue cue)
        {
            if (Instance != null) Instance.PlayInternal(cue, false);
        }

        private void PlayInternal(FeedbackCue cue, bool priority)
        {
            var settings = Settings;
            if (settings == null || paused || effects == null || !isActiveAndEnabled) return;
            ApplyPreferences();
            float now = Time.unscaledTime;
            if (effects.volume > 0 && (priority || now - lastEffect >= .075f))
            {
                AudioClip clip;
                if (!clips.TryGetValue(cue, out clip))
                {
                    clip = Own(ProceduralGameAudio.Effect(cue));
                    clips[cue] = clip;
                }
                // Um efeito por vez: evita acumular volume em toques repetidos.
                if (clip != null) { effects.Stop(); effects.clip = clip; effects.Play(); lastEffect = now; }
            }
            if (settings.Vibration && FeedbackPolicy.ShouldVibrate(cue) && now - lastVibration >= 1f)
            {
#if UNITY_ANDROID || UNITY_IOS
                if (!Application.isEditor && SystemInfo.supportsVibration) Handheld.Vibrate();
#endif
                lastVibration = now;
            }
        }

        private AudioClip Own(AudioClip clip) { if (clip != null) owned.Add(clip); return clip; }

        private void OnApplicationPause(bool value)
        {
            paused = value;
            if (music == null || effects == null) return;
            if (paused) { music.Pause(); effects.Stop(); }
            else { ApplyPreferences(); if (music.volume > 0 && musicStarted) music.UnPause(); }
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            Instance = null;
            foreach (var clip in owned) if (clip != null) Destroy(clip);
        }
    }
}
