using System;
using Sokoban.Levels;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace Sokoban.UI
{
    /// <summary>Builds the responsive main menu and level selection flow.</summary>
    public sealed class LevelSelectView : MonoBehaviour
    {
        [SerializeField] private LevelCatalog _catalog;
        [SerializeField] private string _gameScene = "Game";

        private GameObject _menuPage;
        private GameObject _levelPage;
        private Transform _pageContainer;

        private void Awake()
        {
            if (_catalog == null)
                _catalog = Resources.Load<LevelCatalog>("LevelCatalog");
            if (_catalog == null)
                throw new InvalidOperationException("LevelSelectView could not load Resources/LevelCatalog.");

            int unlocked = Mathf.Min(SaveManager.Instance != null ? SaveManager.Instance.FurthestUnlockedLevel : 1, _catalog.Levels.Count);
            var canvasObject = new GameObject("MainMenuCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            var backgroundObject = new GameObject("Background", typeof(RectTransform), typeof(Image));
            backgroundObject.transform.SetParent(canvasObject.transform, false);
            Stretch(backgroundObject.GetComponent<RectTransform>());
            Image background = backgroundObject.GetComponent<Image>();
            background.color = new Color(0.08f, 0.11f, 0.13f, 1f);
            background.raycastTarget = false;

            var pageContainer = new GameObject("SafeArea", typeof(RectTransform));
            pageContainer.transform.SetParent(canvasObject.transform, false);
            _pageContainer = pageContainer.transform;
            ApplySafeArea(pageContainer.GetComponent<RectTransform>());
            if (EventSystem.current == null)
            {
                var eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                eventSystemObject.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }

            _menuPage = new GameObject("MainMenuPage", typeof(RectTransform));
            _menuPage.transform.SetParent(_pageContainer, false);
            Stretch(_menuPage.GetComponent<RectTransform>());
            CreateText("Title", _menuPage.transform, "SOKOBAN", 64, TextAlignmentOptions.Center, 0.2f, 0.69f, 0.8f, 0.82f);
            CreateButton("PlayButton", _menuPage.transform, $"PLAY  ·  LEVEL {unlocked:000}", 34, 0.25f, 0.55f, 0.75f, 0.64f).onClick.AddListener(() => StartLevel(unlocked));
            CreateButton("LevelSelectButton", _menuPage.transform, "LEVEL SELECT", 30, 0.25f, 0.43f, 0.75f, 0.52f).onClick.AddListener(ShowLevelSelect);
            CreateButton("SettingsButton", _menuPage.transform, "SETTINGS", 26, 0.25f, 0.32f, 0.75f, 0.41f).onClick.AddListener(ShowSettings);
            CreateButton("CreditsButton", _menuPage.transform, "CREDITS", 26, 0.25f, 0.21f, 0.75f, 0.30f).onClick.AddListener(() => ShowInfo("CREDITS", "Credits and asset attributions."));
            CreateButton("QuitButton", _menuPage.transform, "QUIT", 24, 0.25f, 0.10f, 0.75f, 0.19f).onClick.AddListener(Quit);

            _levelPage = new GameObject("LevelSelectPage", typeof(RectTransform));
            _levelPage.transform.SetParent(_pageContainer, false);
            Stretch(_levelPage.GetComponent<RectTransform>());
            CreateText("Heading", _levelPage.transform, "SELECT LEVEL", 48, TextAlignmentOptions.Center, 0.1f, 0.86f, 0.9f, 0.96f);
            CreateButton("ContinueButton", _levelPage.transform, $"CONTINUE  ·  LEVEL {unlocked:000}", 26, 0.2f, 0.77f, 0.8f, 0.85f).onClick.AddListener(() => StartLevel(unlocked));
            CreateButton("BackButton", _levelPage.transform, "BACK", 24, 0.35f, 0.035f, 0.65f, 0.10f).onClick.AddListener(ShowMainMenu);
            BuildLevelGrid(_levelPage.transform, unlocked, _catalog.Levels.Count);
            ShowPage(_menuPage);
        }

        private void BuildLevelGrid(Transform parent, int unlocked, int count)
        {
            var scrollObject = new GameObject("LevelScroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image), typeof(Mask));
            scrollObject.transform.SetParent(parent, false);
            SetRect(scrollObject.GetComponent<RectTransform>(), new Vector2(0.08f, 0.13f), new Vector2(0.92f, 0.74f));
            scrollObject.GetComponent<Image>().color = new Color(0.08f, 0.1f, 0.13f, 0.92f);
            scrollObject.GetComponent<Mask>().showMaskGraphic = true;

            var contentObject = new GameObject("LevelGrid", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            contentObject.transform.SetParent(scrollObject.transform, false);
            RectTransform contentRect = contentObject.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = Vector2.zero;
            GridLayoutGroup grid = contentObject.GetComponent<GridLayoutGroup>();
            grid.padding = new RectOffset(24, 24, 24, 24);
            grid.spacing = new Vector2(18, 18);
            int columns = Screen.safeArea.width < 700 ? 3 : 5;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = columns;
            float cellWidth = Mathf.Clamp((Screen.safeArea.width / columns) - 48f, 96f, 150f);
            grid.cellSize = new Vector2(cellWidth, 96f);
            ContentSizeFitter fitter = contentObject.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            ScrollRect scroll = scrollObject.GetComponent<ScrollRect>();
            scroll.viewport = scrollObject.GetComponent<RectTransform>();
            scroll.content = contentRect;
            scroll.horizontal = false;
            scroll.vertical = true;
            for (int level = 1; level <= count; level++)
            {
                int selectedLevel = level;
                bool isUnlocked = level <= unlocked;
                Button button = CreateButton($"Level{level:000}", contentObject.transform, isUnlocked ? level.ToString("000") : "LOCK", 22);
                button.interactable = isUnlocked;
                button.onClick.AddListener(() => StartLevel(selectedLevel));
            }
        }

        private void ShowInfo(string heading, string message)
        {
            var infoPage = new GameObject(heading + "Page", typeof(RectTransform));
            infoPage.transform.SetParent(_pageContainer, false);
            Stretch(infoPage.GetComponent<RectTransform>());
            CreateText("Heading", infoPage.transform, heading, 48, TextAlignmentOptions.Center, 0.1f, 0.62f, 0.9f, 0.78f);
            CreateText("Message", infoPage.transform, message, 26, TextAlignmentOptions.Center, 0.1f, 0.40f, 0.9f, 0.60f);
            CreateButton("BackButton", infoPage.transform, "BACK", 24, 0.3f, 0.18f, 0.7f, 0.28f).onClick.AddListener(() => { Destroy(infoPage); ShowMainMenu(); });
            ShowPage(infoPage);
        }

        private void ShowSettings()
        {
            var settingsPage = new GameObject("SettingsPage", typeof(RectTransform));
            settingsPage.transform.SetParent(_pageContainer, false);
            Stretch(settingsPage.GetComponent<RectTransform>());
            CreateText("Heading", settingsPage.transform, "SETTINGS", 48, TextAlignmentOptions.Center, 0.1f, 0.75f, 0.9f, 0.87f);
            CreateText("MusicLabel", settingsPage.transform, "MUSIC", 26, TextAlignmentOptions.Left, 0.15f, 0.61f, 0.85f, 0.68f);
            CreateText("MusicValue", settingsPage.transform, string.Empty, 22, TextAlignmentOptions.Right, 0.15f, 0.61f, 0.85f, 0.68f);
            CreateText("SfxLabel", settingsPage.transform, "SOUND EFFECTS", 26, TextAlignmentOptions.Left, 0.15f, 0.43f, 0.85f, 0.50f);
            CreateText("SfxValue", settingsPage.transform, string.Empty, 22, TextAlignmentOptions.Right, 0.15f, 0.43f, 0.85f, 0.50f);

            TMP_Text musicValue = settingsPage.transform.Find("MusicValue").GetComponent<TMP_Text>();
            TMP_Text sfxValue = settingsPage.transform.Find("SfxValue").GetComponent<TMP_Text>();
            Slider musicSlider = CreateVolumeSlider("MusicSlider", settingsPage.transform, 0.54f);
            Slider sfxSlider = CreateVolumeSlider("SfxSlider", settingsPage.transform, 0.36f);
            float musicVolume = SaveManager.Instance != null ? SaveManager.Instance.MusicVolume : 1f;
            float sfxVolume = SaveManager.Instance != null ? SaveManager.Instance.SfxVolume : 1f;
            musicSlider.SetValueWithoutNotify(musicVolume);
            sfxSlider.SetValueWithoutNotify(sfxVolume);
            musicValue.text = ToPercent(musicVolume);
            sfxValue.text = ToPercent(sfxVolume);
            musicSlider.onValueChanged.AddListener(value =>
            {
                musicValue.text = ToPercent(value);
                if (SaveManager.Instance != null) SaveManager.Instance.SetMusicVolume(value);
            });
            sfxSlider.onValueChanged.AddListener(value =>
            {
                sfxValue.text = ToPercent(value);
                if (SaveManager.Instance != null) SaveManager.Instance.SetSfxVolume(value);
            });
            CreateButton("BackButton", settingsPage.transform, "BACK", 24, 0.3f, 0.18f, 0.7f, 0.28f).onClick.AddListener(() => { Destroy(settingsPage); ShowMainMenu(); });
            ShowPage(settingsPage);
        }

        private static Slider CreateVolumeSlider(string name, Transform parent, float y)
        {
            var sliderObject = new GameObject(name, typeof(RectTransform), typeof(Slider));
            sliderObject.transform.SetParent(parent, false);
            SetRect(sliderObject.GetComponent<RectTransform>(), new Vector2(0.15f, y), new Vector2(0.85f, y + 0.06f));

            var trackObject = new GameObject("Track", typeof(RectTransform), typeof(Image));
            trackObject.transform.SetParent(sliderObject.transform, false);
            Stretch(trackObject.GetComponent<RectTransform>());
            trackObject.GetComponent<Image>().color = new Color(0.28f, 0.34f, 0.35f, 1f);

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(sliderObject.transform, false);
            RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = new Vector2(0, 0.35f);
            fillAreaRect.anchorMax = new Vector2(1, 0.65f);
            fillAreaRect.offsetMin = new Vector2(8, 0);
            fillAreaRect.offsetMax = new Vector2(-8, 0);
            var fillObject = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillObject.transform.SetParent(fillArea.transform, false);
            fillObject.GetComponent<Image>().color = new Color(0.45f, 0.68f, 0.56f, 1f);
            Stretch(fillObject.GetComponent<RectTransform>());

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(sliderObject.transform, false);
            RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
            Stretch(handleAreaRect);
            handleAreaRect.offsetMin = new Vector2(8, 0);
            handleAreaRect.offsetMax = new Vector2(-8, 0);
            var handleObject = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handleObject.transform.SetParent(handleArea.transform, false);
            handleObject.GetComponent<Image>().color = new Color(0.9f, 0.93f, 0.88f, 1f);
            RectTransform handleRect = handleObject.GetComponent<RectTransform>();
            handleRect.sizeDelta = new Vector2(28, 0);
            handleRect.anchorMin = new Vector2(0, 0.5f);
            handleRect.anchorMax = new Vector2(0, 0.5f);

            Slider slider = sliderObject.GetComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
            slider.direction = Slider.Direction.LeftToRight;
            slider.fillRect = fillObject.GetComponent<RectTransform>();
            slider.handleRect = handleRect;
            slider.targetGraphic = handleObject.GetComponent<Image>();
            return slider;
        }

        private static string ToPercent(float value) => $"{Mathf.RoundToInt(value * 100f)}%";

        private void ShowLevelSelect()
        {
            _menuPage.SetActive(false);
            _levelPage.SetActive(true);
            _levelPage.transform.SetAsLastSibling();
        }

        private void ShowMainMenu()
        {
            _levelPage.SetActive(false);
            _menuPage.SetActive(true);
            _menuPage.transform.SetAsLastSibling();
        }

        private void StartLevel(int levelNumber)
        {
            if (SaveManager.Instance != null)
            {
                if (levelNumber > SaveManager.Instance.FurthestUnlockedLevel)
                    return;
                SaveManager.Instance.Save();
            }
            LevelNavigation.RequestLevel(levelNumber);
            SceneManager.LoadScene(_gameScene, LoadSceneMode.Single);
        }

        private static void ShowPage(GameObject page)
        {
            page.transform.SetAsLastSibling();
            foreach (Transform child in page.transform.parent)
                child.gameObject.SetActive(child.gameObject == page);
        }

        private static void Quit()
        {
            if (SaveManager.Instance != null) SaveManager.Instance.Save();
            Application.Quit();
        }

        private static Button CreateButton(string name, Transform parent, string label, int fontSize, float xMin, float yMin, float xMax, float yMax)
        {
            Button button = CreateButton(name, parent, label, fontSize);
            SetRect(button.GetComponent<RectTransform>(), new Vector2(xMin, yMin), new Vector2(xMax, yMax));
            return button;
        }

        private static Button CreateButton(string name, Transform parent, string label, int fontSize)
        {
            var buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            buttonObject.GetComponent<Image>().color = new Color(0.2f, 0.48f, 0.42f, 1f);
            Button button = buttonObject.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.disabledColor = new Color(0.25f, 0.27f, 0.3f, 0.7f);
            button.colors = colors;
            var textObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(buttonObject.transform, false);
            TMP_Text text = textObject.GetComponent<TMP_Text>();
            text.text = label;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            Stretch(text.rectTransform);
            return button;
        }

        private static TMP_Text CreateText(string name, Transform parent, string value, int fontSize, TextAlignmentOptions alignment, float xMin, float yMin, float xMax, float yMax)
        {
            var textObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);
            TMP_Text text = textObject.GetComponent<TMP_Text>();
            text.text = value;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            SetRect(text.rectTransform, new Vector2(xMin, yMin), new Vector2(xMax, yMax));
            return text;
        }

        private static void ApplySafeArea(RectTransform rect)
        {
            Rect safe = Screen.safeArea;
            rect.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            rect.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
