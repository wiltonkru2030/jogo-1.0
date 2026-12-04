using System;

namespace PandinhaX.Core
{
    // Dados serializáveis sem depender de MonoBehaviour, cenas ou sprites.
    [Serializable]
    public sealed class PandaState
    {
        public const int CurrentVersion = 1;
        public int Version = CurrentVersion;
        public float Satiety = 100f;
        public float Hydration = 100f;
        public float Energy = 100f;
        public float Hygiene = 100f;
        public float Joy = 100f;
        public float Health = 100f;
        public bool Sleeping;
        public long LastUpdatedUnixSeconds;

        public static PandaState Create(long utcUnixSeconds)
        {
            if (utcUnixSeconds <= 0) throw new ArgumentOutOfRangeException(nameof(utcUnixSeconds));
            return new PandaState { LastUpdatedUnixSeconds = utcUnixSeconds };
        }

        // Validação também utilizada ao carregar dados salvos.
        public void Normalize()
        {
            Satiety = Clamp(Satiety);
            Hydration = Clamp(Hydration);
            Energy = Clamp(Energy);
            Hygiene = Clamp(Hygiene);
            Joy = Clamp(Joy);
            Health = Clamp(Health);
        }

        internal static float Clamp(float value)
        {
            if (float.IsNaN(value) || float.IsNegativeInfinity(value)) return 0f;
            if (value < 0f) return 0f;
            if (value > 100f) return 100f;
            return value;
        }
    }
}
