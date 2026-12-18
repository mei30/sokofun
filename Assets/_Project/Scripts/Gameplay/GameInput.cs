using Sokoban.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Sokoban.Gameplay
{
    /// <summary>Routes keyboard actions and on-screen controls to the active game controller.</summary>
    public sealed class GameInput : MonoBehaviour
    {
        [SerializeField] private InputActionAsset _actions;
        [SerializeField] private GameController _controller;
        [SerializeField] private Button _upButton;
        [SerializeField] private Button _downButton;
        [SerializeField] private Button _leftButton;
        [SerializeField] private Button _rightButton;
        [SerializeField] private Button _undoButton;
        [SerializeField] private Button _restartButton;

        private InputAction _moveAction;
        private InputAction _undoAction;
        private InputAction _restartAction;
        private Vector2 _pendingMove;
        private bool _hasPendingMove;

        private void OnEnable()
        {
            if (_actions == null || _controller == null)
            {
                Debug.LogError("GameInput requires an InputActionAsset and GameController.", this);
                enabled = false;
                return;
            }

            InputActionMap playerMap = _actions.FindActionMap("Player", true);
            _moveAction = playerMap.FindAction("Move", true);
            _undoAction = playerMap.FindAction("Undo", true);
            _restartAction = playerMap.FindAction("Restart", true);

            _moveAction.performed += OnMovePerformed;
            _undoAction.performed += OnUndoPerformed;
            _restartAction.performed += OnRestartPerformed;
            AddButtonListeners();

            _moveAction.Enable();
            _undoAction.Enable();
            _restartAction.Enable();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame))
            {
                ReturnToMenu();
                return;
            }

            if (!_hasPendingMove)
                return;

            Vector2 value = _pendingMove;
            _hasPendingMove = false;
            bool horizontal = Mathf.Abs(value.x) > 0.1f;
            bool vertical = Mathf.Abs(value.y) > 0.1f;

            // Sample once after the Input System update so simultaneous keys form one ignored diagonal.
            if (horizontal == vertical)
                return;

            if (horizontal)
                RequestMove(value.x > 0f ? MoveDirection.Right : MoveDirection.Left);
            else
                RequestMove(value.y > 0f ? MoveDirection.Up : MoveDirection.Down);
        }

        private void OnDisable()
        {
            if (_moveAction != null)
            {
                _moveAction.performed -= OnMovePerformed;
                _moveAction.Disable();
            }

            if (_undoAction != null)
            {
                _undoAction.performed -= OnUndoPerformed;
                _undoAction.Disable();
            }

            if (_restartAction != null)
            {
                _restartAction.performed -= OnRestartPerformed;
                _restartAction.Disable();
            }

            RemoveButtonListeners();
            _hasPendingMove = false;
        }

        /// <summary>Requests one move upward through the shared game controller.</summary>
        public void MoveUp() => RequestMove(MoveDirection.Up);

        /// <summary>Requests one move downward through the shared game controller.</summary>
        public void MoveDown() => RequestMove(MoveDirection.Down);

        /// <summary>Requests one move left through the shared game controller.</summary>
        public void MoveLeft() => RequestMove(MoveDirection.Left);

        /// <summary>Requests one move right through the shared game controller.</summary>
        public void MoveRight() => RequestMove(MoveDirection.Right);

        private void OnMovePerformed(InputAction.CallbackContext context)
        {
            _pendingMove = context.ReadValue<Vector2>();
            _hasPendingMove = true;
        }

        private void OnUndoPerformed(InputAction.CallbackContext context) => _controller.Undo();

        private void OnRestartPerformed(InputAction.CallbackContext context) => _controller.Restart();

        private void OnUndoButtonClicked() => _controller.Undo();

        private void OnRestartButtonClicked() => _controller.Restart();

        private static void ReturnToMenu()
        {
            if (SaveManager.Instance != null)
                SaveManager.Instance.Save();
            SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
        }

        private void RequestMove(MoveDirection direction)
        {
            if (_controller != null)
                _controller.TryMove(direction);
        }

        private void AddButtonListeners()
        {
            if (_upButton != null) _upButton.onClick.AddListener(MoveUp);
            if (_downButton != null) _downButton.onClick.AddListener(MoveDown);
            if (_leftButton != null) _leftButton.onClick.AddListener(MoveLeft);
            if (_rightButton != null) _rightButton.onClick.AddListener(MoveRight);
            if (_undoButton != null) _undoButton.onClick.AddListener(OnUndoButtonClicked);
            if (_restartButton != null) _restartButton.onClick.AddListener(OnRestartButtonClicked);
        }

        private void RemoveButtonListeners()
        {
            if (_upButton != null) _upButton.onClick.RemoveListener(MoveUp);
            if (_downButton != null) _downButton.onClick.RemoveListener(MoveDown);
            if (_leftButton != null) _leftButton.onClick.RemoveListener(MoveLeft);
            if (_rightButton != null) _rightButton.onClick.RemoveListener(MoveRight);
            if (_undoButton != null) _undoButton.onClick.RemoveListener(OnUndoButtonClicked);
            if (_restartButton != null) _restartButton.onClick.RemoveListener(OnRestartButtonClicked);
        }
    }
}
