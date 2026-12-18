using System;
using System.Collections;
using Sokoban.Core;
using Sokoban.Levels;
using Sokoban.UI;
using UnityEngine;

namespace Sokoban.Gameplay
{
    /// <summary>Coordinates the active Sokoban session with presentation and input-facing actions.</summary>
    [RequireComponent(typeof(BoardRenderer))]
    public sealed class GameController : MonoBehaviour
    {
        [SerializeField] private TextAsset _levelText;
        [SerializeField] private LevelCatalog _levelCatalog;
        [SerializeField, Min(1)] private int _levelNumber = 1;
        [SerializeField, Min(0.01f)] private float _moveDuration = 0.15f;
        [SerializeField, Min(0.01f)] private float _invalidShakeDuration = 0.1f;
        [SerializeField, Min(0f)] private float _invalidShakeDistance = 0.075f;

        private BoardRenderer _boardRenderer;
        private GameSession _session;
        private Coroutine _presentationRoutine;
        private bool _isAnimating;
        private bool _isComplete;

        /// <summary>Raised after an accepted move immediately updates authoritative state.</summary>
        public event Action<GridState> StateChanged;

        /// <summary>Raised after the final move's visual animation completes.</summary>
        public event Action<int, int> LevelCompleted;

        /// <summary>Raised when a requested move is blocked and state remains unchanged.</summary>
        public event Action<MoveStatus> MoveRejected;

        /// <summary>Gets the definition for the active level, if initialized.</summary>
        public LevelDefinition ActiveDefinition => _session?.Definition;

        /// <summary>Gets the displayed one-based level number.</summary>
        public int LevelNumber => _levelNumber;

        /// <summary>Gets the authoritative runtime state for the active level, if initialized.</summary>
        public GridState CurrentState => _session?.State;

        /// <summary>Gets whether presentation is currently animating a move or invalid-move feedback.</summary>
        public bool IsAnimating => _isAnimating;

        private void Awake()
        {
            _boardRenderer = GetComponent<BoardRenderer>();
            if (_levelCatalog == null)
                _levelCatalog = Resources.Load<LevelCatalog>("LevelCatalog");
            TextAsset selectedLevel = null;
            if (_levelCatalog != null && _levelCatalog.Levels.Count > 0)
            {
                _levelNumber = Mathf.Clamp(LevelNavigation.ConsumeRequestedLevel(_levelNumber), 1, _levelCatalog.Levels.Count);
                selectedLevel = _levelCatalog.GetLevel(_levelNumber);
            }
            else
                selectedLevel = _levelText;

            if (selectedLevel == null)
                throw new InvalidOperationException("Assign a level catalog or a level text asset to GameController.");

            LevelDefinition definition = LevelParser.Parse(selectedLevel.text);
            _session = new GameSession(definition);
            _boardRenderer.Build(definition, _session.State);
        }

        /// <summary>Attempts one cardinal move; returns true when the logic accepts it.</summary>
        public bool TryMove(MoveDirection direction)
        {
            if (_session == null || _isAnimating || _isComplete)
                return false;

            MoveResult result = _session.Move(direction);
            if (!result.Accepted)
            {
                MoveRejected?.Invoke(result.Status);
                _presentationRoutine = StartCoroutine(ShakePlayer());
                return false;
            }

            _isComplete = result.IsWin;
            StateChanged?.Invoke(_session.State);
            _presentationRoutine = StartCoroutine(AnimateMove(_session.State, result.IsWin));
            return true;
        }

        /// <summary>Undoes one accepted move and snaps views to the restored authoritative state.</summary>
        public bool Undo()
        {
            if (_session == null || _isAnimating || !_session.Undo())
                return false;

            _isComplete = false;
            _boardRenderer.SyncEntities(_session.State);
            StateChanged?.Invoke(_session.State);
            return true;
        }

        /// <summary>Restarts the active level and snaps views to its initial state.</summary>
        public void Restart()
        {
            if (_session == null || _isAnimating)
                return;

            _session.Restart();
            _isComplete = false;
            _boardRenderer.SyncEntities(_session.State);
            StateChanged?.Invoke(_session.State);
        }

        private IEnumerator AnimateMove(GridState targetState, bool isWin)
        {
            _isAnimating = true;
            Transform player = _boardRenderer.PlayerView;
            Vector3 playerStart = player.localPosition;
            Vector3 playerTarget = _boardRenderer.GridToLocalPosition(targetState.PlayerPosition);
            playerTarget.z = -0.02f;

            var boxStarts = new Vector3[_boardRenderer.BoxViews.Count];
            var boxTargets = new Vector3[boxStarts.Length];
            for (int i = 0; i < boxStarts.Length; i++)
            {
                boxStarts[i] = _boardRenderer.BoxViews[i].localPosition;
                boxTargets[i] = _boardRenderer.GridToLocalPosition(targetState.BoxPositions[i]);
                boxTargets[i].z = -0.03f;
            }

            float duration = Mathf.Max(0.01f, _moveDuration);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                player.localPosition = Vector3.Lerp(playerStart, playerTarget, t);
                for (int i = 0; i < boxStarts.Length; i++)
                    _boardRenderer.BoxViews[i].localPosition = Vector3.Lerp(boxStarts[i], boxTargets[i], t);
                yield return null;
            }

            _boardRenderer.SyncEntities(targetState);
            _isAnimating = false;
            _presentationRoutine = null;
            if (isWin)
            {
                if (SaveManager.Instance != null)
                    SaveManager.Instance.RecordLevelCompletion(_levelNumber, targetState.MoveCount);
                LevelCompleted?.Invoke(_levelNumber, targetState.MoveCount);
            }
        }

        private IEnumerator ShakePlayer()
        {
            Transform player = _boardRenderer.PlayerView;
            if (player == null)
                yield break;

            _isAnimating = true;
            Vector3 origin = player.localPosition;
            float duration = Mathf.Max(0.01f, _invalidShakeDuration);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float envelope = 1f - t;
                float offset = Mathf.Sin(t * Mathf.PI * 6f) * _invalidShakeDistance * envelope;
                player.localPosition = origin + new Vector3(offset, 0f, 0f);
                yield return null;
            }

            _boardRenderer.SyncEntities(_session.State);
            _isAnimating = false;
            _presentationRoutine = null;
        }

        private void OnDisable()
        {
            if (_presentationRoutine != null)
            {
                StopCoroutine(_presentationRoutine);
                _presentationRoutine = null;
            }

            _isAnimating = false;
            if (SaveManager.Instance != null)
                SaveManager.Instance.Save();
            if (_session != null && _boardRenderer != null)
                _boardRenderer.SyncEntities(_session.State);
        }
    }
}
