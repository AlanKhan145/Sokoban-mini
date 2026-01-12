using UnityEngine;

namespace SokobanMini.Core
{
    public struct MoveRecord
    {
        public Vector2Int PlayerBefore;
        public Vector2Int PlayerAfter;
        public bool Pushed;
        public Vector2Int CrateBefore;
        public Vector2Int CrateAfter;
        public int MoveCountBefore;
        public int MoveCountAfter;
        public int PushCountBefore;
        public int PushCountAfter;
    }
}
