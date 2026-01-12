using System.Collections.Generic;
using NUnit.Framework;
using SokobanMini.Core;
using UnityEngine;

namespace SokobanMini.Tests
{
    public class MoveSystemTests
    {
        private LevelData CreateLevel(string[] lines)
        {
            Assert.IsTrue(LevelParser.TryParse(new List<string>(lines), "Test", out LevelData level, out string error), error);
            return level;
        }

        [Test]
        public void BlockedByWall()
        {
            LevelData level = CreateLevel(new[]
            {
                "#####",
                "#P#G#",
                "#B..#",
                "#####"
            });

            GameState state = new GameState(level);
            bool moved = MoveSystem.TryMove(state, Vector2Int.right, out _);
            Assert.IsFalse(moved);
            Assert.AreEqual(level.PlayerStart, state.PlayerPosition);
        }

        [Test]
        public void PushCrateValid()
        {
            LevelData level = CreateLevel(new[]
            {
                "#####",
                "#PBG#",
                "#...#",
                "#####"
            });

            GameState state = new GameState(level);
            bool moved = MoveSystem.TryMove(state, Vector2Int.right, out MoveRecord record);
            Assert.IsTrue(moved);
            Assert.IsTrue(record.Pushed);
            Assert.IsTrue(state.Crates.Contains(new Vector2Int(3, 1)));
            Assert.AreEqual(1, state.PushCount);
        }

        [Test]
        public void PushBlockedByCrate()
        {
            LevelData level = CreateLevel(new[]
            {
                "######",
                "#PBBG#",
                "#....#",
                "######"
            });

            GameState state = new GameState(level);
            bool moved = MoveSystem.TryMove(state, Vector2Int.right, out _);
            Assert.IsFalse(moved);
        }

        [Test]
        public void WinConditionWhenGoalsFilled()
        {
            LevelData level = CreateLevel(new[]
            {
                "#####",
                "#P*G#",
                "#...#",
                "#####"
            });

            GameState state = new GameState(level);
            Assert.IsTrue(state.IsWin);
        }

        [Test]
        public void UndoRestoresStateAndCounters()
        {
            LevelData level = CreateLevel(new[]
            {
                "#####",
                "#PBG#",
                "#...#",
                "#####"
            });

            GameState state = new GameState(level);
            bool moved = MoveSystem.TryMove(state, Vector2Int.right, out MoveRecord record);
            Assert.IsTrue(moved);
            state.UndoMove(record);
            Assert.AreEqual(level.PlayerStart, state.PlayerPosition);
            Assert.AreEqual(0, state.MoveCount);
            Assert.AreEqual(0, state.PushCount);
            Assert.IsTrue(state.Crates.Contains(new Vector2Int(2, 1)));
        }
    }
}
