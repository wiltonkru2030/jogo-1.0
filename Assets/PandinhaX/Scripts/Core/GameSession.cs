using System;

namespace PandinhaX.Core
{
    // Coordenador de sessão. O futuro controlador Unity chama Tick e SaveNow.
    public sealed class GameSession
    {
        private readonly LocalSaveStore store;
        public GameSave Progress { get; private set; }
        public PandaSimulation Panda { get; private set; }
        public EconomyService Economy { get; private set; }
        public SaveLoadSource LoadSource { get; private set; }

        public GameSession(LocalSaveStore store, long now)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            var loaded = store.Load(now);
            Progress = loaded.Save;
            LoadSource = loaded.Source;
            Panda = new PandaSimulation(Progress.Panda);
            Economy = new EconomyService(Progress, Panda);
            Panda.Advance(now);
            // Persiste o relógio aplicado para não simular a mesma ausência de novo.
            store.Save(Progress);
        }

        public void Tick(long now) { Panda.Advance(now); }

        public void SaveNow(long now)
        {
            Panda.Advance(now);
            store.Save(Progress);
        }
    }
}
