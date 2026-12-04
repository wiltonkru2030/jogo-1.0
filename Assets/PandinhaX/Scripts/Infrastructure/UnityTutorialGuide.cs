using UnityEngine;
using UnityEngine.UI;
using PandinhaX.Core;

namespace PandinhaX.Infrastructure
{
    public sealed class UnityTutorialGuide : MonoBehaviour
    {
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private UnityOpeningController opening;
        [SerializeField] private GameObject banner;
        [SerializeField] private Text instruction;
        private TutorialStep? previous;

        private void Update()
        {
            if (saves == null || saves.Session == null || opening == null) return;
            var guide = saves.Session.Tutorial;
            if (opening.Flow.Screen == OpeningScreen.Lobby && opening.Flow.Modal == LobbyModal.None)
            {
                bool active = guide.Active;
                guide.ObserveRoom(saves.Session.Navigation.Current.Id);
                if (active && !guide.Active) saves.TrySave();
            }
            bool visible = guide.Active && opening.Flow.Screen == OpeningScreen.Lobby && opening.Flow.Modal == LobbyModal.None;
            if (banner.activeSelf != visible) banner.SetActive(visible);
            if (previous != guide.Step) { instruction.text = guide.Instruction; previous = guide.Step; }
        }
        public void Skip()
        {
            if (saves == null || saves.Session == null) return;
            saves.Session.Tutorial.Skip();
            saves.TrySave();
        }
        public void Replay()
        {
            if (saves == null || saves.Session == null) return;
            saves.Session.Tutorial.Restart();
            saves.TrySave();
        }
    }
}
