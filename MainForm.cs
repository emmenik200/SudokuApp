using System;
using System.Drawing;
using System.Windows.Forms;

namespace SudokuApp
{
    public partial class MainForm : Form
    {
        public static class Theme
        {
            public static readonly Color Bg = Color.FromArgb(24, 24, 27);
            public static readonly Color Card = Color.FromArgb(39, 39, 42);
            public static readonly Color Accent = Color.FromArgb(99, 102, 241);
            public static readonly Color Text = Color.FromArgb(244, 244, 245);
            public static readonly Color TextMuted = Color.FromArgb(161, 161, 170);
            public static readonly Color CellBg = Color.FromArgb(27, 27, 31);
            public static readonly Color CellFixed = Color.FromArgb(52, 53, 65);
            public static readonly Color CellSelected = Color.FromArgb(67, 56, 202);
            public static readonly Color CellError = Color.FromArgb(153, 27, 27);
        }

        private readonly SudokuBoard board;
        private readonly RecordManager recordManager;

        private Button[,] boardButtons = new Button[9, 9];
        private int selectedRow = -1;
        private int selectedCol = -1;
        private string currentDifficulty = "Łatwy";

        private Timer? gameTimer;
        private int secondsElapsed;

        private Panel? menuPanel;
        private Panel? difficultyPanel;
        private Panel? gamePanel;
        private Panel? recordsPanel;
        private Label? timerLabel;

        public MainForm()
        {
            board = new SudokuBoard();
            recordManager = new RecordManager();

            InitializeWindow();
            BuildMenuPanel();
            BuildDifficultyPanel();
            BuildRecordsPanel();
            BuildGamePanel();

            SwitchPanel(menuPanel);
        }

