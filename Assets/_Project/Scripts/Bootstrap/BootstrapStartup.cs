using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sokoban
{
    /// <summary>Creates the persistent application services and opens the main menu.</summary>
    public sealed class BootstrapStartup : MonoBehaviour
    {
        private static bool _hasStarted;

        private void Awake()
        {
            if (_hasStarted)
            {
                Destroy(gameObject);
                return;
            }

            _hasStarted = true;
            DontDestroyOnLoad(gameObject);
            EnsureService<AudioManager>("AudioManager");
            EnsureService<SaveManager>("SaveManager");

            if (SceneManager.GetActiveScene().name != "MainMenu")
                SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
        }

        private static void EnsureService<T>(string objectName) where T : Component
        {
            if (FindFirstObjectByType<T>() != null)
                return;

            var serviceObject = new GameObject(objectName);
            serviceObject.AddComponent<T>();
            DontDestroyOnLoad(serviceObject);
        }
    }
}
