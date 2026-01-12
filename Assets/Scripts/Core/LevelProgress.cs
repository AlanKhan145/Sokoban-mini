using UnityEngine;

namespace SokobanMini.Core
{
    public static class LevelProgress
    {
        private const string MaxUnlockedKey = "Sokoban.MaxUnlocked";
        private const string CurrentLevelKey = "Sokoban.CurrentLevel";

        public static int GetMaxUnlocked()
        {
            return PlayerPrefs.GetInt(MaxUnlockedKey, 0);
        }

        public static void SetMaxUnlocked(int index)
        {
            PlayerPrefs.SetInt(MaxUnlockedKey, index);
        }

        public static int GetCurrentLevel()
        {
            return PlayerPrefs.GetInt(CurrentLevelKey, 0);
        }

        public static void SetCurrentLevel(int index)
        {
            PlayerPrefs.SetInt(CurrentLevelKey, index);
        }

        public static int GetBestMoves(int levelIndex)
        {
            return PlayerPrefs.GetInt(GetBestMovesKey(levelIndex), 0);
        }

        public static int GetBestPushes(int levelIndex)
        {
            return PlayerPrefs.GetInt(GetBestPushesKey(levelIndex), 0);
        }

        public static void SetBest(int levelIndex, int moves, int pushes)
        {
            string moveKey = GetBestMovesKey(levelIndex);
            string pushKey = GetBestPushesKey(levelIndex);

            int currentMoves = PlayerPrefs.GetInt(moveKey, 0);
            int currentPushes = PlayerPrefs.GetInt(pushKey, 0);

            if (currentMoves == 0 || moves < currentMoves)
            {
                PlayerPrefs.SetInt(moveKey, moves);
            }

            if (currentPushes == 0 || pushes < currentPushes)
            {
                PlayerPrefs.SetInt(pushKey, pushes);
            }
        }

        public static void Save()
        {
            PlayerPrefs.Save();
        }

        private static string GetBestMovesKey(int index) => $"Sokoban.BestMoves.{index}";
        private static string GetBestPushesKey(int index) => $"Sokoban.BestPushes.{index}";
    }
}
