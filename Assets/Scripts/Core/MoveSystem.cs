using UnityEngine;

namespace SokobanMini.Core
{
    public static class MoveSystem
    {
        public static bool TryMove(GameState state, Vector2Int direction, out MoveRecord record)
        {
            record = new MoveRecord
            {
                PlayerBefore = state.PlayerPosition,
                MoveCountBefore = state.MoveCount,
                PushCountBefore = state.PushCount
            };

            Vector2Int target = state.PlayerPosition + direction;
            if (!state.IsFloor(target) || state.IsWall(target))
            {
                return false;
            }

            bool hasCrate = state.HasCrate(target);
            if (hasCrate)
            {
                Vector2Int beyond = target + direction;
                if (!state.IsFloor(beyond) || state.IsWall(beyond) || state.HasCrate(beyond))
                {
                    return false;
                }

                record.Pushed = true;
                record.CrateBefore = target;
                record.CrateAfter = beyond;
                record.PushCountAfter = state.PushCount + 1;
            }
            else
            {
                record.Pushed = false;
                record.PushCountAfter = state.PushCount;
            }

            record.PlayerAfter = target;
            record.MoveCountAfter = state.MoveCount + 1;
            state.ApplyMove(record);
            return true;
        }
    }
}
