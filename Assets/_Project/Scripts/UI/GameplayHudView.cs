using System;
using Sokoban.Core;
using Sokoban.Gameplay;
using TMPro;
using UnityEngine;

namespace Sokoban.UI
{
    /// <summary>Displays the active level and authoritative move and push counters.</summary>
    public sealed class GameplayHudView : MonoBehaviour
    {
        [SerializeField] private GameController _gameController;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private TMP_Text _moveCountText;
        [SerializeField] private TMP_Text _pushCountText;

        private void Awake()
        {
            if (_gameController == null || _levelText == null || _moveCountText == null || _pushCountText == null)
                throw new InvalidOperationException("Assign the GameController and all counter labels to GameplayHudView.");
        }

        private void OnEnable()
        {
            if (_gameController == null)
                return;

            _gameController.StateChanged += Refresh;
            Refresh(_gameController.CurrentState);
        }

        private void OnDisable()
        {
            if (_gameController != null)
                _gameController.StateChanged -= Refresh;
        }

        private void Refresh(GridState state)
        {
            if (state == null)
                return;

            _levelText.text = $"LEVEL {_gameController.LevelNumber}";
            _moveCountText.text = $"MOVES  {state.MoveCount}";
            _pushCountText.text = $"PUSHES  {state.PushCount}";
        }
    }
}
