using System;

namespace SudokuApp
{
    public class SudokuBoard
    {
        public int[,] Solution { get; private set; } = new int[9, 9];
        public int[,] Initial { get; private set; } = new int[9, 9];
        public int[,] Current { get; private set; } = new int[9, 9];

        private readonly SudokuSolver solver = new SudokuSolver();

        public void Generate(int removeCount)
        {
            Solution = new int[9, 9];
            solver.FillGrid(Solution);

            Initial = (int[,])Solution.Clone();

            Random rnd = new Random();
            int removed = 0;
            while (removed < removeCount)
            {
                int r = rnd.Next(0, 9);
                int c = rnd.Next(0, 9);
                if (Initial[r, c] != 0)
                {
                    Initial[r, c] = 0;
                    removed++;
                }
            }

            Current = (int[,])Initial.Clone();
        }

        public bool SetCell(int row, int col, int value)
        {
            if (Initial[row, col] != 0) return false;
            Current[row, col] = value;
            return true;
        }

        public bool IsSolved()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (Current[r, c] != Solution[r, c]) return false;
                }
            }
            return true;
        }
    }
}
