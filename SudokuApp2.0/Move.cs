using System.Collections.Generic;

namespace SudokuApp
{
    public class Move
    {
        public int Row { get; }
        public int Col { get; }
        public int OldValue { get; }
        public int NewValue { get; }
        public HashSet<int> OldNotes { get; }
        public HashSet<int> NewNotes { get; }

        public Move(int row, int col, int oldValue, int newValue, HashSet<int> oldNotes, HashSet<int> newNotes)
        {
            Row = row;
            Col = col;
            OldValue = oldValue;
            NewValue = newValue;
            OldNotes = new HashSet<int>(oldNotes);
            NewNotes = new HashSet<int>(newNotes);
        }
    }
}
