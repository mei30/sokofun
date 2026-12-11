using System.Collections.Generic;

namespace Sokoban.Core
{
    /// <summary>Stores immutable snapshots of accepted runtime states for exact undo.</summary>
    public sealed class UndoStack
    {
        private readonly Stack<GridState> _states = new Stack<GridState>();
        /// <summary>Gets the number of stored prior states.</summary>
        public int Count => _states.Count;
        /// <summary>Records a prior runtime state for a later undo operation.</summary>
        /// <param name="state">The immutable state to save.</param>
        public void Record(GridState state) { if (state != null) _states.Push(state); }
        /// <summary>Restores the latest saved state when one exists.</summary>
        /// <param name="state">Receives the restored state or null when history is empty.</param>
        /// <returns>True when a state was restored.</returns>
        public bool TryUndo(out GridState state)
        {
            if (_states.Count == 0) { state = null; return false; }
            state = _states.Pop();
            return true;
        }
        /// <summary>Removes all saved states from the undo history.</summary>
        public void Clear() => _states.Clear();
    }
}
