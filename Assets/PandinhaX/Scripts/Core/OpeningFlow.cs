using System;

namespace PandinhaX.Core
{
    public enum OpeningScreen { Splash, Loading, Welcome, Lobby, Error }
    public enum LobbyModal { None, DailyGift, Settings, Account, Inventory, Shop, Missions, Achievements, Help, Privacy, Puzzle }
    public enum LoadingStage { RestoreSave, PrepareLobby, Ready }

    // Estado de interface independente da engine. Progresso indica etapas
    // concluídas, não porcentagem de bytes carregados ou tempo estimado.
    public sealed class OpeningFlow
    {
        private GameSession session;
        private bool dailyPromptShown;
        private LobbyModal parentModal;
        public OpeningScreen Screen { get; private set; } = OpeningScreen.Splash;
        public LobbyModal Modal { get; private set; }
        public LoadingStage Stage { get; private set; } = LoadingStage.RestoreSave;
        public string ErrorMessage { get; private set; }

        public bool BeginLoading()
        {
            if (Screen != OpeningScreen.Splash && Screen != OpeningScreen.Error) return false;
            Screen = OpeningScreen.Loading;
            Stage = LoadingStage.RestoreSave;
            Modal = LobbyModal.None;
            parentModal = LobbyModal.None;
            ErrorMessage = null;
            session = null;
            return true;
        }

        public bool AcceptSession(GameSession loaded)
        {
            if (Screen != OpeningScreen.Loading || Stage != LoadingStage.RestoreSave || loaded == null) return false;
            session = loaded;
            Stage = LoadingStage.PrepareLobby;
            return true;
        }

        public bool LobbyPrepared()
        {
            if (Screen != OpeningScreen.Loading || Stage != LoadingStage.PrepareLobby || session == null) return false;
            Stage = LoadingStage.Ready;
            // Abertura sempre na sala, sem alterar o estado do Panda.
            session.Navigation.Select("living_room");
            Screen = session.Progress.WelcomeCompleted ? OpeningScreen.Lobby : OpeningScreen.Welcome;
            return true;
        }

        // Boas-vindas não representam consentimento legal nem autorização de microfone.
        public bool ContinueAsGuest()
        {
            if (Screen != OpeningScreen.Welcome || session == null) return false;
            session.Progress.WelcomeCompleted = true;
            Screen = OpeningScreen.Lobby;
            return true;
        }

        public void Fail(string message)
        {
            if (Screen != OpeningScreen.Loading) return;
            ErrorMessage = string.IsNullOrWhiteSpace(message) ? "Não foi possível preparar o jogo." : message;
            Screen = OpeningScreen.Error;
            Modal = LobbyModal.None;
        }

        public bool TryShowDailyGift(long now, bool tutorialActive)
        {
            if (Screen != OpeningScreen.Lobby || Modal != LobbyModal.None || tutorialActive ||
                dailyPromptShown || session == null || session.Tutorial.Active || !session.Rewards.IsGiftAvailable(now)) return false;
            dailyPromptShown = true;
            Modal = LobbyModal.DailyGift;
            return true;
        }

        public bool OpenModal(LobbyModal modal)
        {
            if (Screen != OpeningScreen.Lobby || Modal != LobbyModal.None || modal == LobbyModal.None ||
                !Enum.IsDefined(typeof(LobbyModal), modal)) return false;
            Modal = modal;
            if (modal == LobbyModal.DailyGift) dailyPromptShown = true;
            return true;
        }

        public bool OpenSettingsChild(LobbyModal modal)
        {
            if (Screen != OpeningScreen.Lobby || Modal != LobbyModal.Settings ||
                (modal != LobbyModal.Account && modal != LobbyModal.Help && modal != LobbyModal.Privacy)) return false;
            parentModal = LobbyModal.Settings;
            Modal = modal;
            return true;
        }

        public bool CloseModal()
        {
            if (Modal == LobbyModal.None) return false;
            Modal = parentModal;
            parentModal = LobbyModal.None;
            return true;
        }
    }
}
