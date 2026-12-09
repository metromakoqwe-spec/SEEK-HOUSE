
using UnityEngine;
using UnityEngine.UI;

namespace SeekHouse.UI
{
    public class MatchHUD : MonoBehaviour
    {
        [Header("Match settings")]
        [SerializeField] private float matchDuration = 210f;

        private Text timerText;
        private Text healthText;
        private Image healthBar;
        private float timeRemaining;
        private bool timerRunning;

        private void Start()
        {
            CreateHUD();
            timeRemaining = matchDuration;
            UpdateTimerDisplay();
            SetHealth(100, 100);
        }

        private void Update()
        {
            if (!timerRunning)
                return;

            timeRemaining = Mathf.Max(
                0f,
                timeRemaining - Time.deltaTime
            );

            UpdateTimerDisplay();

            if (timeRemaining <= 0f)
                timerRunning = false;
        }

        private void CreateHUD()
        {
            Canvas canvas = GetComponentInParent<Canvas>();

            if (canvas == null)
            {
                GameObject canvasObject =
                    new GameObject("MatchHUDCanvas");

                canvas = canvasObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObject.AddComponent<CanvasScaler>();
                canvasObject.AddComponent<GraphicRaycaster>();
            }

            timerText = CreateText(
                canvas.transform,
                "MatchTimer",
                new Vector2(0.5f, 0.94f),
                new Vector2(0f, 0f),
                new Vector2(180f, 55f),
                32,
                TextAnchor.MiddleCenter
            );

            healthText = CreateText(
                canvas.transform,
                "HealthText",
                new Vector2(0.08f, 0.07f),
                Vector2.zero,
                new Vector2(100f, 45f),
                27,
                TextAnchor.MiddleLeft
            );

            GameObject barObject = new GameObject("HealthBar");
            barObject.transform.SetParent(
                canvas.transform,
                false
            );

            healthBar = barObject.AddComponent<Image>();
            healthBar.color = Color.white;

            RectTransform barRect =
                barObject.GetComponent<RectTransform>();

            barRect.anchorMin = new Vector2(0.08f, 0.035f);
            barRect.anchorMax = new Vector2(0.08f, 0.035f);
            barRect.pivot = new Vector2(0f, 0.5f);
            barRect.anchoredPosition = Vector2.zero;
            barRect.sizeDelta = new Vector2(150f, 5f);

            timerText.color = Color.white;
            healthText.color = Color.white;
        }

        private Text CreateText(
            Transform parent,
            string objectName,
            Vector2 anchor,
            Vector2 position,
            Vector2 size,
            int fontSize,
            TextAnchor alignment)
        {
            GameObject obj = new GameObject(objectName);
            obj.transform.SetParent(parent, false);

            Text text = obj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>(
                "Arial.ttf"
            );
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;

            RectTransform rect =
                obj.GetComponent<RectTransform>();

            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            return text;
        }

        public void StartTimer()
        {
            timerRunning = true;
        }

        public void StopTimer()
        {
            timerRunning = false;
        }

        public void SetTimeRemaining(float seconds)
        {
            timeRemaining = Mathf.Max(0f, seconds);
            UpdateTimerDisplay();
        }

        public void SetHealth(int current, int maximum)
        {
            if (healthText == null || healthBar == null)
                return;

            current = Mathf.Max(0, current);
            maximum = Mathf.Max(1, maximum);

            healthText.text = current.ToString();

            healthBar.fillAmount =
                Mathf.Clamp01((float)current / maximum);
        }

        private void UpdateTimerDisplay()
        {
            if (timerText == null)
                return;

            int seconds = Mathf.CeilToInt(timeRemaining);
            int minutes = seconds / 60;
            int remainder = seconds % 60;

            timerText.text =
                minutes.ToString("00") + ":" +
                remainder.ToString("00");
        }
    }
}
