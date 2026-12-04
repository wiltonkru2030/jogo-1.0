using System;
using PandinhaX.Core;

internal static class AudioPolicySmoke
{
    public static void Run()
    {
        if (FeedbackPolicy.ForCare(ItemKind.Food) != FeedbackCue.Feed ||
            FeedbackPolicy.ForCare(ItemKind.Drink) != FeedbackCue.Drink ||
            FeedbackPolicy.ForCare(ItemKind.Hygiene) != FeedbackCue.Clean ||
            FeedbackPolicy.ForCare(ItemKind.Toy) != FeedbackCue.Play ||
            FeedbackPolicy.ForCare(ItemKind.Outfit) != FeedbackCue.Dress)
            throw new Exception("Feedback de cuidado incorreto.");
        foreach (FeedbackCue cue in Enum.GetValues(typeof(FeedbackCue)))
            if (FeedbackPolicy.ShouldVibrate(cue) != (cue == FeedbackCue.Reward || cue == FeedbackCue.LevelUp))
                throw new Exception("Política de vibração incorreta.");
        var settings = new GameSettings { MusicVolume = -1, EffectsVolume = 2, Vibration = false };
        settings.Normalize();
        if (settings.MusicVolume != 0 || settings.EffectsVolume != 1 || settings.Vibration)
            throw new Exception("Preferência de áudio inválida.");
        Console.WriteLine("Pandinha X: política de áudio aprovada.");
    }
}
