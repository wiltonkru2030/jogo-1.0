using System;

namespace PandinhaX.Core
{
    [Serializable]
    public sealed class GameSettings
    {
        public float MusicVolume = 0.8f;
        public float EffectsVolume = 0.8f;
        public bool Vibration = true;
        public bool Notifications;
        public string Language = "pt-BR";
        public string GraphicsQuality = "medium";

        public void Normalize()
        {
            MusicVolume = Unit(MusicVolume);
            EffectsVolume = Unit(EffectsVolume);
            Language = "pt-BR";
            if (GraphicsQuality != "low" && GraphicsQuality != "medium" && GraphicsQuality != "high")
                GraphicsQuality = "medium";
        }

        private static float Unit(float value)
        {
            if (float.IsNaN(value) || value < 0f) return 0f;
            return Math.Min(1f, value);
        }
    }

    [Serializable]
    public sealed class GameSave
    {
        public const int CurrentVersion = 5;
        // Sem valor padrão: versões ausentes devem ser rejeitadas pelo codec.
        public int Version;
        public PandaState Panda;
        public GameSettings Settings;
        public InventoryState Inventory;
        public WalletState Wallet;
        public ProgressionState Progression;
        public RewardState Rewards;
        public PuzzleProgressState Puzzle;
        public bool WelcomeCompleted;
        public bool TutorialCompleted;
        public string CurrentRoom;
        public string EquippedOutfit;

        public static GameSave Create(long now)
        {
            return new GameSave {
                Version = CurrentVersion,
                Panda = PandaState.Create(now),
                Settings = new GameSettings(),
                Inventory = InventoryState.Starter(),
                Wallet = new WalletState(),
                Progression = new ProgressionState(),
                Rewards = new RewardState(),
                Puzzle = new PuzzleProgressState(),
                CurrentRoom = "living_room",
                EquippedOutfit = "default"
            };
        }

        public void Validate()
        {
            if (Version > CurrentVersion || (Panda != null && Panda.Version > PandaState.CurrentVersion))
                throw new SaveVersionException("Progresso criado por uma versão mais recente do jogo.");
            // Migração do save anterior: preserva o Panda e concede o kit inicial uma vez.
            if (Version == 1 && Panda != null && Settings != null &&
                Panda.Version == PandaState.CurrentVersion && Panda.LastUpdatedUnixSeconds > 0)
            {
                Inventory = InventoryState.Starter();
                Wallet = new WalletState();
                Version = 2;
            }
            if (Version == 2)
            {
                Progression = new ProgressionState();
                Version = 3;
            }
            if (Version == 3)
            {
                Rewards = new RewardState();
                Version = 4;
            }
            if (Version == 4)
            {
                Puzzle = new PuzzleProgressState();
                Version = CurrentVersion;
            }
            if (Version != CurrentVersion || Panda == null || Settings == null || Inventory == null || Wallet == null || Progression == null || Rewards == null || Puzzle == null ||
                Panda.Version != PandaState.CurrentVersion || Panda.LastUpdatedUnixSeconds <= 0)
                throw new SaveDataException("Estrutura de progresso inválida.");
            Panda.Normalize();
            Settings.Normalize();
            Inventory.Validate();
            Wallet.Validate();
            Progression.Validate();
            Rewards.Validate();
            Puzzle.Validate();
            switch (CurrentRoom)
            {
                case "living_room": case "kitchen": case "bathroom": case "bedroom": case "wardrobe":
                    break;
                default: CurrentRoom = "living_room"; break;
            }
            if (EquippedOutfit != WardrobeService.DefaultOutfit &&
                !new WardrobeService(this, new ItemCatalog()).Owns(EquippedOutfit))
                EquippedOutfit = WardrobeService.DefaultOutfit;
        }
    }

    public sealed class SaveDataException : Exception
    {
        public SaveDataException(string message) : base(message) {}
        public SaveDataException(string message, Exception inner) : base(message, inner) {}
    }

    public sealed class SaveVersionException : Exception
    {
        public SaveVersionException(string message) : base(message) {}
    }
}
