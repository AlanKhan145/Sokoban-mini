using System.Collections.Generic;
using UnityEngine;

namespace SokobanMini.Core
{
    [System.Serializable]
    public class LevelData
    {
        public string Name;
        public int Width;
        public int Height;
        public HashSet<Vector2Int> Walls = new HashSet<Vector2Int>();
        public HashSet<Vector2Int> Floors = new HashSet<Vector2Int>();
        public HashSet<Vector2Int> Goals = new HashSet<Vector2Int>();
        public HashSet<Vector2Int> Crates = new HashSet<Vector2Int>();
        public Vector2Int PlayerStart;
    }
}
