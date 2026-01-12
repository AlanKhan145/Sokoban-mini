using System.Collections.Generic;
using UnityEngine;

namespace SokobanMini.Core
{
    public class LevelManager : MonoBehaviour
    {
        [SerializeField] private BoardRenderer boardRenderer;
        [SerializeField] private UI.UIController uiController;
        [SerializeField] private Audio.AudioManager audioManager;
        [SerializeField] private Scene.FadeController fadeController;

        private readonly List<LevelData> levels = new List<LevelData>();
        private GameState gameState;
        private UndoStack undoStack = new UndoStack();
        private int currentIndex;
        private float levelStartTime;

        public IReadOnlyList<LevelData> Levels => levels;
        public int CurrentIndex => currentIndex;
        public GameState State => gameState;

        private void Awake()
        {
            levels.AddRange(LevelCatalog.LoadAllLevels());
        }

        private void Start()
        {
            int initialIndex = Mathf.Clamp(LevelProgress.GetCurrentLevel(), 0, levels.Count - 1);
            LoadLevel(initialIndex);
        }

        public void LoadLevel(int index)
        {
            if (levels.Count == 0)
            {
                Debug.LogWarning("No levels loaded.");
                return;
            }

            currentIndex = Mathf.Clamp(index, 0, levels.Count - 1);
            LevelProgress.SetCurrentLevel(currentIndex);
            gameState = new GameState(levels[currentIndex]);
            undoStack.Clear();
            levelStartTime = Time.time;

            if (fadeController != null)
            {
                fadeController.FadeIn();
            }

            boardRenderer.RenderLevel(levels[currentIndex], gameState);
            uiController.SetLevelInfo(levels[currentIndex].Name, currentIndex + 1, levels.Count);
            uiController.UpdateStats(gameState.MoveCount, gameState.PushCount, gameState.GoalsRemaining);
            uiController.HideWin();
            UpdateButtons();
        }

        public void RequestMove(Vector2Int direction)
        {
            if (gameState == null || uiController.IsWinVisible)
            {
                return;
            }

            if (MoveSystem.TryMove(gameState, direction, out MoveRecord record))
            {
                undoStack.Push(record);
                boardRenderer.AnimateMove(record, gameState);
                uiController.UpdateStats(gameState.MoveCount, gameState.PushCount, gameState.GoalsRemaining);
                if (record.Pushed)
                {
                    audioManager.PlayPush();
                }
                else
                {
                    audioManager.PlayMove();
                }

                if (gameState.IsWin)
                {
                    HandleWin();
                }
                UpdateButtons();
            }
        }

        public void Undo()
        {
            if (gameState == null || uiController.IsWinVisible)
            {
                return;
            }

            if (undoStack.TryPop(out MoveRecord record))
            {
                gameState.UndoMove(record);
                boardRenderer.AnimateUndo(record, gameState);
                uiController.UpdateStats(gameState.MoveCount, gameState.PushCount, gameState.GoalsRemaining);
                audioManager.PlayUndo();
                UpdateButtons();
            }
        }

        public void Restart()
        {
            LoadLevel(currentIndex);
        }

        public void NextLevel()
        {
            LoadLevel(Mathf.Min(currentIndex + 1, levels.Count - 1));
        }

        public void PrevLevel()
        {
            LoadLevel(Mathf.Max(currentIndex - 1, 0));
        }

        public void LoadLevelFromSelect(int index)
        {
            LoadLevel(index);
        }

        private void HandleWin()
        {
            audioManager.PlayWin();
            float timeTaken = Time.time - levelStartTime;
            LevelProgress.SetBest(currentIndex, gameState.MoveCount, gameState.PushCount);
            int maxUnlocked = Mathf.Max(LevelProgress.GetMaxUnlocked(), currentIndex + 1);
            LevelProgress.SetMaxUnlocked(Mathf.Min(maxUnlocked, levels.Count - 1));
            LevelProgress.Save();
            uiController.ShowWin(gameState.MoveCount, gameState.PushCount, timeTaken);
            boardRenderer.PlayWinEffects();
        }

        private void UpdateButtons()
        {
            if (uiController != null)
            {
                uiController.SetButtonsInteractable(undoStack.Count > 0, currentIndex < levels.Count - 1, currentIndex > 0);
            }
        }
    }
}
