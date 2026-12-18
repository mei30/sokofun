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
    /// <summary>Builds the level selection screen and exposes only sequentially unlocked levels.</summary>
    public sealed class LevelSelectView : MonoBehaviour
    {
        [SerializeField] private LevelCatalog _catalog;
        [SerializeField] private string _gameScene = "Game";

        private void Awake()
        {
            if (_catalog == null)
                _catalog = Resources.Load<LevelCatalog>("LevelCatalog");
            if (_catalog == null)
                throw new InvalidOperationException("LevelSelectView could not load Resources/LevelCatalog.");

            int unlocked = SaveManager.Instance != null ? SaveManager.Instance.FurthestUnlockedLevel : 1;
            int count = _catalog.Levels.Count;
            CreateScreen(Mathf.Min(unlocked, count), count);
        }

        private void CreateScreen(int unlocked, int count)
        {
            var canvasObject = new GameObject("LevelSelectCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            if (EventSystem.current == null)
            {
                var eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                eventSystemObject.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }

            TMP_Text heading = CreateText("Heading", canvasObject.transform, "SELECT LEVEL", 54, TextAlignmentOptions.Center);
            SetRect(heading.rectTransform, new Vector2(0.1f, 0.82f), new Vector2(0.9f, 0.94f));

            Button playButton = CreateButton("ContinueButton", canvasObject.transform, $"CONTINUE  ·  LEVEL {unlocked}", 32);
            SetRect(playButton.GetComponent<RectTransform>(), new Vector2(0.2f, 0.72f), new Vector2(0.8f, 0.81f));
            playButton.onClick.AddListener(() => StartLevel(unlocked));

            var scrollObject = new GameObject("LevelScroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image), typeof(Mask));
            scrollObject.transform.SetParent(canvasObject.transform, false);
            SetRect(scrollObject.GetComponent<RectTransform>(), new Vector2(0.08f, 0.12f), new Vector2(0.92f, 0.68f));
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
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            grid.cellSize = new Vector2(150, 112);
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
                Button button = CreateButton($"Level{level:000}", contentObject.transform,
                    isUnlocked ? level.ToString("000") : "LOCK", 22);
                button.interactable = isUnlocked;
                button.onClick.AddListener(() => StartLevel(selectedLevel));
            }
        }

        private void StartLevel(int levelNumber)
        {
            if (SaveManager.Instance != null && levelNumber > SaveManager.Instance.FurthestUnlockedLevel)
                return;
            LevelNavigation.RequestLevel(levelNumber);
            SceneManager.LoadScene(_gameScene, LoadSceneMode.Single);
        }

        private static Button CreateButton(string name, Transform parent, string label, int fontSize)
        {
            var buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.2f, 0.48f, 0.62f, 1f);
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
            SetRect(text.rectTransform, Vector2.zero, Vector2.one);
            return button;
        }

        private static TMP_Text CreateText(string name, Transform parent, string value, int fontSize, TextAlignmentOptions alignment)
        {
            var textObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);
            TMP_Text text = textObject.GetComponent<TMP_Text>();
            text.text = value;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            return text;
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
