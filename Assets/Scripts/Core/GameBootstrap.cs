
using System;
using UnityEngine;
using UnityEngine.UI;

namespace SeekHouse.UI
{
    public sealed class MainMenuUI : MonoBehaviour
    {
        private const float ReferenceWidth = 1920f;
        private const float ReferenceHeight = 1080f;

        private Canvas canvas;
        private Font font;

        private GameObject homeScreen;
        private GameObject sectionScreen;

        private Text statusText;
        private Text sectionTitle;
        private Text sectionDescription;

        private InputField roomCodeInput;
        private Slider soundSlider;
        private Slider graphicsSlider;

        private Color background = new Color(0.025f, 0.045f, 0.085f);
        private Color panelColor = new Color(0.055f, 0.09f, 0.15f);
        private Color panelLight = new Color(0.075f, 0.13f, 0.21f);
        private Color blue = new Color(0.12f, 0.52f, 0.95f);
        private Color lightBlue = new Color(0.35f, 0.72f, 1f);
        private Color white = new Color(0.92f, 0.96f, 1f);
        private Color muted = new Color(0.55f, 0.66f, 0.78f);

        private void Awake()
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            CreateCanvas();
            CreateHomeScreen();
            CreateSectionScreen();
            ShowHome();
        }

        // ==========================================
        // CANVAS
        // ==========================================

        private void CreateCanvas()
        {
            GameObject canvasObject = new GameObject("SEEK HOUSE Canvas");

            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(
                ReferenceWidth, ReferenceHeight
            );
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();

            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject eventObject = new GameObject("EventSystem");
                eventObject.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventObject.AddComponent<
                    UnityEngine.EventSystems.StandaloneInputModule
                >();
            }

            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        // ==========================================
        // HOME SCREEN
        // ==========================================

        private void CreateHomeScreen()
        {
            homeScreen = CreatePanel(
                "Home Screen", canvas.transform,
                new Vector2(0, 0), new Vector2(1, 1),
                Vector2.zero, Vector2.zero, background
            );

            CreateHeader();
            CreateNewsPanel();
            CreateCharacterArea();
            CreateFriendsPanel();
            CreateBottomControls();
        }

        private void CreateHeader()
        {
            CreatePanel(
                "Header", homeScreen.transform,
                new Vector2(0, 0.86f), new Vector2(1, 1),
                Vector2.zero, Vector2.zero, panelColor
            );

            CreateText(
                "SEEK HOUSE",
                homeScreen.transform,
                new Vector2(0.025f, 0.89f),
                new Vector2(0.19f, 0.98f),
                42, lightBlue, TextAnchor.MiddleLeft
            );

            CreateText(
                "ONLINE SURVIVAL",
                homeScreen.transform,
                new Vector2(0.03f, 0.86f),
                new Vector2(0.19f, 0.91f),
                14, muted, TextAnchor.MiddleLeft
            );

            string[] tabs =
            {
                "ИГРАТЬ",
                "ИНВЕНТАРЬ",
                "МАГАЗИН",
                "ПРОФИЛЬ",
                "НАСТРОЙКИ"
            };

            string[] sections =
            {
                "ИГРАТЬ",
                "ИНВЕНТАРЬ",
                "МАГАЗИН",
                "ПРОФИЛЬ",
                "НАСТРОЙКИ"
            };

            float start = 0.24f;
            float width = 0.115f;

            for (int i = 0; i < tabs.Length; i++)
            {
                string section = sections[i];

                CreateButton(
                    tabs[i],
                    homeScreen.transform,
                    new Vector2(start + i * width, 0.89f),
                    new Vector2(start + i * width + 0.105f, 0.97f),
                    panelLight,
                    white,
                    17,
                    () => ShowSection(section)
                );
            }

            CreateText(
                "SEASON 01",
                homeScreen.transform,
                new Vector2(0.82f, 0.91f),
                new Vector2(0.97f, 0.97f),
                18, lightBlue, TextAnchor.MiddleRight
            );
        }