        private void InitializeWindow()
        {
            this.Text = "Sudoku Master";
            this.Size = new Size(600, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Theme.Bg;

            gameTimer = new Timer { Interval = 1000 };
            gameTimer.Tick += GameTimer_Tick;
        }

        private void BuildMenuPanel()
        {
            menuPanel = CreateBasePanel();

            Label title = new Label
            {
                Text = "SUDOKU",
                Font = new Font("Segoe UI", 36, FontStyle.Bold),
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(190, 80)
            };

            Button btnPlay = CreateButton("GRAJ", 200, 220);
            btnPlay.Click += (s, e) => SwitchPanel(difficultyPanel);

            Button btnRecords = CreateButton("REKORDY", 200, 290);
            btnRecords.Click += (s, e) => { UpdateRecordsView(); SwitchPanel(recordsPanel); };

            Button btnExit = CreateButton("WYJDŹ", 200, 360);
            btnExit.Click += (s, e) => Application.Exit();

            menuPanel.Controls.Add(title);
            menuPanel.Controls.Add(btnPlay);
            menuPanel.Controls.Add(btnRecords);
            menuPanel.Controls.Add(btnExit);

            this.Controls.Add(menuPanel);
        }

        private void BuildDifficultyPanel()
        {
            difficultyPanel = CreateBasePanel();

            Label title = new Label
            {
                Text = "Wybierz Poziom Trudności",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(135, 100)
            };

            Button btnEasy = CreateButton("Łatwy", 200, 200);
            btnEasy.Click += (s, e) => StartGame("Łatwy", 35);

            Button btnMedium = CreateButton("Średni", 200, 270);
            btnMedium.Click += (s, e) => StartGame("Średni", 45);

            Button btnHard = CreateButton("Trudny", 200, 340);
            btnHard.Click += (s, e) => StartGame("Trudny", 55);

            Button btnBack = CreateButton("Powrót", 200, 430, Theme.Card);
            btnBack.Click += (s, e) => SwitchPanel(menuPanel);

            difficultyPanel.Controls.Add(title);
            difficultyPanel.Controls.Add(btnEasy);
            difficultyPanel.Controls.Add(btnMedium);
            difficultyPanel.Controls.Add(btnHard);
            difficultyPanel.Controls.Add(btnBack);

            this.Controls.Add(difficultyPanel);
        }

        private void BuildRecordsPanel()
        {
            recordsPanel = CreateBasePanel();
            this.Controls.Add(recordsPanel);
        }

        private void UpdateRecordsView()
        {
            recordsPanel.Controls.Clear();

            Label title = new Label
            {
                Text = "Najlepsze Czasy (TOP 5)",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(130, 40)
            };
            recordsPanel.Controls.Add(title);

            string[] diffs = { "Łatwy", "Średni", "Trudny" };
            int xPos = 40;

            foreach (var diff in diffs)
            {
                Panel card = new Panel
                {
                    Size = new Size(160, 320),
                    Location = new Point(xPos, 120),
                    BackColor = Theme.Card
                };

                Label header = new Label
                {
                    Text = diff,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = Theme.Accent,
                    Dock = DockStyle.Top,
                    Height = 40,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                card.Controls.Add(header);

                var times = recordManager.GetTopRecords(diff);
                for (int i = 0; i < 5; i++)
                {
                    string text = (i < times.Count) ? $"{i + 1}. {FormatTime(times[i])}" : $"{i + 1}. --:--";
                    Label lblTime = new Label
                    {
                        Text = text,
                        Font = new Font("Segoe UI", 11, FontStyle.Regular),
                        ForeColor = Theme.TextMuted,
                        Location = new Point(10, 50 + (i * 45)),
                        Size = new Size(140, 30),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    card.Controls.Add(lblTime);
                }

                recordsPanel.Controls.Add(card);
                xPos += 180;
            }

            Button btnBack = CreateButton("Powrót", 200, 480, Theme.Card);
            btnBack.Click += (s, e) => SwitchPanel(menuPanel);
            recordsPanel.Controls.Add(btnBack);
        }

        private void BuildGamePanel()
        {
            gamePanel = CreateBasePanel();

            timerLabel = new Label
            {
                Text = "Czas: 00:00",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Theme.Text,
                Location = new Point(40, 20),
                AutoSize = true
            };
            gamePanel.Controls.Add(timerLabel);

            Panel gridContainer = new Panel
            {
                Size = new Size(462, 462),
                Location = new Point(60, 65),
                BackColor = Color.FromArgb(15, 15, 18)
            };

            int cellSize = 46;
            int gapSize = 3;
            int blockGapSize = 8;

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    int x = c * (cellSize + gapSize) + (c / 3) * blockGapSize + 4;
                    int y = r * (cellSize + gapSize) + (r / 3) * blockGapSize + 4;

                    Button btn = new Button
                    {
                        Size = new Size(cellSize, cellSize),
                        Location = new Point(x, y),
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 16, FontStyle.Bold),
                        ForeColor = Theme.Text,
                        BackColor = Theme.CellBg,
                        Margin = new Padding(0)
                    };
                    btn.FlatAppearance.BorderSize = 0;

                    int row = r, col = c;
                    btn.Click += (s, e) => SelectCell(row, col);
                    boardButtons[r, c] = btn;
                    gridContainer.Controls.Add(btn);
                }
            }
            gamePanel.Controls.Add(gridContainer);

            for (int i = 1; i <= 9; i++)
            {
                int val = i;
                Button numBtn = new Button
                {
                    Text = val.ToString(),
                    Size = new Size(40, 40),
                    Location = new Point(60 + (i - 1) * 46, 540),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Theme.Card,
                    ForeColor = Theme.Text,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold)
                };
                numBtn.FlatAppearance.BorderSize = 0;
                numBtn.Click += (s, e) => InputNumber(val);
                gamePanel.Controls.Add(numBtn);
            }

            Button btnClear = CreateButton("Wyczyść", 60, 590, Theme.Card);
            btnClear.Size = new Size(100, 35);
            btnClear.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClear.Click += (s, e) => InputNumber(0);

            Button btnMenu = CreateButton("Menu", 350, 590, Theme.Card);
            btnMenu.Size = new Size(170, 35);
            btnMenu.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnMenu.Click += (s, e) => { gameTimer.Stop(); SwitchPanel(menuPanel); };

            gamePanel.Controls.Add(btnClear);
            gamePanel.Controls.Add(btnMenu);

            this.Controls.Add(gamePanel);
        }

        private void StartGame(string difficulty, int removedCells)
        {
            currentDifficulty = difficulty;
            board.Generate(removedCells);
            secondsElapsed = 0;
            timerLabel.Text = "Czas: 00:00";
            selectedRow = -1;
            selectedCol = -1;
            gameTimer.Start();
            RefreshBoardUI();
            SwitchPanel(gamePanel);
        }

