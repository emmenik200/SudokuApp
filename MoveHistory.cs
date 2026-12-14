using System.Collections.Generic;
using System.Linq;

namespace SudokuApp
{
    public class MoveHistory
    {
        private readonly Stack<Move> history = new Stack<Move>();

        public bool CanUndo => history.Count > 0;

        public void Push(Move move)
        {
            if (move.OldValue != move.NewValue || !move.OldNotes.SetEquals(move.NewNotes))
            {
                history.Push(move);
            }
        }

        public Move? Pop()
        {
            return history.Count > 0 ? history.Pop() : null;
        }

        public void Clear()
        {
            history.Clear();
        }
    }
}