        // ==========================================
        // NEWS
        // ==========================================

        private void CreateNewsPanel()
        {
            CreatePanel(
                "News Panel", homeScreen.transform,
                new Vector2(0.025f, 0.34f),
                new Vector2(0.22f, 0.83f),
                Vector2.zero, Vector2.zero, panelColor
            );

            CreateText(
                "НОВОСТИ",
                homeScreen.transform,
                new Vector2(0.04f, 0.76f),
                new Vector2(0.20f, 0.82f),
                25, lightBlue, TextAnchor.MiddleLeft
            );

            CreateNewsCard(
                "ОБНОВЛЕНИЕ",
                "Новые тайные комнаты уже скоро.",
                0.65f
            );

            CreateNewsCard(
                "СОБЫТИЕ",
                "Исследуй дом и находи секреты.",
                0.51f
            );

            CreateNewsCard(
                "SEEK HOUSE",
                "Охотник уже рядом. Не шуми!",
                0.37f
            );
        }

        private void CreateNewsCard(
            string title, string description, float y)
        {
            CreatePanel(
                title, homeScreen.transform,
                new Vector2(0.035f, y - 0.105f),
                new Vector2(0.21f, y + 0.005f),
                Vector2.zero, Vector2.zero, panelLight
            );

            CreateText(
                title,
                homeScreen.transform,
                new Vector2(0.045f, y - 0.015f),
                new Vector2(0.20f, y + 0.025f),
                16, lightBlue, TextAnchor.MiddleLeft
            );

            CreateText(
                description,
                homeScreen.transform,
                new Vector2(0.045f, y - 0.09f),
                new Vector2(0.20f, y - 0.025f),
                13, white, TextAnchor.MiddleLeft
            );
        }

        // ==========================================
        // CHARACTER AREA
        // ==========================================

        private void CreateCharacterArea()
        {
            CreatePanel(
                "Character Background", homeScreen.transform,
                new Vector2(0.24f, 0.25f),
                new Vector2(0.78f, 0.84f),
                Vector2.zero, Vector2.zero,
                new Color(0.035f, 0.065f, 0.11f)
            );

            CreateText(
                "SEEK HOUSE",
                homeScreen.transform,
                new Vector2(0.34f, 0.68f),
                new Vector2(0.69f, 0.79f),
                48, white, TextAnchor.MiddleCenter
            );

            CreateText(
                "НЕ ДАЙ СЕБЕ НАЙТИ",
                homeScreen.transform,
                new Vector2(0.34f, 0.62f),
                new Vector2(0.69f, 0.69f),
                20, lightBlue, TextAnchor.MiddleCenter
            );

            CreateText(
                "ПЕРСОНАЖ",
                homeScreen.transform,
                new Vector2(0.40f, 0.38f),
                new Vector2(0.63f, 0.52f),
                26, muted, TextAnchor.MiddleCenter
            );

            CreateText(
                "Здесь будет 3D-модель персонажа.\n" +
                "Её можно будет вращать и осматривать.",
                homeScreen.transform,
                new Vector2(0.32f, 0.29f),
                new Vector2(0.72f, 0.39f),
                17, muted, TextAnchor.MiddleCenter
            );
        }

        // ==========================================
        // FRIENDS
        // ==========================================

        private void CreateFriendsPanel()
        {
            CreatePanel(
                "Friends Panel", homeScreen.transform,
                new Vector2(0.80f, 0.34f),
                new Vector2(0.975f, 0.83f),
                Vector2.zero, Vector2.zero, panelColor
            );

            CreateText(
                "ДРУЗЬЯ",
                homeScreen.transform,
                new Vector2(0.82f, 0.76f),
                new Vector2(0.96f, 0.82f),
                24, lightBlue, TextAnchor.MiddleLeft
            );

            CreateFriend("Игрок 001", "В сети", 0.66f);
            CreateFriend("Игрок 002", "В матче", 0.55f);
            CreateFriend("Игрок 003", "Не в сети", 0.44f);

            CreateButton(
                "ДОБАВИТЬ ДРУГА",
                homeScreen.transform,
                new Vector2(0.82f, 0.36f),
                new Vector2(0.96f, 0.42f),
                blue, white, 14,
                () => ShowSection("ДРУЗЬЯ")
            );
        }

