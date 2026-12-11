using System.Collections.Generic;

namespace Sokoban.Core
{
    /// <summary>Checks whether all boxes occupy goal cells.</summary>
    public static class WinChecker
    {
        /// <summary>Returns whether every box occupies a goal cell.</summary>
        /// <param name="definition">The level topology and goal set.</param>
        /// <param name="state">The runtime state to evaluate.</param>
        public static bool IsWon(LevelDefinition definition, GridState state)
        {
            if (definition == null || state == null || state.BoxPositions.Count != definition.Goals.Count) return false;
            for (int i = 0; i < state.BoxPositions.Count; i++) if (!definition.IsGoal(state.BoxPositions[i])) return false;
            return true;
        }
    }
}
