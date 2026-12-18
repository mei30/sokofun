namespace Sokoban.UI
{
    /// <summary>Passes the selected level between menu and gameplay scene loads.</summary>
    public static class LevelNavigation
    {
        private static int _requestedLevel;

        /// <summary>Sets the level that the next Game scene should load.</summary>
        public static void RequestLevel(int levelNumber) => _requestedLevel = levelNumber;

        /// <summary>Consumes the pending level selection, or returns the supplied fallback.</summary>
        public static int ConsumeRequestedLevel(int fallback)
        {
            if (_requestedLevel <= 0)
                return fallback;

            int requested = _requestedLevel;
            _requestedLevel = 0;
            return requested;
        }
    }
}
