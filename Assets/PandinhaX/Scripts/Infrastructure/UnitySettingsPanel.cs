using PandinhaX.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    // Preferências persistentes; UnityGameAudio aplica os volumes e vibração.
    // Qualidade gráfica e notificações ainda não possuem serviço de execução.
    public sealed class UnitySettingsPanel : MonoBehaviour
    {
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private Slider music, effects;
        [SerializeField] private Toggle vibration;
        [SerializeField] private Text musicValue, effectsValue, qualityValue, feedback;
        private bool loading;
        private GameSettings Settings { get { return saves == null || saves.Session == null ? null : saves.Session.Progress.Settings; } }

        private void OnEnable()
        {
            loading = true;
            var s = Settings;
            if (s != null)
            {
                music.SetValueWithoutNotify(s.MusicVolume);
                effects.SetValueWithoutNotify(s.EffectsVolume);
                vibration.SetIsOnWithoutNotify(s.Vibration);
                UpdateLabels();
            }
            if (feedback != null) feedback.text = "";
            loading = false;
        }

        public void MusicChanged(float value)
        {
            if (loading || Settings == null) return;
            Settings.MusicVolume = Mathf.Clamp01(value);
            UpdateLabels();
        }
        public void EffectsChanged(float value)
        {
            if (loading || Settings == null) return;
            Settings.EffectsVolume = Mathf.Clamp01(value);
            UpdateLabels();
        }
        public void VibrationChanged(bool value)
        {
            if (loading || Settings == null) return;
            Settings.Vibration = value;
        }
        public void SetQuality(string value)
        {
            if (Settings == null || (value != "low" && value != "medium" && value != "high")) return;
            Settings.GraphicsQuality = value;
            UpdateLabels();
        }
        public void SavePreferences()
        {
            if (Settings == null) return;
            bool saved = saves.TrySave();
            UnityGameAudio.Play(saved ? FeedbackCue.Click : FeedbackCue.Error);
            if (feedback != null) feedback.text = saved ? "Preferências salvas." : saves.LastError;
        }
        private void UpdateLabels()
        {
            var s = Settings;
            if (s == null) return;
            if (musicValue != null) musicValue.text = Mathf.RoundToInt(s.MusicVolume * 100) + "%";
            if (effectsValue != null) effectsValue.text = Mathf.RoundToInt(s.EffectsVolume * 100) + "%";
            if (qualityValue != null) qualityValue.text = s.GraphicsQuality == "low" ? "Baixa" : s.GraphicsQuality == "high" ? "Alta" : "Média";
        }
        private void OnDisable() { if (!loading && Settings != null) saves.TrySave(); }
    }
}
