using System;
using UnityEngine;

namespace Sokoban
{
    /// <summary>Persistent owner for local player progress and settings.</summary>
    public sealed class SaveManager : MonoBehaviour
    {
        private const string FurthestUnlockedLevelKey = "sokoban.progress.furthestUnlockedLevel";
        private const string MusicVolumeKey = "sokoban.settings.musicVolume";
        private const string SfxVolumeKey = "sokoban.settings.sfxVolume";
        private const string BestMovesKeyPrefix = "sokoban.score.bestMoves.";

        [SerializeField, Min(1)] private int _levelCount = 151;

        /// <summary>Gets the persistent save service created by Bootstrap.</summary>
        public static SaveManager Instance { get; private set; }

        /// <summary>Raised after either saved volume setting changes.</summary>
        public event Action<float, float> VolumesChanged;

        /// <summary>Gets the highest level currently unlocked, clamped to the catalog size.</summary>
        public int FurthestUnlockedLevel => Mathf.Clamp(
            PlayerPrefs.GetInt(FurthestUnlockedLevelKey, 1), 1, LevelCount);

        /// <summary>Gets the stored music volume in the range 0–1, defaulting to full volume.</summary>
        public float MusicVolume => NormalizeVolume(PlayerPrefs.GetFloat(MusicVolumeKey, 1f));

        /// <summary>Gets the stored SFX volume in the range 0–1, defaulting to full volume.</summary>
        public float SfxVolume => NormalizeVolume(PlayerPrefs.GetFloat(SfxVolumeKey, 1f));

        /// <summary>Gets the configured number of playable levels.</summary>
        public int LevelCount => Mathf.Max(1, _levelCount);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        /// <summary>Gets the best completed move count for a level, or -1 when no score exists.</summary>
        /// <param name="levelNumber">One-based level number.</param>
        public int GetBestMoves(int levelNumber)
        {
            ValidateLevelNumber(levelNumber);
            string key = GetBestMovesKey(levelNumber);
            if (!PlayerPrefs.HasKey(key))
                return -1;

            int bestMoves = PlayerPrefs.GetInt(key, -1);
            return bestMoves >= 0 ? bestMoves : -1;
        }

        /// <summary>Records a completed run, advances sequential unlocks, and stores an improved best score.</summary>
        /// <param name="levelNumber">One-based completed level number.</param>
        /// <param name="moveCount">Moves used by the completed run.</param>
        /// <returns>True when this run established a new best move count.</returns>
        public bool RecordLevelCompletion(int levelNumber, int moveCount)
        {
            ValidateLevelNumber(levelNumber);
            if (moveCount < 0)
                throw new ArgumentOutOfRangeException(nameof(moveCount), "Move count cannot be negative.");

            int furthestUnlocked = FurthestUnlockedLevel;
            int nextUnlockedLevel = Mathf.Min(levelNumber + 1, LevelCount);
            bool progressChanged = nextUnlockedLevel > furthestUnlocked;
            if (progressChanged)
                PlayerPrefs.SetInt(FurthestUnlockedLevelKey, nextUnlockedLevel);

            string bestMovesKey = GetBestMovesKey(levelNumber);
            int previousBest = PlayerPrefs.GetInt(bestMovesKey, int.MaxValue);
            bool hasValidBest = PlayerPrefs.HasKey(bestMovesKey) && previousBest >= 0;
            bool bestMovesUpdated = !hasValidBest || moveCount < previousBest;
            if (bestMovesUpdated)
                PlayerPrefs.SetInt(bestMovesKey, moveCount);

            PlayerPrefs.Save();

            return bestMovesUpdated;
        }

        /// <summary>Stores the music volume, clamped to 0–1, and saves it immediately.</summary>
        public void SetMusicVolume(float volume)
        {
            SetVolume(MusicVolumeKey, NormalizeVolume(volume));
        }

        /// <summary>Stores the SFX volume, clamped to 0–1, and saves it immediately.</summary>
        public void SetSfxVolume(float volume)
        {
            SetVolume(SfxVolumeKey, NormalizeVolume(volume));
        }

        /// <summary>Flushes pending PlayerPrefs changes to persistent storage.</summary>
        public void Save()
        {
            PlayerPrefs.Save();
        }

        private void SetVolume(string key, float volume)
        {
            if (Mathf.Approximately(PlayerPrefs.GetFloat(key, 1f), volume))
                return;

            PlayerPrefs.SetFloat(key, volume);
            PlayerPrefs.Save();
            VolumesChanged?.Invoke(MusicVolume, SfxVolume);
        }

        private void ValidateLevelNumber(int levelNumber)
        {
            if (levelNumber < 1 || levelNumber > LevelCount)
                throw new ArgumentOutOfRangeException(nameof(levelNumber), levelNumber,
                    $"Level number must be between 1 and {LevelCount}.");
        }

        private static string GetBestMovesKey(int levelNumber) => $"{BestMovesKeyPrefix}{levelNumber}";

        private static float NormalizeVolume(float volume)
        {
            return float.IsNaN(volume) ? 1f : Mathf.Clamp01(volume);
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused)
                Save();
        }

        private void OnApplicationQuit() => Save();
    }
}
