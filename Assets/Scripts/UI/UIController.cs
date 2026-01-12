using UnityEngine;
using UnityEngine.UI;

namespace SokobanMini.UI
{
    public class UIController : MonoBehaviour
    {
        [Header("Top Bar")]
        [SerializeField] private Text levelText;
        [SerializeField] private Text movesText;
        [SerializeField] private Text pushesText;
        [SerializeField] private Text remainingText;

        [Header("Buttons")]
        [SerializeField] private Button undoButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button prevButton;
        [SerializeField] private Button levelSelectButton;

        [Header("Win Panel")]
        [SerializeField] private CanvasGroup winPanel;
        [SerializeField] private Text winStatsText;
        [SerializeField] private Button winNextButton;
        [SerializeField] private Button winRetryButton;

        public bool IsWinVisible => winPanel != null && winPanel.alpha > 0.5f;

        private void Awake()
        {
            if (winPanel != null)
            {
                winPanel.alpha = 0f;
                winPanel.interactable = false;
                winPanel.blocksRaycasts = false;
            }
        }

        public void SetLevelInfo(string name, int index, int total)
        {
            if (levelText != null)
            {
                levelText.text = $"{index:00}/{total:00} - {name}";
            }
        }

        public void UpdateStats(int moves, int pushes, int remaining)
        {
            if (movesText != null)
            {
                movesText.text = $"Moves: {moves}";
            }
            if (pushesText != null)
            {
                pushesText.text = $"Pushes: {pushes}";
            }
            if (remainingText != null)
            {
                remainingText.text = $"Remaining: {remaining}";
            }
        }

        public void ShowWin(int moves, int pushes, float time)
        {
            if (winPanel == null)
            {
                return;
            }

            winPanel.alpha = 1f;
            winPanel.interactable = true;
            winPanel.blocksRaycasts = true;
            if (winStatsText != null)
            {
                winStatsText.text = $"Moves: {moves}\nPushes: {pushes}\nTime: {time:0.0}s";
            }
        }

        public void HideWin()
        {
            if (winPanel == null)
            {
                return;
            }

            winPanel.alpha = 0f;
            winPanel.interactable = false;
            winPanel.blocksRaycasts = false;
        }

        public void SetButtonsInteractable(bool canUndo, bool canNext, bool canPrev)
        {
            if (undoButton != null)
            {
                undoButton.interactable = canUndo;
            }
            if (nextButton != null)
            {
                nextButton.interactable = canNext;
            }
            if (prevButton != null)
            {
                prevButton.interactable = canPrev;
            }
        }
    }
}
