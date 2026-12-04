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
        public WardrobeService Wardrobe { get; private set; }
        public ProgressionService Progression { get; private set; }
        public RewardService Rewards { get; private set; }
        public NavigationService Navigation { get; private set; }
        public PuzzleCampaign Puzzle { get; private set; }
        public TutorialGuide Tutorial { get; private set; }
        public SaveLoadSource LoadSource { get; private set; }

        public GameSession(LocalSaveStore store, long now)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            var loaded = store.Load(now);
            Progress = loaded.Save;
            LoadSource = loaded.Source;
            Panda = new PandaSimulation(Progress.Panda);
            Economy = new EconomyService(Progress, Panda);
            Progression = Economy.Progression;
            Rewards = Economy.Rewards;
            Wardrobe = new WardrobeService(Progress, Economy.Catalog);
            Navigation = new NavigationService(Progress);
            Puzzle = new PuzzleCampaign(Progress.Puzzle, Economy);
            Tutorial = new TutorialGuide(Progress);
            Panda.Advance(now);
            Rewards.Refresh(now);
            // Persiste o relógio aplicado para não simular a mesma ausência de novo.
            store.Save(Progress);
        }

        public void Tick(long now) { Panda.Advance(now); Rewards.Refresh(now); }

        public bool Pet(long now)
        {
            if (!Panda.Pet(now)) return false;
            Progression.AwardPet(now);
            Rewards.Record(CareActivity.Pet, now);
            Tutorial.RecordPet();
            return true;
        }

        public void SaveNow(long now)
        {
            Tick(now);
            store.Save(Progress);
        }
    }
}
