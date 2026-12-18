using System;
using Sokoban.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Sokoban.UI
{
    /// <summary>Shows the level-complete overlay after the final move animation finishes.</summary>
    public sealed class LevelCompleteView : MonoBehaviour
    {
        [SerializeField] private GameController _gameController;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _messageText;
        [SerializeField] private Button _replayButton;
        private Button _nextButton;
        private Button _menuButton;
        private int _completedLevelNumber;

        private void Awake()
        {
            if (_gameController == null || _panel == null || _titleText == null || _messageText == null || _replayButton == null)
                throw new InvalidOperationException("Assign the GameController, panel, title, message, and replay button references to LevelCompleteView.");

            _panel.SetActive(false);
        }

        private void OnEnable()
        {
            if (_gameController != null)
                _gameController.LevelCompleted += Show;
            if (_replayButton != null)
                _replayButton.onClick.AddListener(ReplayLevel);
            if (_nextButton != null)
                _nextButton.onClick.AddListener(NextLevel);
            if (_menuButton != null)
                _menuButton.onClick.AddListener(ReturnToMenu);
        }

        private void OnDisable()
        {
            if (_gameController != null)
                _gameController.LevelCompleted -= Show;
            if (_replayButton != null)
                _replayButton.onClick.RemoveListener(ReplayLevel);
            if (_nextButton != null)
                _nextButton.onClick.RemoveListener(NextLevel);
            if (_menuButton != null)
                _menuButton.onClick.RemoveListener(ReturnToMenu);
        }

        private void Show(int levelNumber, int moveCount)
        {
            _completedLevelNumber = levelNumber;
            bool isFinalLevel = SaveManager.Instance != null && levelNumber >= SaveManager.Instance.LevelCount;
            _titleText.text = isFinalLevel ? "CONGRATULATIONS!" : "LEVEL COMPLETE";
            int pushCount = _gameController.CurrentState != null ? _gameController.CurrentState.PushCount : 0;
            int bestMoves = SaveManager.Instance != null ? SaveManager.Instance.GetBestMoves(levelNumber) : moveCount;
            int totalLevels = SaveManager.Instance != null ? SaveManager.Instance.LevelCount : 150;
            _messageText.text = isFinalLevel
                ? $"You completed all {totalLevels} levels!\nFinal level: {moveCount} moves and {pushCount} pushes.\nBest: {bestMoves} moves."
                : $"Level {levelNumber} solved in {moveCount} moves and {pushCount} pushes.\nBest: {bestMoves} moves.";
            _panel.SetActive(true);
            ConfigureActionButtons(levelNumber, isFinalLevel);
        }

        private void ReplayLevel()
        {
            _panel.SetActive(false);
            _gameController.Restart();
        }

        private void ConfigureActionButtons(int levelNumber, bool isFinalLevel)
        {
            if (_nextButton == null)
            {
                _nextButton = CreateActionButton("Next Level", new Vector2(0f, -86f));
                _nextButton.onClick.AddListener(NextLevel);
            }
            if (_menuButton == null)
            {
                _menuButton = CreateActionButton(isFinalLevel ? "Main Menu" : "Levels", new Vector2(0f, -142f));
                _menuButton.onClick.AddListener(ReturnToMenu);
            }

            if (isFinalLevel)
            {
                _replayButton.gameObject.SetActive(false);
                _nextButton.gameObject.SetActive(false);
                _menuButton.gameObject.SetActive(true);
                SetButtonLabel(_menuButton, "Main Menu");
                return;
            }

            _replayButton.gameObject.SetActive(true);
            _nextButton.gameObject.SetActive(true);
            _menuButton.gameObject.SetActive(true);
            SetButtonLabel(_nextButton, "Next Level");
            SetButtonLabel(_menuButton, "Levels");
        }

        private void NextLevel()
        {
            LevelNavigation.RequestLevel(_completedLevelNumber + 1);
            SceneManager.LoadScene("Game", LoadSceneMode.Single);
        }

        private static void ReturnToMenu()
        {
            if (SaveManager.Instance != null)
                SaveManager.Instance.Save();
            SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
        }

        private Button CreateActionButton(string label, Vector2 anchoredPosition)
        {
            Button button = Instantiate(_replayButton, _replayButton.transform.parent);
            button.onClick.RemoveAllListeners();
            button.name = label.Replace(" ", string.Empty) + "Button";
            button.transform.SetAsLastSibling();
            RectTransform rect = button.GetComponent<RectTransform>();
            rect.anchoredPosition = anchoredPosition;
            SetButtonLabel(button, label);
            return button;
        }

        private static void SetButtonLabel(Button button, string label)
        {
            TMP_Text text = button.GetComponentInChildren<TMP_Text>();
            if (text != null)
                text.text = label;
        }
    }
}
