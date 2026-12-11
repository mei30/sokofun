using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Sokoban.Core
{
    /// <summary>Immutable runtime positions and counters for a level.</summary>
    public sealed class GridState
    {
        private readonly ReadOnlyCollection<GridPoint> _boxPositions;
        /// <summary>Gets the player's current grid position.</summary>
        public GridPoint PlayerPosition { get; }
        /// <summary>Gets box positions in their stable identity order.</summary>
        public IReadOnlyList<GridPoint> BoxPositions => _boxPositions;
        /// <summary>Gets the number of accepted player moves.</summary>
        public int MoveCount { get; }
        /// <summary>Gets the number of accepted box pushes.</summary>
        public int PushCount { get; }

        private GridState(GridPoint playerPosition, IList<GridPoint> boxPositions, int moveCount, int pushCount)
        {
            PlayerPosition = playerPosition;
            _boxPositions = new ReadOnlyCollection<GridPoint>(new List<GridPoint>(boxPositions));
            MoveCount = moveCount;
            PushCount = pushCount;
        }

        /// <summary>Creates the initial runtime state defined by a level.</summary>
        /// <param name="definition">Validated level data to initialize.</param>
        public static GridState CreateInitial(LevelDefinition definition)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            return new GridState(definition.PlayerStart, new List<GridPoint>(definition.BoxStarts), 0, 0);
        }

        internal GridState MoveTo(GridPoint playerPosition, IList<GridPoint> boxes, bool pushed) =>
            new GridState(playerPosition, boxes, MoveCount + 1, PushCount + (pushed ? 1 : 0));

        /// <summary>Returns true when this state has identical positions and counters to another.</summary>
        /// <param name="other">The state to compare with.</param>
        public bool ContentEquals(GridState other)
        {
            if (other == null || PlayerPosition != other.PlayerPosition || MoveCount != other.MoveCount || PushCount != other.PushCount || BoxPositions.Count != other.BoxPositions.Count) return false;
            for (int i = 0; i < BoxPositions.Count; i++) if (BoxPositions[i] != other.BoxPositions[i]) return false;
            return true;
        }
    }
}
