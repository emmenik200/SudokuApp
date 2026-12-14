using System.Collections.Generic;

namespace SudokuApp
{
    public class GameSession
    {
        public SudokuBoard Board { get; } = new SudokuBoard();
        public MoveHistory History { get; } = new MoveHistory();
        public HintSystem Hints { get; } = new HintSystem();
        public SudokuValidator Validator { get; } = new SudokuValidator();

        public string Difficulty { get; private set; } = "Łatwy";
        public int SecondsElapsed { get; private set; }
        public bool IsNoteMode { get; private set; }

        public void StartNew(string difficulty, int removedCells)
        {
            Difficulty = difficulty;
            SecondsElapsed = 0;
            IsNoteMode = false;
            Board.Generate(removedCells);
            History.Clear();
            Hints.Reset();
        }

        public void ToggleNoteMode()
        {
            IsNoteMode = !IsNoteMode;
        }

        public void TickSecond()
        {
            SecondsElapsed++;
        }

        public bool MakeMove(int row, int col, int value)
        {
            Field field = Board[row, col];
            if (field.IsFixed) return false;

            int oldValue = field.CurrentValue;
            var oldNotes = new HashSet<int>(field.Notes);

            if (IsNoteMode && value >= 1 && value <= 9)
            {
                Board.ToggleNote(row, col, value);
            }
            else
            {
                if (oldValue == value && oldNotes.Count == 0) return false;
                Board.SetCell(row, col, value);
            }

            History.Push(new Move(row, col, oldValue, field.CurrentValue, oldNotes, field.Notes));
            return true;
        }

        public bool UndoLastMove()
        {
            Move? last = History.Pop();
            if (last == null) return false;

            if (Board.IsEditable(last.Row, last.Col))
            {
                Board.RestoreCellState(last.Row, last.Col, last.OldValue, last.OldNotes);
                return true;
            }
            return false;
        }

        public bool UseHint()
        {
            if (Hints.ApplyHint(Board))
            {
                SecondsElapsed += Hints.PenaltySeconds;
                return true;
            }
            return false;
        }

        public bool CheckVictory()
        {
            return Validator.IsSolved(Board);
        }
    }
}