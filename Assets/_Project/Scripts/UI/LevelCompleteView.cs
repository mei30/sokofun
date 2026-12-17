using System;
using Sokoban.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
        }

        private void OnDisable()
        {
            if (_gameController != null)
                _gameController.LevelCompleted -= Show;
            if (_replayButton != null)
                _replayButton.onClick.RemoveListener(ReplayLevel);
        }

        private void Show(int levelNumber, int moveCount)
        {
            _titleText.text = "LEVEL COMPLETE";
            int pushCount = _gameController.CurrentState != null ? _gameController.CurrentState.PushCount : 0;
            _messageText.text = $"Level {levelNumber} solved in {moveCount} moves and {pushCount} pushes.";
            _panel.SetActive(true);
        }

        private void ReplayLevel()
        {
            _panel.SetActive(false);
            _gameController.Restart();
        }
    }
}
