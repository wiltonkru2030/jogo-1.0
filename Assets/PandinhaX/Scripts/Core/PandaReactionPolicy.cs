namespace PandinhaX.Core
{
    public enum PandaMood { Neutral, Sleep, Tired, Sad, Concerned }
    public static class PandaReactionPolicy
    {
        public static PandaMood Mood(PandaState state)
        {
            if (state.Sleeping) return PandaMood.Sleep;
            if (state.Health < 20 || state.Satiety < 20 || state.Hydration < 20) return PandaMood.Concerned;
            if (state.Energy < 25) return PandaMood.Tired;
            if (state.Joy < 25) return PandaMood.Sad;
            return PandaMood.Neutral;
        }

        public static string Animation(FeedbackCue cue)
        {
            switch (cue)
            {
                case FeedbackCue.Pet: return "happy";
                case FeedbackCue.Feed: case FeedbackCue.Drink: case FeedbackCue.Clean: return "happy";
                case FeedbackCue.Play: case FeedbackCue.LevelUp: return "dance";
                case FeedbackCue.Wake: case FeedbackCue.Reward: return "wave";
                case FeedbackCue.Dress: return "happy";
                default: return null;
            }
        }

        public static string Effect(FeedbackCue cue)
        {
            switch (cue)
            {
                case FeedbackCue.Pet: return "hearts";
                case FeedbackCue.Drink: return "water";
                case FeedbackCue.Clean: return "bubbles";
                case FeedbackCue.Feed: case FeedbackCue.Play: case FeedbackCue.Dress: return "sparkle";
                case FeedbackCue.Reward: case FeedbackCue.LevelUp: return "stars";
                default: return null;
            }
        }
    }
}
