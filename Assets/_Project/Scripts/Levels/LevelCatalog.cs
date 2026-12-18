using System.Collections.Generic;
using UnityEngine;

namespace Sokoban.Levels
{
    /// <summary>Ordered references to the playable text level assets.</summary>
    [CreateAssetMenu(fileName = "LevelCatalog", menuName = "Sokoban/Level Catalog")]
    public sealed class LevelCatalog : ScriptableObject
    {
        [SerializeField] private TextAsset[] _levels = System.Array.Empty<TextAsset>();

        /// <summary>Gets the levels in their playable order.</summary>
        public IReadOnlyList<TextAsset> Levels => _levels;

        /// <summary>Gets the level text for a one-based level number.</summary>
        /// <param name="levelNumber">One-based level number.</param>
        /// <returns>The referenced level text asset.</returns>
        public TextAsset GetLevel(int levelNumber)
        {
            if (levelNumber < 1 || levelNumber > _levels.Length)
                throw new System.ArgumentOutOfRangeException(nameof(levelNumber));
            return _levels[levelNumber - 1];
        }
    }
}
