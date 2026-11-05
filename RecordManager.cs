using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace SudokuApp
{
    public class RecordManager
    {
        private readonly string filePath = "sudoku_records.json";
        private Dictionary<string, List<int>> records = new Dictionary<string, List<int>>()
        {
            { "Łatwy", new List<int>() },
            { "Średni", new List<int>() },
            { "Trudny", new List<int>() }
        };

        public RecordManager()
        {
            LoadRecords();
        }

        public List<int> GetTopRecords(string difficulty)
        {
            if (records.ContainsKey(difficulty))
                return records[difficulty];
            return new List<int>();
        }

        public void AddRecord(string difficulty, int seconds)
        {
            if (!records.ContainsKey(difficulty))
                records[difficulty] = new List<int>();

            records[difficulty].Add(seconds);
            records[difficulty].Sort();

            if (records[difficulty].Count > 5)
                records[difficulty] = records[difficulty].Take(5).ToList();

            SaveRecords();
        }

        private void SaveRecords()
        {
            try
            {
                string json = JsonSerializer.Serialize(records);
                File.WriteAllText(filePath, json);
            }
            catch { }
        }

        private void LoadRecords()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    var data = JsonSerializer.Deserialize<Dictionary<string, List<int>>>(json);
                    if (data != null) records = data;
                }
            }
            catch { }
        }
    }
}
