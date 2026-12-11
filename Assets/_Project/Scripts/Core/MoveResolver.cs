using System;
using System.Collections.Generic;

namespace Sokoban.Core
{
    /// <summary>Cardinal player movement directions.</summary>
    public enum MoveDirection
    {
        /// <summary>Move toward increasing vertical coordinates.</summary>
        Up,
        /// <summary>Move toward decreasing vertical coordinates.</summary>
        Down,
        /// <summary>Move toward decreasing horizontal coordinates.</summary>
        Left,
        /// <summary>Move toward increasing horizontal coordinates.</summary>
        Right
    }

    /// <summary>Outcome of a movement attempt.</summary>
    public enum MoveStatus
    {
        /// <summary>The player moved into an empty traversable cell.</summary>
        Moved,
        /// <summary>The player moved and pushed one box.</summary>
        Pushed,
        /// <summary>The move or push was blocked by a wall or board edge.</summary>
        BlockedByWall,
        /// <summary>The push was blocked by another box.</summary>
        BlockedByBox
    }

    /// <summary>An immutable resolution result; rejected moves retain the original state.</summary>
    public sealed class MoveResult
    {
        /// <summary>Gets the outcome of the attempted move.</summary>
        public MoveStatus Status { get; }
        /// <summary>Gets the resulting state, or the unchanged input state for a rejected move.</summary>
        public GridState State { get; }
        /// <summary>Gets whether the move changed the state.</summary>
        public bool Accepted => Status == MoveStatus.Moved || Status == MoveStatus.Pushed;
        /// <summary>Gets whether the resulting state has every box on a goal.</summary>
        public bool IsWin { get; }
        internal MoveResult(MoveStatus status, GridState state, bool isWin) { Status = status; State = state; IsWin = isWin; }
    }

    /// <summary>Resolves deterministic, single-cell Sokoban moves without mutating input state.</summary>
    public static class MoveResolver
    {
        /// <summary>Resolves one cardinal move without changing the supplied state.</summary>
        /// <param name="definition">The immutable board topology.</param>
        /// <param name="state">The current runtime state.</param>
        /// <param name="direction">The requested cardinal direction.</param>
        /// <returns>The accepted or rejected move result.</returns>
        public static MoveResult Resolve(LevelDefinition definition, GridState state, MoveDirection direction)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            if (state == null) throw new ArgumentNullException(nameof(state));

            GridPoint offset = GetOffset(direction);
            GridPoint target = state.PlayerPosition + offset;
            if (definition.IsBlocked(target)) return new MoveResult(MoveStatus.BlockedByWall, state, false);

            int boxIndex = IndexOf(state.BoxPositions, target);
            if (boxIndex < 0)
            {
                GridState moved = state.MoveTo(target, new List<GridPoint>(state.BoxPositions), false);
                return new MoveResult(MoveStatus.Moved, moved, WinChecker.IsWon(definition, moved));
            }

            GridPoint boxTarget = target + offset;
            if (definition.IsBlocked(boxTarget)) return new MoveResult(MoveStatus.BlockedByWall, state, false);

            if (IndexOf(state.BoxPositions, boxTarget) >= 0) return new MoveResult(MoveStatus.BlockedByBox, state, false);
            
            var boxes = new List<GridPoint>(state.BoxPositions);
            boxes[boxIndex] = boxTarget;
            GridState pushed = state.MoveTo(target, boxes, true);
            return new MoveResult(MoveStatus.Pushed, pushed, WinChecker.IsWon(definition, pushed));
        }

        private static GridPoint GetOffset(MoveDirection direction)
        {
            switch (direction)
            {
                case MoveDirection.Up: return new GridPoint(0, 1);
                case MoveDirection.Down: return new GridPoint(0, -1);
                case MoveDirection.Left: return new GridPoint(-1, 0);
                case MoveDirection.Right: return new GridPoint(1, 0);
                default: throw new ArgumentOutOfRangeException(nameof(direction), direction, "Movement must be cardinal.");
            }
        }

        private static int IndexOf(IReadOnlyList<GridPoint> points, GridPoint target)
        {
            for (int i = 0; i < points.Count; i++) if (points[i] == target) return i;
            return -1;
        }
    }
}
