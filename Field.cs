using System.Collections.Generic;
using System.Text;

namespace SudokuApp
{
    public class Field
    {
        public int Row { get; }
        public int Col { get; }
        public int SolutionValue { get; set; }
        public int CurrentValue { get; set; }
        public bool IsFixed { get; set; }
        public HashSet<int> Notes { get; private set; } = new HashSet<int>();

        public bool IsEmpty => CurrentValue == 0;

        public Field(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public void SetValue(int value)
        {
            if (IsFixed) return;
            CurrentValue = value;
            Notes.Clear();
        }

        public void ToggleNote(int value)
        {
            if (IsFixed || value < 1 || value > 9) return;
            CurrentValue = 0;

            if (Notes.Contains(value))
                Notes.Remove(value);
            else
                Notes.Add(value);
        }

        public void RestoreState(int value, HashSet<int> notes)
        {
            if (IsFixed) return;
            CurrentValue = value;
            Notes = new HashSet<int>(notes);
        }

        public void LockAsHint()
        {
            CurrentValue = SolutionValue;
            IsFixed = true;
            Notes.Clear();
        }

        public string FormatNotes()
        {
            if (Notes.Count == 0) return string.Empty;

            StringBuilder sb = new StringBuilder();
            for (int n = 1; n <= 9; n++)
            {
                sb.Append(Notes.Contains(n) ? n.ToString() : " ");
                if (n == 3 || n == 6)
                    sb.AppendLine();
                else if (n < 9)
                    sb.Append(' ');
            }
            return sb.ToString();
        }
    }
}