        private void CreateFriend(string name, string status, float y)
        {
            CreatePanel(
                "Friend " + name,
                homeScreen.transform,
                new Vector2(0.815f, y - 0.04f),
                new Vector2(0.96f, y + 0.045f),
                Vector2.zero, Vector2.zero, panelLight
            );

            CreateText(
                name,
                homeScreen.transform,
                new Vector2(0.825f, y),
                new Vector2(0.95f, y + 0.04f),
                16, white, TextAnchor.MiddleLeft
            );

            CreateText(
                status,
                homeScreen.transform,
                new Vector2(0.825f, y - 0.04f),
                new Vector2(0.95f, y),
                12,
                status == "В сети" ? lightBlue : muted,
                TextAnchor.MiddleLeft
            );
        }

        // ==========================================
        // BOTTOM CONTROLS
        // ==========================================

        private void CreateBottomControls()
        {
            statusText = CreateText(
                "ГОТОВ К ИГРЕ",
                homeScreen.transform,
                new Vector2(0.36f, 0.19f),
                new Vector2(0.68f, 0.25f),
                17, lightBlue, TextAnchor.MiddleCenter
            );

            CreateButton(
                "ИГРАТЬ",
                homeScreen.transform,
                new Vector2(0.36f, 0.08f),
                new Vector2(0.68f, 0.19f),
                blue, white, 30,
                StartMatchmaking
            );

            CreateButton(
                "ПРИВАТНАЯ КОМНАТА",
                homeScreen.transform,
                new Vector2(0.025f, 0.08f),
                new Vector2(0.23f, 0.19f),
                panelLight, white, 17,
                () => ShowSection("ПРИВАТНАЯ КОМНАТА")
            );

            CreateButton(
                "ВЫХОД",
                homeScreen.transform,
                new Vector2(0.82f, 0.08f),
                new Vector2(0.975f, 0.19f),
                panelLight, white, 17,
                ExitGame
            );

            CreateText(
                "SEEK HOUSE  |  PRE-ALPHA",
                homeScreen.transform,
                new Vector2(0.02f, 0.015f),
                new Vector2(0.35f, 0.055f),
                12, muted, TextAnchor.MiddleLeft
            );
        }

        // ==========================================
        // SECTION SCREEN
        // ==========================================

        private void CreateSectionScreen()
        {
            sectionScreen = CreatePanel(
                "Section Screen", canvas.transform,
                new Vector2(0, 0), new Vector2(1, 1),
                Vector2.zero, Vector2.zero, background
            );

            CreateText(
                "SEEK HOUSE",
                sectionScreen.transform,
                new Vector2(0.04f, 0.88f),
                new Vector2(0.45f, 0.97f),
                40, lightBlue, TextAnchor.MiddleLeft
            );

            sectionTitle = CreateText(
                "РАЗДЕЛ",
                sectionScreen.transform,
                new Vector2(0.10f, 0.65f),
                new Vector2(0.90f, 0.78f),
                40, white, TextAnchor.MiddleCenter
            );

            sectionDescription = CreateText(
                "",
                sectionScreen.transform,
                new Vector2(0.15f, 0.35f),
                new Vector2(0.85f, 0.62f),
                22, muted, TextAnchor.MiddleCenter
            );

            CreateButton(
                "НАЗАД",
                sectionScreen.transform,
                new Vector2(0.04f, 0.06f),
                new Vector2(0.22f, 0.15f),
                blue, white, 20,
                ShowHome
            );

            CreateButton(
                "ГЛАВНОЕ МЕНЮ",
                sectionScreen.transform,
                new Vector2(0.78f, 0.06f),
                new Vector2(0.96f, 0.15f),
                panelLight, white, 17,
                ShowHome
            );
        }

