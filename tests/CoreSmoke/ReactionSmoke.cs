using System;
using PandinhaX.Core;

internal static class ReactionSmoke
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
    public static void Run()
    {
        var p = PandaState.Create(1800000000);
        Check(PandaReactionPolicy.Mood(p) == PandaMood.Neutral, "Estado neutro.");
        p.Joy = 10;
        Check(PandaReactionPolicy.Mood(p) == PandaMood.Sad, "Tristeza.");
        p.Energy = 10;
        Check(PandaReactionPolicy.Mood(p) == PandaMood.Tired, "Prioridade de cansaço.");
        p.Hydration = 10;
        Check(PandaReactionPolicy.Mood(p) == PandaMood.Concerned, "Necessidade crítica.");
        p.Sleeping = true;
        Check(PandaReactionPolicy.Mood(p) == PandaMood.Sleep, "Prioridade de sono.");
        Check(PandaReactionPolicy.Animation(FeedbackCue.Pet) == "happy" &&
              PandaReactionPolicy.Effect(FeedbackCue.Pet) == "hearts", "Carinho.");
        Check(PandaReactionPolicy.Animation(FeedbackCue.Play) == "dance" &&
              PandaReactionPolicy.Effect(FeedbackCue.Clean) == "bubbles", "Cuidado.");
        Check(PandaReactionPolicy.Effect(FeedbackCue.Error) == null &&
              PandaReactionPolicy.Animation(FeedbackCue.Error) == null, "Não celebrar erro.");
        Check(PandaReactionPolicy.Effect(FeedbackCue.LevelUp) == "stars", "Evolução.");
        Console.WriteLine("Pandinha X: regras de reações aprovadas.");
    }
}
