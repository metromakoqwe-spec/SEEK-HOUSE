
using UnityEngine;
using UnityEngine.UI;

namespace SeekHouse.UI
{
    [RequireComponent(typeof(Canvas))]
    public sealed class CrosshairUI : MonoBehaviour
    {
        [Header("Crosshair")]
        [SerializeField] private Canvas canvas;
        [SerializeField] private RectTransform crosshairRoot;
        [SerializeField] private Image[] lines;

        private void Awake()
        {
            if (canvas == null)
                canvas = GetComponent<Canvas>();

            if (canvas != null)
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            ApplySettings();
        }

        private void OnEnable()
        {
            ApplySettings();
        }

        public void ApplySettings()
        {
            if (crosshairRoot == null || lines == null || lines.Length < 4)
                return;

            crosshairRoot.gameObject.SetActive(CrosshairSettings.Visible);

            if (!CrosshairSettings.Visible)
                return;

            float gap = CrosshairSettings.Gap;
            float thickness = CrosshairSettings.Thickness;
            float length = CrosshairSettings.Length;
            float size = CrosshairSettings.Size;

            Color color = CrosshairSettings.CrosshairColor;
            color.a = CrosshairSettings.Opacity;

            SetLine(lines[0], new Vector2(0f, gap + length / 2f),
                new Vector2(thickness, length), color);

            SetLine(lines[1], new Vector2(0f, -gap - length / 2f),
                new Vector2(thickness, length), color);

            SetLine(lines[2], new Vector2(-gap - length / 2f, 0f),
                new Vector2(length, thickness), color);

            SetLine(lines[3], new Vector2(gap + length / 2f, 0f),
                new Vector2(length, thickness), color);

            crosshairRoot.localScale = Vector3.one * size;
        }

        private void SetLine(
            Image image,
            Vector2 position,
            Vector2 dimensions,
            Color color)
        {
            if (image == null)
                return;

            RectTransform rect = image.rectTransform;
            rect.anchoredPosition = position;
            rect.sizeDelta = dimensions;
            image.color = color;
        }

        public void Refresh()
        {
            ApplySettings();
        }
    }
}
