using System.Collections.Generic;

namespace SokobanMini.Core
{
    public class UndoStack
    {
        private readonly Stack<MoveRecord> stack = new Stack<MoveRecord>();

        public int Count => stack.Count;

        public void Push(MoveRecord record)
        {
            stack.Push(record);
        }

        public bool TryPop(out MoveRecord record)
        {
            if (stack.Count > 0)
            {
                record = stack.Pop();
                return true;
            }

            record = default;
            return false;
        }

        public void Clear()
        {
            stack.Clear();
        }
    }
}
