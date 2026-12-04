using System;

namespace PandinhaX.Core
{
    // Valores iniciais de balanceamento: ajustar depois dos testes de gameplay.
    [Serializable]
    public sealed class PandaBalance
    {
        public float SatietyLossPerHour = 5f;
        public float HydrationLossPerHour = 7f;
        public float EnergyLossPerHour = 4f;
        public float HygieneLossPerHour = 3f;
        public float JoyLossPerHour = 2f;
        public float SleepEnergyPerHour = 18f;
        public float HealthLossPerHour = 2f;
        public float CriticalNeed = 20f;
        public float MaxOfflineHours = 8f;
        public float PetJoy = 3f;
        public int PetCooldownSeconds = 5;
    }

    public sealed class PandaSimulation
    {
        private readonly PandaState state;
        private readonly PandaBalance balance;
        private long lastPetAt;

        public PandaSimulation(PandaState state, PandaBalance balance = null)
        {
            this.state = state ?? throw new ArgumentNullException(nameof(state));
            if (state.Version != PandaState.CurrentVersion)
                throw new ArgumentException("Versão de progresso não suportada.", nameof(state));
            if (state.LastUpdatedUnixSeconds <= 0)
                throw new ArgumentException("Horário de progresso inválido.", nameof(state));
            this.balance = balance ?? new PandaBalance();
            state.Normalize();
        }

        public PandaState State { get { return state; } }

        // Uma única passagem para o tempo online e offline. Repetir o mesmo
        // horário não duplica a recuperação; relógio atrasado não reduz a data salva.
        public void Advance(long utcUnixSeconds)
        {
            if (utcUnixSeconds <= state.LastUpdatedUnixSeconds) return;
            double elapsedHours = (utcUnixSeconds - (double)state.LastUpdatedUnixSeconds) / 3600d;
            float hours = (float)Math.Min(elapsedHours, Rate(balance.MaxOfflineHours));
            state.LastUpdatedUnixSeconds = utcUnixSeconds;

            state.Satiety -= Rate(balance.SatietyLossPerHour) * hours;
            state.Hydration -= Rate(balance.HydrationLossPerHour) * hours;
            state.Hygiene -= Rate(balance.HygieneLossPerHour) * hours;
            state.Joy -= Rate(balance.JoyLossPerHour) * hours;
            state.Energy += (state.Sleeping ? Rate(balance.SleepEnergyPerHour) : -Rate(balance.EnergyLossPerHour)) * hours;
            state.Normalize();

            float critical = PandaState.Clamp(balance.CriticalNeed);
            if (state.Satiety < critical || state.Hydration < critical || state.Hygiene < critical || state.Energy < critical)
                state.Health -= Rate(balance.HealthLossPerHour) * hours;
            state.Normalize();
            // Saúde zero não mata nem apaga o Panda.
        }

        public bool StartSleep(long utcUnixSeconds)
        {
            Advance(utcUnixSeconds);
            if (state.Sleeping) return false;
            state.Sleeping = true;
            return true;
        }

        public bool Wake(long utcUnixSeconds)
        {
            Advance(utcUnixSeconds);
            if (!state.Sleeping) return false;
            state.Sleeping = false;
            return true;
        }

        public bool Pet(long utcUnixSeconds)
        {
            Advance(utcUnixSeconds);
            if (state.Sleeping || utcUnixSeconds < state.LastUpdatedUnixSeconds) return false;
            if (lastPetAt > 0 && utcUnixSeconds - lastPetAt < Math.Max(0, balance.PetCooldownSeconds))
                return false;
            lastPetAt = utcUnixSeconds;
            state.Joy = PandaState.Clamp(state.Joy + Rate(balance.PetJoy));
            return true;
        }

        // Chamado pela futura camada de inventário após validar o consumo.
        // Não concede itens, moedas nem XP: a transação pertence à economia.
        internal bool ApplyCare(long utcUnixSeconds, float satiety, float hydration, float hygiene, float joy, float health)
        {
            Advance(utcUnixSeconds);
            if (state.Sleeping || utcUnixSeconds < state.LastUpdatedUnixSeconds) return false;
            state.Satiety += Rate(satiety);
            state.Hydration += Rate(hydration);
            state.Hygiene += Rate(hygiene);
            state.Joy += Rate(joy);
            state.Health += Rate(health);
            state.Normalize();
            return true;
        }

        private static float Rate(float value)
        {
            return float.IsNaN(value) || float.IsInfinity(value) || value < 0f ? 0f : value;
        }
    }
}
