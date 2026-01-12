using System.Collections.Generic;
using SokobanMini.Core;
using SokobanMini.Scene;
using UnityEngine;
using UnityEngine.UI;

namespace SokobanMini.UI
{
    public class LevelSelectController : MonoBehaviour
    {
        [SerializeField] private Transform buttonRoot;
        [SerializeField] private Button levelButtonPrefab;
        [SerializeField] private Text headerText;
        [SerializeField] private SceneNavigator sceneNavigator;

        private readonly List<Button> buttons = new List<Button>();
        private List<LevelData> levels;

        private void Start()
        {
            levels = LevelCatalog.LoadAllLevels();
            BuildButtons();
        }

        public void BuildButtons()
        {
            if (buttonRoot == null || levelButtonPrefab == null || levels == null)
            {
                return;
            }

            int maxUnlocked = LevelProgress.GetMaxUnlocked();
            int total = levels.Count;
            if (headerText != null)
            {
                headerText.text = $"Select Level ({maxUnlocked + 1}/{total})";
            }

            for (int i = 0; i < buttons.Count; i++)
            {
                Destroy(buttons[i].gameObject);
            }
            buttons.Clear();

            for (int i = 0; i < total; i++)
            {
                int index = i;
                Button btn = Instantiate(levelButtonPrefab, buttonRoot);
                Text label = btn.GetComponentInChildren<Text>();
                bool unlocked = index <= maxUnlocked;
                if (label != null)
                {
                    int bestMoves = LevelProgress.GetBestMoves(index);
                    int bestPushes = LevelProgress.GetBestPushes(index);
                    string bestText = bestMoves > 0 ? $" ({bestMoves}/{bestPushes})" : string.Empty;
                    label.text = unlocked ? $"{index + 1:00}{bestText}" : "Locked";
                }
                btn.interactable = unlocked;
                btn.onClick.AddListener(() => SelectLevel(index));
                buttons.Add(btn);
            }
        }

        private void SelectLevel(int index)
        {
            LevelProgress.SetCurrentLevel(index);
            LevelProgress.Save();
            if (sceneNavigator != null)
            {
                sceneNavigator.GoToGame();
            }
        }
    }
}
