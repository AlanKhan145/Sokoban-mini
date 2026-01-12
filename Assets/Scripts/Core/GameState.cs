using System.Collections.Generic;
using UnityEngine;

namespace SokobanMini.Core
{
    public class GameState
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public Vector2Int PlayerPosition { get; private set; }
        public HashSet<Vector2Int> Walls { get; private set; }
        public HashSet<Vector2Int> Goals { get; private set; }
        public HashSet<Vector2Int> Crates { get; private set; }
        public HashSet<Vector2Int> Floors { get; private set; }

        public int MoveCount { get; private set; }
        public int PushCount { get; private set; }

        public GameState(LevelData data)
        {
            Width = data.Width;
            Height = data.Height;
            PlayerPosition = data.PlayerStart;
            Walls = new HashSet<Vector2Int>(data.Walls);
            Goals = new HashSet<Vector2Int>(data.Goals);
            Crates = new HashSet<Vector2Int>(data.Crates);
            Floors = new HashSet<Vector2Int>(data.Floors);
            MoveCount = 0;
            PushCount = 0;
        }

        public bool IsWall(Vector2Int pos) => Walls.Contains(pos);
        public bool IsGoal(Vector2Int pos) => Goals.Contains(pos);
        public bool HasCrate(Vector2Int pos) => Crates.Contains(pos);
        public bool IsFloor(Vector2Int pos) => Floors.Contains(pos) && !IsWall(pos);

        public int GoalsRemaining
        {
            get
            {
                int remaining = 0;
                foreach (Vector2Int goal in Goals)
                {
                    if (!Crates.Contains(goal))
                    {
                        remaining++;
                    }
                }
                return remaining;
            }
        }

        public bool IsWin => GoalsRemaining == 0;

        public void ApplyMove(MoveRecord record)
        {
            PlayerPosition = record.PlayerAfter;
            if (record.Pushed)
            {
                Crates.Remove(record.CrateBefore);
                Crates.Add(record.CrateAfter);
                PushCount = record.PushCountAfter;
            }

            MoveCount = record.MoveCountAfter;
        }

        public void UndoMove(MoveRecord record)
        {
            PlayerPosition = record.PlayerBefore;
            if (record.Pushed)
            {
                Crates.Remove(record.CrateAfter);
                Crates.Add(record.CrateBefore);
            }

            MoveCount = record.MoveCountBefore;
            PushCount = record.PushCountBefore;
        }
    }
}
