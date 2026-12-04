namespace PandinhaX.Core
{
    // IDs estáveis para trocar sons provisórios por arquivos finais sem mudar a lógica.
    public enum FeedbackCue { Click, Navigate, Pet, Feed, Drink, Clean, Play, Dress, Sleep, Wake, Purchase, Reward, Error, LevelUp }

    public static class FeedbackPolicy
    {
        public static FeedbackCue ForCare(ItemKind kind)
        {
            switch (kind)
            {
                case ItemKind.Food: return FeedbackCue.Feed;
                case ItemKind.Drink: return FeedbackCue.Drink;
                case ItemKind.Hygiene: return FeedbackCue.Clean;
                case ItemKind.Toy: return FeedbackCue.Play;
                default: return FeedbackCue.Dress;
            }
        }

        public static bool ShouldVibrate(FeedbackCue cue)
        {
            return cue == FeedbackCue.Reward || cue == FeedbackCue.LevelUp;
        }
    }
}
