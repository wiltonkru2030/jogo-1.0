using System;
using System.IO;
using System.Text.Json;
using PandinhaX.Core;

internal static class SaveSmoke
{
    private const long Start = 1800000000;
    private sealed class Codec : IGameSaveCodec
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { IncludeFields = true };
        public string Encode(GameSave save) { return JsonSerializer.Serialize(save, Options); }
        public GameSave Decode(string json)
        {
            try { return JsonSerializer.Deserialize<GameSave>(json, Options); }
            catch (JsonException ex) { throw new SaveDataException("JSON inválido.", ex); }
        }
    }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
    private static void Throws<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new Exception("Era esperado erro " + typeof(T).Name);
    }

    public static void Run()
    {
        string directory = Path.Combine(Path.GetTempPath(), "pandinha-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            var codec = new Codec();
            var store = new LocalSaveStore(directory, codec);
            var first = store.Load(Start);
            Check(first.Source == SaveLoadSource.NewGame, "Não reconheceu primeiro acesso.");
            first.Save.Panda.Energy = 42f;
            first.Save.Settings.MusicVolume = 0.3f;
            first.Save.WelcomeCompleted = true;
            first.Save.Inventory.Add("astronauta", 1);
            first.Save.EquippedOutfit = "astronauta";
            first.Save.Progression.TotalXp = 75;
            new RewardService(first.Save).ClaimGift(Start);
            first.Save.Wallet.Coins = 137;
            first.Save.Inventory.Add("bamboo", 4);
            store.Save(first.Save);
            var restored = store.Load(Start);
            Check(restored.Source == SaveLoadSource.Primary && restored.Save.Panda.Energy == 42f
                && restored.Save.Settings.MusicVolume == 0.3f && restored.Save.WelcomeCompleted
                && restored.Save.Rewards.LastGiftDay == Start / 86400L && restored.Save.Progression.TotalXp == 75 && restored.Save.EquippedOutfit == "astronauta"
                && restored.Save.Wallet.Coins == 137 && restored.Save.Inventory.QuantityOf("bamboo") == 4, "Restauração incompleta.");

            first.Save.Panda.Energy = 51f;
            store.Save(first.Save);
            string path = Path.Combine(directory, "pandinha-save.json");
            string bak = path + ".bak";
            string healthyBackup = File.ReadAllText(bak);
            File.WriteAllText(path, "{");
            var recovered = store.Load(Start);
            Check(recovered.Source == SaveLoadSource.Backup && recovered.Save.Panda.Energy == 42f,
                "Backup não recuperado.");
            store.Save(recovered.Save);
            Check(File.ReadAllText(bak) == healthyBackup, "Backup saudável foi sobrescrito.");
            Check(store.Load(Start).Source == SaveLoadSource.Primary, "Reparo falhou.");

            File.WriteAllText(path, "{\"Version\":999}");
            Throws<SaveVersionException>(() => store.Load(Start));
            Throws<SaveVersionException>(() => store.Save(first.Save));
            Check(File.ReadAllText(path) == "{\"Version\":999}", "Versão futura sobrescrita.");

            File.WriteAllText(path, "{");
            File.WriteAllText(bak, "{");
            Throws<SaveDataException>(() => store.Load(Start));
            Throws<SaveDataException>(() => store.Save(first.Save));
            Check(File.ReadAllText(path) == "{" && File.ReadAllText(bak) == "{",
                "Arquivos danificados foram sobrescritos.");

            string second = Path.Combine(directory, "offline");
            var offlineStore = new LocalSaveStore(second, codec);
            new GameSession(offlineStore, Start);
            var resumed = new GameSession(offlineStore, Start + 3600);
            Check(Math.Abs(resumed.Progress.Panda.Satiety - 95f) < 0.001f, "Ausência não aplicada.");
            var again = new GameSession(offlineStore, Start + 3600);
            Check(Math.Abs(again.Progress.Panda.Satiety - 95f) < 0.001f, "Ausência duplicada.");
            Console.WriteLine("Pandinha X: testes de salvamento concluídos.");
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }
}
