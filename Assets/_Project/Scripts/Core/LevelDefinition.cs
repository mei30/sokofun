using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Sokoban.Core
{
    /// <summary>Immutable board topology and the initial entity positions for a level.</summary>
    public sealed class LevelDefinition
    {
        private readonly HashSet<GridPoint> _walls;
        private readonly HashSet<GridPoint> _outside;
        private readonly HashSet<GridPoint> _goals;
        private readonly ReadOnlyCollection<GridPoint> _boxPositions;

        /// <summary>Gets the rectangular board width in cells.</summary>
        public int Width { get; }
        /// <summary>Gets the rectangular board height in cells.</summary>
        public int Height { get; }
        /// <summary>Gets the player's initial grid position.</summary>
        public GridPoint PlayerStart { get; }
        /// <summary>Gets all wall positions.</summary>
        public IReadOnlyCollection<GridPoint> Walls { get; }
        /// <summary>Gets cells representing whitespace outside the enclosed board.</summary>
        public IReadOnlyCollection<GridPoint> Outside { get; }
        /// <summary>Gets all goal positions.</summary>
        public IReadOnlyCollection<GridPoint> Goals { get; }
        /// <summary>Gets box initial positions in stable level-text order.</summary>
        public IReadOnlyList<GridPoint> BoxStarts => _boxPositions;

        /// <summary>Creates a validated, immutable level definition.</summary>
        /// <param name="width">Board width in cells.</param>
        /// <param name="height">Board height in cells.</param>
        /// <param name="walls">Wall cells.</param>
        /// <param name="goals">Goal cells.</param>
        /// <param name="playerStart">Initial player cell.</param>
        /// <param name="boxStarts">Initial box cells.</param>
        /// <param name="outside">Optional cells that are whitespace outside the enclosed board.</param>
        /// <exception cref="ArgumentException">Thrown when board contents or entity positions are invalid.</exception>
        public LevelDefinition(int width, int height, IEnumerable<GridPoint> walls, IEnumerable<GridPoint> goals, GridPoint playerStart, IEnumerable<GridPoint> boxStarts, IEnumerable<GridPoint> outside = null)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
            if (walls == null) throw new ArgumentNullException(nameof(walls));
            if (goals == null) throw new ArgumentNullException(nameof(goals));
            if (boxStarts == null) throw new ArgumentNullException(nameof(boxStarts));
            Width = width;
            Height = height;
            _walls = CopyAndValidate(walls, "wall");
            _outside = outside == null ? new HashSet<GridPoint>() : CopyAndValidate(outside, "outside");
            foreach (GridPoint outsidePoint in _outside)
                if (_walls.Contains(outsidePoint)) throw new ArgumentException($"The outside cell at {outsidePoint} is also a wall.", nameof(outside));
            _goals = CopyAndValidate(goals, "goal");
            foreach (GridPoint goal in _goals)
                if (_walls.Contains(goal)) throw new ArgumentException($"The goal at {goal} is on a wall.", nameof(goals));
            var boxes = new List<GridPoint>(boxStarts);
            if (boxes.Count == 0) throw new ArgumentException("A level must contain at least one box.", nameof(boxStarts));
            if (boxes.Count != _goals.Count) throw new ArgumentException($"The level has {boxes.Count} boxes but {_goals.Count} goals.", nameof(boxStarts));

            var occupied = new HashSet<GridPoint>();
            ValidateEntity(playerStart, "player");
            if (!occupied.Add(playerStart)) throw new ArgumentException("The player position is occupied.", nameof(playerStart));
            foreach (GridPoint box in boxes)
            {
                ValidateEntity(box, "box");
                if (!occupied.Add(box)) throw new ArgumentException($"More than one entity occupies {box}.", nameof(boxStarts));
            }
            _boxPositions = boxes.AsReadOnly();
            PlayerStart = playerStart;
            Walls = new ReadOnlyCollection<GridPoint>(new List<GridPoint>(_walls));
            Outside = new ReadOnlyCollection<GridPoint>(new List<GridPoint>(_outside));
            Goals = new ReadOnlyCollection<GridPoint>(new List<GridPoint>(_goals));
        }

        /// <summary>Returns true when the cell is inside the board and is not a wall.</summary>
        public bool IsTraversable(GridPoint point) => IsInside(point) && !_walls.Contains(point) && !_outside.Contains(point);
        /// <summary>Returns true when the coordinate lies within the rectangular board bounds.</summary>
        public bool IsInside(GridPoint point) => point.X >= 0 && point.X < Width && point.Y >= 0 && point.Y < Height;
        /// <summary>Returns true when the cell is a goal.</summary>
        public bool IsGoal(GridPoint point) => _goals.Contains(point);
        /// <summary>Returns true when the cell is whitespace outside the wall-enclosed board.</summary>
        public bool IsOutside(GridPoint point) => _outside.Contains(point);
        /// <summary>Returns true when the cell is a wall or outside the board.</summary>
        public bool IsBlocked(GridPoint point) => !IsTraversable(point);

        private HashSet<GridPoint> CopyAndValidate(IEnumerable<GridPoint> points, string kind)
        {
            var copy = new HashSet<GridPoint>();
            foreach (GridPoint point in points)
            {
                if (!IsInside(point)) throw new ArgumentException($"The {kind} at {point} is outside the board.", kind);
                if (!copy.Add(point)) throw new ArgumentException($"Duplicate {kind} at {point}.", kind);
            }
            return copy;
        }

        private void ValidateEntity(GridPoint point, string kind)
        {
            if (!IsTraversable(point)) throw new ArgumentException($"The {kind} at {point} is on a wall or outside the board.", kind);
        }
    }
}
