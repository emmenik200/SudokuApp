using System;
using System.Linq;

namespace SudokuApp
{
    public class SudokuSolver
    {
        private readonly Random rnd = new Random();

        public bool FillGrid(int[,] grid)
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (grid[r, c] == 0)
                    {
                        var nums = Enumerable.Range(1, 9).OrderBy(_ => rnd.Next()).ToArray();
                        foreach (var num in nums)
                        {
                            if (IsValidPlacement(grid, r, c, num))
                            {
                                grid[r, c] = num;
                                if (FillGrid(grid)) return true;
                                grid[r, c] = 0;
                            }
                        }
                        return false;
                    }
                }
            }
            return true;
        }

        public bool IsValidPlacement(int[,] grid, int row, int col, int num)
        {
            for (int i = 0; i < 9; i++)
            {
                if (grid[row, i] == num || grid[i, col] == num) return false;
            }
            int startRow = (row / 3) * 3;
            int startCol = (col / 3) * 3;
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (grid[startRow + r, startCol + c] == num) return false;
                }
            }
            return true;
        }
    }
}
