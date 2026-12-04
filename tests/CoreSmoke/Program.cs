using System;
using PandinhaX.Core;

internal static class Program
{
    private const long Start = 1800000000;
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static bool Near(float actual, float expected)
    {
        return Math.Abs(actual - expected) < 0.001f;
    }

    public static void Main()
    {
        var p = PandaState.Create(Start);
        var sim = new PandaSimulation(p);
        sim.Advance(Start + 3600);
        Check(Near(p.Satiety, 95f) && Near(p.Hydration, 93f)
            && Near(p.Energy, 96f) && Near(p.Hygiene, 97f)
            && Near(p.Joy, 98f), "Desgaste de uma hora incorreto.");
        sim.Advance(Start + 3600);
        sim.Advance(Start);
        Check(Near(p.Satiety, 95f) && p.LastUpdatedUnixSeconds == Start + 3600,
            "Tempo repetido ou regressivo alterou progresso.");

        var offline = PandaState.Create(Start);
        var offlineSim = new PandaSimulation(offline);
        offlineSim.Advance(Start + 48 * 3600);
        Check(Near(offline.Satiety, 60f), "Limite offline de oito horas falhou.");
        offlineSim.Advance(Start + 48 * 3600);
        Check(Near(offline.Satiety, 60f), "Progresso offline aplicado duas vezes.");

        var sleepy = PandaState.Create(Start);
        sleepy.Energy = 10f;
        var sleep = new PandaSimulation(sleepy);
        Check(sleep.StartSleep(Start), "Não iniciou sono.");
        Check(!sleep.Pet(Start), "Carinho aceito durante sono.");
        Check(sleep.Wake(Start + 2 * 3600), "Não acordou.");
        Check(Near(sleepy.Energy, 46f), "Recuperação de energia incorreta.");

        p.Joy = 50f;
        Check(sim.Pet(Start + 3600), "Carinho recusado.");
        Check(!sim.Pet(Start + 3601), "Cooldown falhou.");
        Check(sim.Pet(Start + 3605), "Cooldown não liberou.");
        Check(p.Joy > 55f && p.Joy <= 56f, "Benefício de carinho incorreto.");
        Check(sim.ApplyCare(Start + 3605, 100, 100, 100, 100, 100), "Cuidado recusado.");
        Check(Near(p.Satiety, 100f) && Near(p.Hydration, 100f), "Limite de necessidades falhou.");

        var invalid = PandaState.Create(Start);
        invalid.Health = -50f;
        invalid.Energy = float.NaN;
        invalid.Joy = 200f;
        invalid.Normalize();
        Check(invalid.Health == 0f && invalid.Energy == 0f && invalid.Joy == 100f,
            "Normalização de valores inválidos falhou.");
        Console.WriteLine("Pandinha X: verificações do núcleo concluídas.");
        SaveSmoke.Run();
        EconomySmoke.Run();
        CatalogSmoke.Run();
        ProgressionSmoke.Run();
        RewardSmoke.Run();
        NavigationSmoke.Run();
        ItemPresentationSmoke.Run();
        AudioPolicySmoke.Run();
        ReactionSmoke.Run();
        PuzzleSmoke.Run();
        PuzzleSpecialSmoke.Run();
        PuzzleIntegrationSmoke.Run();
    }
}
