using UnityEngine;

namespace Sokoban
{
    /// <summary>Persistent owner for centralized game audio playback.</summary>
    public sealed class AudioManager : MonoBehaviour
    {
        private void Awake() => DontDestroyOnLoad(gameObject);
    }
}