        // ==========================================
        // NAVIGATION
        // ==========================================

        private void ShowHome()
        {
            homeScreen.SetActive(true);
            sectionScreen.SetActive(false);
        }

        private void ShowSection(string section)
        {
            homeScreen.SetActive(false);
            sectionScreen.SetActive(true);

            sectionTitle.text = section;
            sectionDescription.text = GetSectionDescription(section);

            if (section == "НАСТРОЙКИ")
                CreateSettingsControls();

            if (section == "ПРИВАТНАЯ КОМНАТА")
                CreatePrivateRoomControls();
        }

        private string GetSectionDescription(string section)
        {
            switch (section)
            {
                case "ИНВЕНТАРЬ":
                    return "Твои предметы, скины, косметика и экипировка.";

                case "МАГАЗИН":
                    return "Магазин с обликами, предметами и украшениями.";

                case "ПРОФИЛЬ":
                    return "Профиль игрока, статистика, достижения и коллекционные имена.";

                case "ДРУЗЬЯ":
                    return "Список друзей, приглашения и совместная игра.";

                case "НАСТРОЙКИ":
                    return "Графика, звук и параметры управления.";

                case "ПРИВАТНАЯ КОМНАТА":
                    return "Создай комнату или введи код приглашения.";

                default:
                    return "Раздел SEEK HOUSE.";
            }
        }

        // ==========================================
        // SETTINGS
        // ==========================================

        private void CreateSettingsControls()
        {
            if (soundSlider != null)
                return;

            soundSlider = CreateSlider(
                "ГРОМКОСТЬ",
                sectionScreen.transform,
                new Vector2(0.30f, 0.50f),
                new Vector2(0.70f, 0.55f),
                0f, 1f, 0.8f
            );

            soundSlider.onValueChanged.AddListener(
                value => AudioListener.volume = value
            );

            graphicsSlider = CreateSlider(
                "КАЧЕСТВО ГРАФИКИ",
                sectionScreen.transform,
                new Vector2(0.30f, 0.38f),
                new Vector2(0.70f, 0.43f),
                0f, 2f, 1f
            );

            graphicsSlider.wholeNumbers = true;

            graphicsSlider.onValueChanged.AddListener(
                value => QualitySettings.SetQualityLevel(
                    Mathf.RoundToInt(value), true
                )
            );
        }

        // ==========================================
        // PRIVATE ROOM
        // ==========================================

        private void CreatePrivateRoomControls()
        {
            if (roomCodeInput != null)
                return;

            roomCodeInput = CreateInputField(
                sectionScreen.transform,
                new Vector2(0.35f, 0.43f),
                new Vector2(0.65f, 0.51f),
                "ВВЕДИ КОД КОМНАТЫ"
            );

            CreateButton(
                "ПОДКЛЮЧИТЬСЯ",
                sectionScreen.transform,
                new Vector2(0.38f, 0.30f),
                new Vector2(0.62f, 0.39f),
                blue, white, 19,
                () => SetStatus(
                    "СЕТЕВОЙ СЕРВИС ЕЩЁ НЕ ПОДКЛЮЧЁН"
                )
            );
        }

        // ==========================================
        // MATCHMAKING
        // ==========================================

        private void StartMatchmaking()
        {
            SetStatus(
                "ПОИСК МАТЧА НЕДОСТУПЕН: ОНЛАЙН ЕЩЁ НЕ ПОДКЛЮЧЁН"
            );
        }

        private void SetStatus(string message)
        {
            if (statusText != null)
                statusText.text = message;
        }

        private void ExitGame()
        {
            Application.Quit();
        }

        // ==========================================
        // UI HELPERS
        // ==========================================

