using System;
using System.IO;
using System.Text.Json;
using PandinhaX.Core;

internal static class NavigationSmoke
{
    private const long Start = 1800000000;
    private sealed class Codec : IGameSaveCodec
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { IncludeFields = true };
        public string Encode(GameSave save) { return JsonSerializer.Serialize(save, Options); }
        public GameSave Decode(string json) { return JsonSerializer.Deserialize<GameSave>(json, Options); }
    }

    private static void Check(bool result, string message)
    {
        if (!result) throw new Exception(message);
    }

    public static void Run()
    {
        string directory = Path.Combine(Path.GetTempPath(), "pandinha-nav-" + Guid.NewGuid().ToString("N"));
        try
        {
            var store = new LocalSaveStore(directory, new Codec());
            var session = new GameSession(store, Start);
            var navigation = session.Navigation;
            Check(navigation.AvailableRooms.Count == 5 && navigation.Current.Id == "living_room", "Sala inicial.");
            Check(navigation.Previous() && navigation.Current.Id == "wardrobe", "Ciclo anterior.");
            Check(navigation.Next() && navigation.Current.Id == "living_room", "Ciclo seguinte.");
            Check(!navigation.Select("unknown") && !navigation.Select("living_room"), "Destino inválido ou repetido.");
            Check(navigation.Select("kitchen") && navigation.Current.BackgroundPath.EndsWith("/cozinha.jpg"), "Cozinha.");
            Check(session.Progress.Panda.Satiety == 100 && session.Progress.EquippedOutfit == "default", "Navegação alterou Panda.");

            var opening = new OpeningFlow();
            Check(opening.Screen == OpeningScreen.Splash && !opening.OpenModal(LobbyModal.Settings), "Splash.");
            Check(!opening.LobbyPrepared() && opening.BeginLoading(), "Loading inicial.");
            opening.Fail("Falha simulada.");
            Check(opening.Screen == OpeningScreen.Error && opening.BeginLoading(), "Nova tentativa.");
            Check(opening.AcceptSession(session) && opening.Stage == LoadingStage.PrepareLobby, "Save restaurado.");
            Check(opening.LobbyPrepared() && opening.Screen == OpeningScreen.Welcome && navigation.Current.Id == "living_room", "Boas-vindas.");
            Check(opening.ContinueAsGuest() && session.Progress.WelcomeCompleted && opening.Screen == OpeningScreen.Lobby, "Visitante.");
            Check(!opening.TryShowDailyGift(Start, true), "Recompensa interrompeu tutorial.");
            Check(opening.OpenModal(LobbyModal.Settings) && !opening.OpenModal(LobbyModal.Shop), "Modais concorrentes.");
            Check(opening.OpenSettingsChild(LobbyModal.Account) && opening.Modal == LobbyModal.Account, "Minha conta.");
            Check(opening.CloseModal() && opening.Modal == LobbyModal.Settings, "Retorno a configurações.");
            Check(!opening.TryShowDailyGift(Start, false) && opening.CloseModal(), "Recompensa sobre configurações.");
            session.Tutorial.Skip();
            Check(opening.TryShowDailyGift(Start, false) && opening.Modal == LobbyModal.DailyGift, "Recompensa disponível.");
            Check(opening.CloseModal() && !opening.TryShowDailyGift(Start, false), "Pop-up repetido.");
            navigation.Select("bedroom");
            session.SaveNow(Start);
            var restored = new GameSession(store, Start);
            Check(restored.Navigation.Current.Id == "bedroom", "Ambiente não persistiu.");
            var returning = new OpeningFlow();
            returning.BeginLoading();
            returning.AcceptSession(restored);
            returning.LobbyPrepared();
            Check(returning.Screen == OpeningScreen.Lobby && restored.Navigation.Current.Id == "living_room", "Retorno sem boas-vindas.");
            Check(returning.OpenModal(LobbyModal.DailyGift) && returning.CloseModal() && !returning.TryShowDailyGift(Start, false), "Calendário manual não deve disparar novo pop-up.");
            Console.WriteLine("Pandinha X: testes de navegação e abertura concluídos.");
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }
}
