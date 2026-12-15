using System;
using Sokoban.Gameplay;
using TMPro;
using UnityEngine;

namespace Sokoban.UI
{
    /// <summary>Shows the level-complete overlay after the final move animation finishes.</summary>
    public sealed class LevelCompleteView : MonoBehaviour
    {
        [SerializeField] private GameController _gameController;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _messageText;

        private void Awake()
        {
            if (_gameController == null || _panel == null || _titleText == null || _messageText == null)
                throw new InvalidOperationException("Assign the GameController, panel, title, and message references to LevelCompleteView.");

            _panel.SetActive(false);
        }

        private void OnEnable()
        {
            if (_gameController != null)
                _gameController.LevelCompleted += Show;
        }

        private void OnDisable()
        {
            if (_gameController != null)
                _gameController.LevelCompleted -= Show;
        }

        private void Show(int levelNumber, int moveCount)
        {
            _titleText.text = "LEVEL COMPLETE";
            _messageText.text = $"Level {levelNumber} solved in {moveCount} moves.";
            _panel.SetActive(true);
        }
    }
}