        private void SelectCell(int r, int c)
        {
            // Brak możliwości kliknięcia i niebieskiego podświetlenia dla pól początkowych
            if (board.Initial[r, c] != 0) return;

            selectedRow = r;
            selectedCol = c;
            HighlightBoard();
        }

        private void InputNumber(int val)
        {
            if (selectedRow == -1 || selectedCol == -1) return;
            if (!board.SetCell(selectedRow, selectedCol, val)) return;

            // Po wpisaniu cyfry zdejmujemy zaznaczenie (niebieskie tło od razu znika)
            selectedRow = -1;
            selectedCol = -1;

            RefreshBoardUI();

            if (board.IsSolved())
            {
                gameTimer.Stop();
                recordManager.AddRecord(currentDifficulty, secondsElapsed);

                MessageBox.Show($"Gratulacje! Rozwiązałeś Sudoku w czasie: {FormatTime(secondsElapsed)}",
                                "Wygrana!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SwitchPanel(menuPanel);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (gamePanel.Visible && selectedRow != -1 && selectedCol != -1)
            {
                if (keyData >= Keys.D1 && keyData <= Keys.D9)
                {
                    InputNumber((int)keyData - (int)Keys.D1 + 1);
                    return true;
                }
                if (keyData >= Keys.NumPad1 && keyData <= Keys.NumPad9)
                {
                    InputNumber((int)keyData - (int)Keys.NumPad1 + 1);
                    return true;
                }
                if (keyData == Keys.Back || keyData == Keys.Delete)
                {
                    InputNumber(0);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void RefreshBoardUI()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    int val = board.Current[r, c];
                    boardButtons[r, c].Text = val == 0 ? "" : val.ToString();

                    if (board.Initial[r, c] != 0)
                    {
                        boardButtons[r, c].BackColor = Theme.CellFixed;
                        boardButtons[r, c].ForeColor = Theme.Text;
                    }
                    else
                    {
                        boardButtons[r, c].BackColor = Theme.CellBg;
                        boardButtons[r, c].ForeColor = Theme.Accent;
                    }
                }
            }
            HighlightBoard();
        }

        private void HighlightBoard()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (board.Initial[r, c] == 0)
                        boardButtons[r, c].BackColor = Theme.CellBg;

                    int val = board.Current[r, c];

                    // Błąd wyświetla się tylko w przypadku konfliktu z inną cyfrą na planszy
                    if (val != 0 && board.Initial[r, c] == 0 && HasConflict(r, c, val))
                    {
                        boardButtons[r, c].BackColor = Theme.CellError;
                    }
                }
            }

            if (selectedRow != -1 && selectedCol != -1)
            {
                boardButtons[selectedRow, selectedCol].BackColor = Theme.CellSelected;
            }
        }

        private bool HasConflict(int row, int col, int val)
        {
            for (int i = 0; i < 9; i++)
            {
                if (i != col && board.Current[row, i] == val) return true;
                if (i != row && board.Current[i, col] == val) return true;
            }

            int startRow = (row / 3) * 3;
            int startCol = (col / 3) * 3;
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    int currR = startRow + r;
                    int currC = startCol + c;
                    if ((currR != row || currC != col) && board.Current[currR, currC] == val)
                        return true;
                }
            }

            return false;
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            secondsElapsed++;
            timerLabel.Text = $"Czas: {FormatTime(secondsElapsed)}";
        }

        private Panel CreateBasePanel()
        {
            return new Panel { Dock = DockStyle.Fill, BackColor = Theme.Bg, Visible = false };
        }

        private Button CreateButton(string text, int x, int y, Color? bg = null)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(200, 50),
                Location = new Point(x, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg ?? Theme.Accent,
                ForeColor = Theme.Text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void SwitchPanel(Panel target)
        {
            menuPanel.Visible = false;
            difficultyPanel.Visible = false;
            recordsPanel.Visible = false;
            gamePanel.Visible = false;

            target.Visible = true;
        }

        private string FormatTime(int seconds)
        {
            TimeSpan t = TimeSpan.FromSeconds(seconds);
            return t.ToString(@"mm\:ss");
        }
    }
}