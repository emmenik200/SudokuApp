using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace SudokuApp
{
    public class HighscoreManager
    {
        private readonly string filePath = "sudoku_highscores.json";
        private Dictionary<string, List<int>> highscores = new Dictionary<string, List<int>>()
        {
            { "Łatwy", new List<int>() },
            { "Średni", new List<int>() },
            { "Trudny", new List<int>() }
        };

        public HighscoreManager()
        {
            LoadHighscores();
        }

        public List<int> GetTopHighscores(string difficulty)
        {
            return highscores.ContainsKey(difficulty) ? highscores[difficulty] : new List<int>();
        }

        public void AddHighscore(string difficulty, int seconds)
        {
            if (!highscores.ContainsKey(difficulty))
                highscores[difficulty] = new List<int>();

            highscores[difficulty].Add(seconds);
            highscores[difficulty].Sort();

            if (highscores[difficulty].Count > 5)
                highscores[difficulty] = highscores[difficulty].Take(5).ToList();

            SaveHighscores();
        }

        private void SaveHighscores()
        {
            try
            {
                string json = JsonSerializer.Serialize(highscores);
                File.WriteAllText(filePath, json);
            }
            catch { }
        }

        private void LoadHighscores()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    var data = JsonSerializer.Deserialize<Dictionary<string, List<int>>>(json);
                    if (data != null) highscores = data;
                }
            }
            catch { }
        }
    }
}