using UnityEngine;

namespace PandinhaX.Infrastructure
{
    // Aplicar somente à camada de controles, não ao cenário de fundo.
    [RequireComponent(typeof(RectTransform))]
    public sealed class UnitySafeArea : MonoBehaviour
    {
        private Rect previous;
        private Vector2Int resolution;
        private void LateUpdate()
        {
            Rect area = Screen.safeArea;
            var size = new Vector2Int(Screen.width, Screen.height);
            if (size.x <= 0 || size.y <= 0 || (area == previous && size == resolution)) return;
            var rect = (RectTransform)transform;
            rect.anchorMin = new Vector2(area.xMin / size.x, area.yMin / size.y);
            rect.anchorMax = new Vector2(area.xMax / size.x, area.yMax / size.y);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            previous = area;
            resolution = size;
        }
    }
}
