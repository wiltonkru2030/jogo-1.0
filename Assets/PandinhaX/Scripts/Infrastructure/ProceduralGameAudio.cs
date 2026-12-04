using System;
using PandinhaX.Core;
using UnityEngine;

namespace PandinhaX.Infrastructure
{
    // Áudio de protótipo sintetizado no aparelho; nenhuma gravação externa.
    // Notas, envelopes suaves e níveis moderados, substituíveis por arte final.
    internal static class ProceduralGameAudio
    {
        private const int Rate = 22050;

        public static AudioClip Effect(FeedbackCue cue)
        {
            switch (cue)
            {
                case FeedbackCue.Navigate: return Phrase("navigate", .11f, 510, 680);
                case FeedbackCue.Pet: return Phrase("pet", .13f, 660, 880);
                case FeedbackCue.Feed: return Phrase("feed", .10f, 330, 410, 330);
                case FeedbackCue.Drink: return Phrase("drink", .09f, 440, 550, 660);
                case FeedbackCue.Clean: return Phrase("clean", .12f, 620, 820, 1040);
                case FeedbackCue.Play: return Phrase("play", .12f, 520, 780, 650);
                case FeedbackCue.Dress: return Phrase("dress", .14f, 523, 659, 784);
                case FeedbackCue.Sleep: return Phrase("sleep", .20f, 523, 392, 262);
                case FeedbackCue.Wake: return Phrase("wake", .15f, 392, 523, 659);
                case FeedbackCue.Purchase: return Phrase("purchase", .13f, 784, 1047);
                case FeedbackCue.Reward: return Phrase("reward", .17f, 523, 659, 784, 1047);
                case FeedbackCue.LevelUp: return Phrase("level", .18f, 392, 523, 659, 784, 1047);
                case FeedbackCue.Error: return Phrase("error", .12f, 330, 262);
                default: return Phrase("click", .07f, 700);
            }
        }

        private static AudioClip Phrase(string name, float duration, params double[] notes)
        {
            int samples = (int)(duration * Rate);
            var data = new float[samples * notes.Length];
            for (int n = 0; n < notes.Length; n++)
                for (int i = 0; i < samples; i++)
                {
                    double t = (double)i / Rate;
                    double envelope = Math.Sin(Math.PI * i / Math.Max(1, samples - 1));
                    data[n * samples + i] = (float)(.22 * envelope * Tone(notes[n], t));
                }
            return Clip(name, data);
        }

        // Loop original simples de 16s; termina e começa em zero para evitar estalo.
        public static AudioClip Ambient()
        {
            double[][] chords = {
                new double[] {261.626,329.628,391.995}, new double[] {220,261.626,329.628},
                new double[] {174.614,220,261.626}, new double[] {195.998,246.942,293.665}
            };
            int segment = Rate * 4;
            var data = new float[segment * chords.Length];
            for (int c = 0; c < chords.Length; c++)
                for (int i = 0; i < segment; i++)
                {
                    double t = (double)i / Rate;
                    double envelope = Math.Sin(Math.PI * i / (segment - 1));
                    double pad = 0;
                    foreach (double hz in chords[c]) pad += Tone(hz, t);
                    double beat = t % 1.0;
                    int note = Math.Min(3, (int)t) % 3;
                    double pluck = Tone(chords[c][note] * 2, beat) * Math.Sin(Math.PI * beat) * Math.Exp(-3 * beat);
                    data[c * segment + i] = (float)(envelope * (.025 * pad + .045 * pluck));
                }
            return Clip("pandinha_ambient_prototype", data);
        }

        private static double Tone(double hz, double time)
        {
            return .85 * Math.Sin(2 * Math.PI * hz * time) + .15 * Math.Sin(4 * Math.PI * hz * time);
        }

        private static AudioClip Clip(string name, float[] data)
        {
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            if (!clip.SetData(data, 0)) { UnityEngine.Object.Destroy(clip); return null; }
            return clip;
        }
    }
}
