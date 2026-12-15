using UnityEngine;

namespace Sokoban.Gameplay
{
    /// <summary>Fits an orthographic camera to a board and refits when the viewport aspect changes.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class BoardCameraFitter : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _padding = 0.75f;

        private Camera _camera;
        private Vector3 _boardCenter;
        private float _boardWidth;
        private float _boardHeight;
        private float _lastAspect;
        private bool _hasBoard;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _camera.orthographic = true;
        }

        private void LateUpdate()
        {
            if (_hasBoard && Mathf.Abs(_camera.aspect - _lastAspect) > 0.001f)
                Refit();
        }

        /// <summary>Fits the camera to the board bounds, adding padding on every side.</summary>
        public void FitToBoard(Vector3 center, int width, int height, float cellSize)
        {
            _boardCenter = center;
            _boardWidth = width * cellSize;
            _boardHeight = height * cellSize;
            _hasBoard = true;
            Refit();
        }

        private void Refit()
        {
            if (_camera == null)
                _camera = GetComponent<Camera>();

            _camera.orthographic = true;
            float verticalSize = Mathf.Max(
                _boardHeight * 0.5f + _padding,
                (_boardWidth * 0.5f + _padding) / Mathf.Max(_camera.aspect, 0.01f));
            _camera.orthographicSize = verticalSize;
            transform.position = new Vector3(_boardCenter.x, _boardCenter.y, -10f);
            transform.rotation = Quaternion.identity;
            _lastAspect = _camera.aspect;
        }
    }
}
