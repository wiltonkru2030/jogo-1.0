using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    // Um deslize executa uma única troca e nunca dispara o clique adicional.
    public sealed class PuzzleFruitButton : Button, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private UnityPuzzlePanel panel;
        private int slot, pointerId;
        private bool dragging;

        public void Configure(UnityPuzzlePanel owner, int index) { panel = owner; slot = index; }

        public void OnBeginDrag(PointerEventData data)
        {
            if (!IsInteractable() || data.button != PointerEventData.InputButton.Left || dragging) return;
            dragging = true;
            pointerId = data.pointerId;
            data.eligibleForClick = false;
        }
        public void OnDrag(PointerEventData data)
        {
            if (dragging && data.pointerId == pointerId) data.eligibleForClick = false;
        }
        public void OnEndDrag(PointerEventData data)
        {
            if (!dragging || data.pointerId != pointerId) return;
            dragging = false;
            data.eligibleForClick = false;
            if (IsInteractable() && panel != null)
                panel.Swipe(slot, data.pressPosition, data.position, data.pressEventCamera);
        }
        protected override void OnDisable() { dragging = false; base.OnDisable(); }
    }
}
