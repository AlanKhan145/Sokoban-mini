using System.Collections.Generic;
using UnityEngine;

namespace SokobanMini.Core
{
    public static class LevelParser
    {
        private static readonly HashSet<char> ValidChars = new HashSet<char> { '#', '.', 'G', 'P', 'B', '*', '+', ' ' };

        public static List<LevelData> ParseAll(TextAsset textAsset)
        {
            List<LevelData> levels = new List<LevelData>();
            if (textAsset == null || string.IsNullOrWhiteSpace(textAsset.text))
            {
                Debug.LogWarning("LevelParser: empty TextAsset.");
                return levels;
            }

            string[] rawLines = textAsset.text.Replace("\r", "").Split('\n');
            List<string> current = new List<string>();
            string currentName = string.Empty;

            for (int i = 0; i < rawLines.Length; i++)
            {
                string line = rawLines[i];
                if (line.StartsWith(";"))
                {
                    currentName = line.TrimStart(';').Trim();
                    continue;
                }

                if (string.IsNullOrWhiteSpace(line))
                {
                    TryAddLevel(levels, current, currentName, textAsset.name);
                    current.Clear();
                    currentName = string.Empty;
                    continue;
                }

                current.Add(line);
            }

            TryAddLevel(levels, current, currentName, textAsset.name);
            return levels;
        }

        private static void TryAddLevel(List<LevelData> levels, List<string> lines, string name, string source)
        {
            if (lines.Count == 0)
            {
                return;
            }

            if (!TryParse(lines, name, out LevelData level, out string error))
            {
                Debug.LogWarning($"LevelParser: {error} (source {source}).");
                return;
            }

            if (string.IsNullOrEmpty(level.Name))
            {
                level.Name = $"Level {levels.Count + 1}";
            }

            levels.Add(level);
        }

        public static bool TryParse(List<string> lines, string name, out LevelData level, out string error)
        {
            level = new LevelData();
            error = string.Empty;

            if (lines == null || lines.Count == 0)
            {
                error = "No lines provided.";
                return false;
            }

            int width = lines[0].Length;
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Length != width)
                {
                    error = "Map is not rectangular.";
                    return false;
                }
            }

            int playerCount = 0;
            int crateCount = 0;
            int goalCount = 0;

            level.Name = name;
            level.Width = width;
            level.Height = lines.Count;

            for (int y = 0; y < level.Height; y++)
            {
                string line = lines[level.Height - 1 - y];
                for (int x = 0; x < level.Width; x++)
                {
                    char c = line[x];
                    if (!ValidChars.Contains(c))
                    {
                        error = $"Invalid character '{c}' at ({x},{y}).";
                        return false;
                    }

                    Vector2Int pos = new Vector2Int(x, y);
                    if (c != ' ')
                    {
                        level.Floors.Add(pos);
                    }

                    switch (c)
                    {
                        case '#':
                            level.Walls.Add(pos);
                            break;
                        case 'G':
                            level.Goals.Add(pos);
                            goalCount++;
                            break;
                        case 'P':
                            level.PlayerStart = pos;
                            playerCount++;
                            break;
                        case 'B':
                            level.Crates.Add(pos);
                            crateCount++;
                            break;
                        case '*':
                            level.Crates.Add(pos);
                            level.Goals.Add(pos);
                            crateCount++;
                            goalCount++;
                            break;
                        case '+':
                            level.PlayerStart = pos;
                            level.Goals.Add(pos);
                            playerCount++;
                            goalCount++;
                            break;
                        case '.':
                            break;
                    }
                }
            }

            if (playerCount != 1)
            {
                error = "Level must have exactly one player.";
                return false;
            }

            if (crateCount < 1)
            {
                error = "Level must have at least one crate.";
                return false;
            }

            if (goalCount < crateCount)
            {
                Debug.LogWarning($"LevelParser: goals ({goalCount}) less than crates ({crateCount}).");
            }

            return true;
        }
    }
}
