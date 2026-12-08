using UnityEngine;

namespace Sokoban
{
    /// <summary>Persistent owner for local player progress and settings.</summary>
    public sealed class SaveManager : MonoBehaviour
    {
        private void Awake() => DontDestroyOnLoad(gameObject);
    }
}
