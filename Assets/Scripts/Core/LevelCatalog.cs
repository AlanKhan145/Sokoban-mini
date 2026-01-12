using System.Collections.Generic;
using UnityEngine;

namespace SokobanMini.Core
{
    public static class LevelCatalog
    {
        public static List<LevelData> LoadAllLevels()
        {
            List<LevelData> levels = new List<LevelData>();
            TextAsset[] assets = Resources.LoadAll<TextAsset>("Levels");
            for (int i = 0; i < assets.Length; i++)
            {
                List<LevelData> parsed = LevelParser.ParseAll(assets[i]);
                for (int j = 0; j < parsed.Count; j++)
                {
                    levels.Add(parsed[j]);
                }
            }
            return levels;
        }
    }
}
