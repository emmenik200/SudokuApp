namespace SudokuApp
{
    public class SudokuValidator
    {
        public bool HasConflict(SudokuBoard board, int row, int col, int val)
        {
            if (val == 0) return false;

            for (int i = 0; i < 9; i++)
            {
                if (i != col && board[row, i].CurrentValue == val) return true;
                if (i != row && board[i, col].CurrentValue == val) return true;
            }

            int startRow = (row / 3) * 3;
            int startCol = (col / 3) * 3;
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    int currR = startRow + r;
                    int currC = startCol + c;
                    if ((currR != row || currC != col) && board[currR, currC].CurrentValue == val)
                        return true;
                }
            }

            return false;
        }

        public bool IsSolved(SudokuBoard board)
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    int val = board[r, c].CurrentValue;
                    if (val == 0 || HasConflict(board, r, c, val))
                        return false;
                }
            }
            return true;
        }
    }
}