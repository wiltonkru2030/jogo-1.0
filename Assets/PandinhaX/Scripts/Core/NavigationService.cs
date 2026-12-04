using System;
using System.Collections.Generic;

namespace PandinhaX.Core
{
    public sealed class RoomDefinition
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public string BackgroundPath { get; private set; }
        public string IconPath { get; private set; }
        internal RoomDefinition(string id, string name, string background, string icon)
        {
            Id = id; Name = name;
            BackgroundPath = "Assets/PandinhaX/Art/Environments/" + background + ".jpg";
            IconPath = "Assets/PandinhaX/Art/Icons/" + icon + ".png";
        }
    }

    // Ordem fixa do menu e das setas. Navegar não altera necessidades ou traje.
    public sealed class NavigationService
    {
        private readonly GameSave save;
        private static readonly RoomDefinition[] Rooms = {
            new RoomDefinition("living_room", "Sala", "sala_de_estar", "pandinha_casa_cutout"),
            new RoomDefinition("kitchen", "Cozinha", "cozinha", "pandinha_cozinha_cutout"),
            new RoomDefinition("bathroom", "Banheiro", "banheiro", "pandinha_banheiro_cutout"),
            new RoomDefinition("bedroom", "Quarto", "quarto", "pandinha_quarto_cutout"),
            new RoomDefinition("wardrobe", "Guarda-roupa", "guarda_roupa", "ui_roupas_cutout")
        };

        public NavigationService(GameSave save)
        {
            this.save = save ?? throw new ArgumentNullException(nameof(save));
            if (!IsKnown(save.CurrentRoom)) save.CurrentRoom = Rooms[0].Id;
        }

        public IReadOnlyList<RoomDefinition> AvailableRooms { get { return Array.AsReadOnly(Rooms); } }
        public RoomDefinition Current { get { return Rooms[IndexOf(save.CurrentRoom) < 0 ? 0 : IndexOf(save.CurrentRoom)]; } }
        public static bool IsKnown(string id) { return IndexOf(id) >= 0; }

        public bool Select(string id)
        {
            if (!IsKnown(id) || id == save.CurrentRoom) return false;
            save.CurrentRoom = id;
            return true;
        }

        public bool Next() { return Move(1); }
        public bool Previous() { return Move(-1); }

        private bool Move(int direction)
        {
            int index = IndexOf(Current.Id);
            return Select(Rooms[(index + direction + Rooms.Length) % Rooms.Length].Id);
        }

        private static int IndexOf(string id) { return Array.FindIndex(Rooms, x => x.Id == id); }
    }
}
