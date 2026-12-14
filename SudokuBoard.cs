using System;
using System.Collections.Generic;

namespace SudokuApp
{
    public class SudokuBoard
    {
        public Field[,] Grid { get; private set; } = new Field[9, 9];
        private readonly SudokuSolver solver = new SudokuSolver();

        public Field this[int row, int col] => Grid[row, col];

        public SudokuBoard()
        {
            InitializeGrid();
        }

        private void InitializeGrid()
        {
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    Grid[r, c] = new Field(r, c);
        }

        public void Generate(int removeCount)
        {
            InitializeGrid();

            // Solver działa na roboczej tablicy int[,], po czym przepisujemy wynik do obiektów Field
            int[,] solvedMatrix = new int[9, 9];
            solver.FillGrid(solvedMatrix);

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    Grid[r, c].SolutionValue = solvedMatrix[r, c];
                    Grid[r, c].CurrentValue = solvedMatrix[r, c];
                    Grid[r, c].IsFixed = true;
                }
            }

            Random rnd = new Random();
            int removed = 0;
            while (removed < removeCount)
            {
                int r = rnd.Next(0, 9);
                int c = rnd.Next(0, 9);
                if (Grid[r, c].IsFixed)
                {
                    Grid[r, c].CurrentValue = 0;
                    Grid[r, c].IsFixed = false;
                    removed++;
                }
            }
        }

        public bool IsEditable(int row, int col) => !Grid[row, col].IsFixed;

        public bool SetCell(int row, int col, int value)
        {
            if (Grid[row, col].IsFixed) return false;
            Grid[row, col].SetValue(value);
            return true;
        }

        public bool ToggleNote(int row, int col, int value)
        {
            if (Grid[row, col].IsFixed || value < 1 || value > 9) return false;
            Grid[row, col].ToggleNote(value);
            return true;
        }

        public void RestoreCellState(int row, int col, int value, HashSet<int> notes)
        {
            Grid[row, col].RestoreState(value, notes);
        }

        public void LockHintCell(int row, int col)
        {
            Grid[row, col].LockAsHint();
        }
    }
}