using System;
using Sokoban.Core;
using Sokoban.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Sokoban.UI
{
    /// <summary>Displays the active level and authoritative move and push counters.</summary>
    public sealed class GameplayHudView : MonoBehaviour
    {
        [SerializeField] private GameController _gameController;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private TMP_Text _moveCountText;
        [SerializeField] private TMP_Text _pushCountText;

        private void Awake()
        {
            if (_gameController == null || _levelText == null || _moveCountText == null || _pushCountText == null)
                throw new InvalidOperationException("Assign the GameController and all counter labels to GameplayHudView.");

            var menuObject = new GameObject("GameMenuButton", typeof(RectTransform), typeof(Image), typeof(Button));
            menuObject.transform.SetParent(transform, false);
            RectTransform menuRect = menuObject.GetComponent<RectTransform>();
            menuRect.anchorMin = new Vector2(0.82f, 0.9f);
            menuRect.anchorMax = new Vector2(0.98f, 0.98f);
            menuRect.offsetMin = menuRect.offsetMax = Vector2.zero;
            menuObject.GetComponent<Image>().color = new Color(0.2f, 0.48f, 0.42f, 1f);
            Button menuButton = menuObject.GetComponent<Button>();
            menuButton.onClick.AddListener(ReturnToMenu);
            var labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(menuObject.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
            TMP_Text label = labelObject.GetComponent<TMP_Text>();
            label.text = "MENU";
            label.fontSize = 24;
            label.color = Color.white;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
        }

        private static void ReturnToMenu()
        {
            if (SaveManager.Instance != null)
                SaveManager.Instance.Save();
            SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
        }

        private void OnEnable()
        {
            if (_gameController == null)
                return;

            _gameController.StateChanged += Refresh;
            Refresh(_gameController.CurrentState);
        }

        private void OnDisable()
        {
            if (_gameController != null)
                _gameController.StateChanged -= Refresh;
        }

        private void Refresh(GridState state)
        {
            if (state == null)
                return;

            _levelText.text = $"LEVEL {_gameController.LevelNumber}";
            _moveCountText.text = $"MOVES  {state.MoveCount}";
            _pushCountText.text = $"PUSHES  {state.PushCount}";
        }
    }
}
