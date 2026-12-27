using System;
using System.Collections.Generic;
using Sokoban.Core;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Sokoban.Gameplay
{
    /// <summary>Builds board and entity views from authoritative Sokoban data.</summary>
    public sealed class BoardRenderer : MonoBehaviour
    {
        [Header("Board")]
        [SerializeField, Min(0.1f)] private float _cellSize = 1f;
        [SerializeField] private Color _goalColor = new Color(0.24f, 0.62f, 0.59f);

        [Header("Board Tiles")]
        [SerializeField] private TileBase _floorTile;
        [SerializeField] private TileBase _wallTile;

        [Header("Entities")]
        [SerializeField, Range(0.5f, 1f)] private float _entityFill = 0.88f;
        [SerializeField] private Sprite _playerSprite;
        [SerializeField] private Sprite _boxSprite;

        private readonly List<Transform> _boxViews = new List<Transform>();
        private Transform _generatedRoot;
        private Transform _playerView;
        private BoardCameraFitter _cameraFitter;
        private LevelDefinition _definition;

        /// <summary>Gets the player view transform for presentation-layer animation.</summary>
        public Transform PlayerView => _playerView;

        /// <summary>Gets box view transforms in the same stable order as GridState.BoxPositions.</summary>
        public IReadOnlyList<Transform> BoxViews => _boxViews;

        private void Awake()
        {
            _cameraFitter = GetComponentInChildren<BoardCameraFitter>(true);
        }

        /// <summary>Builds board tiles and places entity views from the level and current state.</summary>
        public void Build(LevelDefinition definition, GridState state)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (_floorTile == null) throw new InvalidOperationException("Assign a floor tile before building the board.");
            if (_wallTile == null) throw new InvalidOperationException("Assign a wall tile before building the board.");
            if (_playerSprite == null) throw new InvalidOperationException("Assign a player sprite before building the board.");
            if (_boxSprite == null) throw new InvalidOperationException("Assign a box sprite before building the board.");

            _definition = definition;
            Transform previousRoot = _generatedRoot;
            var newRootObject = new GameObject("GeneratedBoard");
            _generatedRoot = newRootObject.transform;
            _generatedRoot.SetParent(transform, false);
            _generatedRoot.localPosition = Vector3.zero;
            _generatedRoot.localRotation = Quaternion.identity;
            _generatedRoot.localScale = Vector3.one;

            var gridObject = new GameObject("BoardGrid");
            gridObject.transform.SetParent(_generatedRoot, false);
            gridObject.transform.localPosition = GridToLocalPosition(new GridPoint(0, 0))
                - new Vector3(_cellSize * 0.5f, _cellSize * 0.5f, 0f);
            Grid grid = gridObject.AddComponent<Grid>();
            grid.cellSize = new Vector3(_cellSize, _cellSize, 1f);

            var tilemapObject = new GameObject("TerrainTilemap");
            tilemapObject.transform.SetParent(gridObject.transform, false);
            Tilemap tilemap = tilemapObject.AddComponent<Tilemap>();
            TilemapRenderer tilemapRenderer = tilemapObject.AddComponent<TilemapRenderer>();
            tilemapRenderer.sortingOrder = 0;

            if (previousRoot != null)
            {
                previousRoot.gameObject.SetActive(false);
                Destroy(previousRoot.gameObject);
            }

            _boxViews.Clear();
            _playerView = null;
            for (int y = 0; y < definition.Height; y++)
            {
                for (int x = 0; x < definition.Width; x++)
                {
                    var point = new GridPoint(x, y);
                    if (definition.IsOutside(point))
                        continue;

                    bool isFloor = definition.IsTraversable(point);
                    tilemap.SetTile(new Vector3Int(x, y, 0), isFloor ? _floorTile : _wallTile);

                    if (definition.IsGoal(point))
                        CreateSquare("Goal", GridToLocalPosition(point) + new Vector3(0f, 0f, -0.01f),
                            _goalColor, _cellSize * 0.36f, 2);
                }
            }

            _playerView = CreateSprite("Player", _playerSprite,
                GridToLocalPosition(state.PlayerPosition) + new Vector3(0f, 0f, -0.02f),
                _cellSize * _entityFill, 4).transform;

            for (int i = 0; i < state.BoxPositions.Count; i++)
            {
                Transform box = CreateSprite("Box", _boxSprite,
                    GridToLocalPosition(state.BoxPositions[i]) + new Vector3(0f, 0f, -0.03f),
                    _cellSize * _entityFill, 5).transform;
                _boxViews.Add(box);
            }

            if (_cameraFitter == null)
                _cameraFitter = GetComponentInChildren<BoardCameraFitter>(true);
            if (_cameraFitter != null)
                _cameraFitter.FitToBoard(transform.position, definition.Width, definition.Height, _cellSize);
        }

        /// <summary>Snaps entity views to the supplied authoritative state.</summary>
        public void SyncEntities(GridState state)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (_definition == null || _playerView == null || state.BoxPositions.Count != _boxViews.Count)
                throw new InvalidOperationException("Build the board with a matching level and state before syncing entities.");

            _playerView.localPosition = GridToLocalPosition(state.PlayerPosition) + new Vector3(0f, 0f, -0.02f);
            for (int i = 0; i < _boxViews.Count; i++)
                _boxViews[i].localPosition = GridToLocalPosition(state.BoxPositions[i]) + new Vector3(0f, 0f, -0.03f);
        }

        /// <summary>Converts a grid cell into a centered board-local world position.</summary>
        public Vector3 GridToLocalPosition(GridPoint point)
        {
            if (_definition == null)
                throw new InvalidOperationException("Build the board before converting grid positions.");

            float x = (point.X - (_definition.Width - 1) * 0.5f) * _cellSize;
            float y = (point.Y - (_definition.Height - 1) * 0.5f) * _cellSize;
            return new Vector3(x, y, 0f);
        }

        private SpriteRenderer CreateSquare(string objectName, Vector3 localPosition, Color color, float size, int sortingOrder)
        {
            var tile = new GameObject(objectName);
            tile.transform.SetParent(_generatedRoot, false);
            tile.transform.localPosition = localPosition;
            tile.transform.localScale = new Vector3(size, size, 1f);

            SpriteRenderer renderer = tile.AddComponent<SpriteRenderer>();
            renderer.sprite = WhiteSquareSprite.Value;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private SpriteRenderer CreateSprite(string objectName, Sprite sprite, Vector3 localPosition, float size, int sortingOrder)
        {
            var entity = new GameObject(objectName);
            entity.transform.SetParent(_generatedRoot, false);
            entity.transform.localPosition = localPosition;
            entity.transform.localScale = new Vector3(size, size, 1f);

            SpriteRenderer renderer = entity.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static class WhiteSquareSprite
        {
            private static Sprite _value;

            public static Sprite Value
            {
                get
                {
                    if (_value == null)
                    {
                        Texture2D texture = Texture2D.whiteTexture;
                        _value = Sprite.Create(texture,
                            new Rect(0f, 0f, texture.width, texture.height),
                            new Vector2(0.5f, 0.5f), texture.width);
                    }

                    return _value;
                }
            }
        }
    }
}
