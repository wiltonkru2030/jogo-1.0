namespace PandinhaX.Core
{
    public enum TutorialStep { Pet, Kitchen, Bathroom, Bedroom, Wardrobe, Done }

    // Guia voluntário por ações reais; não consome itens nem concede prêmios.
    public sealed class TutorialGuide
    {
        private readonly GameSave save;
        public TutorialStep Step { get; private set; }
        public bool Active { get { return Step != TutorialStep.Done; } }
        public TutorialGuide(GameSave save)
        {
            this.save = save;
            Step = save.TutorialCompleted ? TutorialStep.Done : TutorialStep.Pet;
        }
        public string Instruction
        {
            get
            {
                switch (Step)
                {
                    case TutorialStep.Pet: return "Toque no Panda para fazer carinho.";
                    case TutorialStep.Kitchen: return "Visite a cozinha. Em Meus itens, encontre comida e bebida.";
                    case TutorialStep.Bathroom: return "Visite o banheiro para conhecer os cuidados de higiene.";
                    case TutorialStep.Bedroom: return "Visite o quarto. Aqui você pode dormir e acordar.";
                    case TutorialStep.Wardrobe: return "Visite o guarda-roupa para conhecer os trajes.";
                    default: return "";
                }
            }
        }
        public void RecordPet() { if (Step == TutorialStep.Pet) Step = TutorialStep.Kitchen; }
        public void ObserveRoom(string room)
        {
            if (Step == TutorialStep.Kitchen && room == "kitchen") Step = TutorialStep.Bathroom;
            else if (Step == TutorialStep.Bathroom && room == "bathroom") Step = TutorialStep.Bedroom;
            else if (Step == TutorialStep.Bedroom && room == "bedroom") Step = TutorialStep.Wardrobe;
            else if (Step == TutorialStep.Wardrobe && room == "wardrobe") Skip();
        }
        public void Skip() { Step = TutorialStep.Done; save.TutorialCompleted = true; }
        public void Restart() { save.TutorialCompleted = false; Step = TutorialStep.Pet; }
    }
}
