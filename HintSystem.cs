using System;
using System.Collections.Generic;

namespace SudokuApp
{
    public class HintSystem
    {
        public int MaxHints { get; } = 3;
        public int RemainingHints { get; private set; }
        public int PenaltySeconds { get; } = 15;

        public void Reset()
        {
            RemainingHints = MaxHints;
        }

        public bool ApplyHint(SudokuBoard board)
        {
            if (RemainingHints <= 0) return false;

            var candidates = new List<(int r, int c)>();
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    Field field = board[r, c];
                    if (!field.IsFixed && field.CurrentValue != field.SolutionValue)
                    {
                        candidates.Add((r, c));
                    }
                }
            }

            if (candidates.Count == 0) return false;

            Random rnd = new Random();
            var chosen = candidates[rnd.Next(candidates.Count)];

            board.LockHintCell(chosen.r, chosen.c);
            RemainingHints--;
            return true;
        }
    }
}