        private GameObject CreatePanel(
            string objectName,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax,
            Color color)
        {
            GameObject obj = new GameObject(
                objectName,
                typeof(RectTransform),
                typeof(Image)
            );

            obj.transform.SetParent(parent, false);

            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;

            Image image = obj.GetComponent<Image>();
            image.color = color;

            return obj;
        }

        private Text CreateText(
            string value,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            int size,
            Color color,
            TextAnchor alignment)
        {
            GameObject obj = new GameObject(
                "Text " + value,
                typeof(RectTransform),
                typeof(Text)
            );

            obj.transform.SetParent(parent, false);

            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Text text = obj.GetComponent<Text>();
            text.font = font;
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 10;
            text.resizeTextMaxSize = size;

            return text;
        }

        private Button CreateButton(
            string caption,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Color buttonColor,
            Color textColor,
            int fontSize,
            Action action)
        {
            GameObject obj = CreatePanel(
                "Button " + caption,
                parent,
                anchorMin,
                anchorMax,
                Vector2.zero,
                Vector2.zero,
                buttonColor
            );

            Button button = obj.AddComponent<Button>();
            button.targetGraphic = obj.GetComponent<Image>();

            ColorBlock colors = button.colors;
            colors.normalColor = buttonColor;
            colors.highlightedColor = lightBlue;
            colors.pressedColor = blue * 0.8f;
            colors.selectedColor = lightBlue;
            button.colors = colors;

            CreateText(
                caption,
                obj.transform,
                Vector2.zero,
                Vector2.one,
                fontSize,
                textColor,
                TextAnchor.MiddleCenter
            );

            button.onClick.AddListener(() => action?.Invoke());

            return button;
        }

        private Slider CreateSlider(
            string label,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            float min,
            float max,
            float initial)
        {
            CreateText(
                label,
                parent,
                new Vector2(anchorMin.x, anchorMin.y + 0.045f),
                new Vector2(anchorMax.x, anchorMax.y + 0.045f),
                16, white, TextAnchor.MiddleCenter
            );

            GameObject obj = new GameObject(
                "Slider " + label,
                typeof(RectTransform),
                typeof(Slider)
            );

            obj.transform.SetParent(parent, false);

            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            GameObject track = CreatePanel(
                "Track",
                obj.transform,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                panelLight
            );

            GameObject fill = CreatePanel(
                "Fill",
                track.transform,
                Vector2.zero,
                new Vector2(initial / Mathf.Max(max, 1f), 1f),
                Vector2.zero,
                Vector2.zero,
                blue
            );

            GameObject handle = CreatePanel(
                "Handle",
                obj.transform,
                new Vector2(0, 0),
                new Vector2(0, 1),
                new Vector2(-10, -5),
                new Vector2(10, 5),
                lightBlue
            );

            Slider slider = obj.GetComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = initial;
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.handleRect = handle.GetComponent<RectTransform>();
            slider.targetGraphic = handle.GetComponent<Image>();

            return slider;
        }

        private InputField CreateInputField(
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            string placeholder)
        {
            GameObject obj = CreatePanel(
                "Room Code Input",
                parent,
                anchorMin,
                anchorMax,
                Vector2.zero,
                Vector2.zero,
                panelLight
            );

            InputField input = obj.AddComponent<InputField>();

            Text valueText = CreateText(
                "",
                obj.transform,
                new Vector2(0.04f, 0.05f),
                new Vector2(0.96f, 0.95f),
                20, white, TextAnchor.MiddleLeft
            );

            Text placeholderText = CreateText(
                placeholder,
                obj.transform,
                new Vector2(0.04f, 0.05f),
                new Vector2(0.96f, 0.95f),
                17, muted, TextAnchor.MiddleLeft
            );

            input.textComponent = valueText;
            input.placeholder = placeholderText;
            input.characterLimit = 12;
            input.contentType = InputField.ContentType.Alphanumeric;
            input.targetGraphic = obj.GetComponent<Image>();

            return input;
        }
    }
}
