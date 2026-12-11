using System;

namespace Sokoban.Core
{
    /// <summary>Coordinates moves, undo, and restart for one level without presentation dependencies.</summary>
    public sealed class GameSession
    {
        private readonly GridState _initialState;
        private readonly UndoStack _undo = new UndoStack();
        /// <summary>Gets the immutable definition for this session.</summary>
        public LevelDefinition Definition { get; }
        /// <summary>Gets the authoritative current runtime state.</summary>
        public GridState State { get; private set; }

        /// <summary>Creates a session at a level's initial state.</summary>
        /// <param name="definition">Validated level data.</param>
        public GameSession(LevelDefinition definition)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            _initialState = GridState.CreateInitial(definition);
            State = _initialState;
        }

        /// <summary>Attempts a move and records the previous state when accepted.</summary>
        /// <param name="direction">The cardinal direction to move.</param>
        /// <returns>The move outcome and resulting state.</returns>
        public MoveResult Move(MoveDirection direction)
        {
            MoveResult result = MoveResolver.Resolve(Definition, State, direction);
            if (result.Accepted) { _undo.Record(State); State = result.State; }
            return result;
        }

        /// <summary>Restores the most recent accepted state, if available.</summary>
        /// <returns>True when a move was undone.</returns>
        public bool Undo()
        {
            if (!_undo.TryUndo(out GridState previous)) return false;
            State = previous;
            return true;
        }

        /// <summary>Restores the initial state and clears undo history.</summary>
        public void Restart()
        {
            State = _initialState;
            _undo.Clear();
        }
    }
}
