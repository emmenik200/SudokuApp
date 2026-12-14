using System;
using System.Drawing;
using System.Windows.Forms;

namespace SudokuApp
{
    public partial class MainForm : Form
    {
        private readonly AppTheme theme = new AppTheme();
        private readonly UIControlFactory uiFactory;
        private readonly GameSession session = new GameSession();
        private readonly HighscoreManager highscoreManager = new HighscoreManager();

        private readonly Button[,] boardButtons = new Button[9, 9];
        private readonly Font normalCellFont = new Font("Segoe UI", 16, FontStyle.Bold);
        private readonly Font noteCellFont = new Font("Consolas", 7.5f, FontStyle.Bold);

        private int selectedRow = -1;
        private int selectedCol = -1;

        private Timer gameTimer = null!;
        private Panel menuPanel = null!;
        private Panel difficultyPanel = null!;
        private Panel gamePanel = null!;
        private Panel recordsPanel = null!;
        private Label timerLabel = null!;
        private Button btnHint = null!;
        private Button btnNoteMode = null!;

        public MainForm()
        {
            uiFactory = new UIControlFactory(theme);

            InitializeWindow();
            RebuildAllPanels();
            SwitchPanel(menuPanel);
        }

        private void InitializeWindow()
        {
            Text = "Sudoku Master";
            Size = new Size(600, 725);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = theme.Bg;

            gameTimer = new Timer { Interval = 1000 };
            gameTimer.Tick += (s, e) =>
            {
                session.TickSecond();
                UpdateStatusLabels();
            };
        }

        private void RebuildAllPanels()
        {
            Controls.Clear();
            BackColor = theme.Bg;

            BuildMenuPanel();
            BuildDifficultyPanel();
            BuildRecordsPanel();
            BuildGamePanel();
        }

        private void BuildMenuPanel()
        {
            menuPanel = uiFactory.CreateBasePanel();

            Label title = uiFactory.CreateLabel("SUDOKU", 190, 75, 36);

            Button btnPlay = uiFactory.CreateButton("GRAJ", 200, 200);
            btnPlay.Click += (s, e) => SwitchPanel(difficultyPanel);

            Button btnRecords = uiFactory.CreateButton("REKORDY", 200, 270);
            btnRecords.Click += (s, e) => { UpdateRecordsView(); SwitchPanel(recordsPanel); };

            string themeText = theme.IsDarkMode ? "Motyw: Ciemny" : "Motyw: Jasny";
            Button btnTheme = uiFactory.CreateButton(themeText, 200, 340, 200, 50, true);
            btnTheme.Click += (s, e) =>
            {
                theme.ToggleTheme();
                RebuildAllPanels();
                SwitchPanel(menuPanel);
            };

            Button btnExit = uiFactory.CreateButton("WYJDŹ", 200, 410, 200, 50, true);
            btnExit.Click += (s, e) => Application.Exit();

            menuPanel.Controls.AddRange(new Control[] { title, btnPlay, btnRecords, btnTheme, btnExit });
            Controls.Add(menuPanel);
        }

        private void BuildDifficultyPanel()
        {
            difficultyPanel = uiFactory.CreateBasePanel();

            Label title = uiFactory.CreateLabel("Wybierz Poziom Trudności", 135, 100, 20);

            Button btnEasy = uiFactory.CreateButton("Łatwy", 200, 200);
            btnEasy.Click += (s, e) => StartGame("Łatwy", 35);

            Button btnMedium = uiFactory.CreateButton("Średni", 200, 270);
            btnMedium.Click += (s, e) => StartGame("Średni", 45);

            Button btnHard = uiFactory.CreateButton("Trudny", 200, 340);
            btnHard.Click += (s, e) => StartGame("Trudny", 55);

            Button btnBack = uiFactory.CreateButton("Powrót", 200, 430, 200, 50, true);
            btnBack.Click += (s, e) => SwitchPanel(menuPanel);

            difficultyPanel.Controls.AddRange(new Control[] { title, btnEasy, btnMedium, btnHard, btnBack });
            Controls.Add(difficultyPanel);
        }

        private void BuildRecordsPanel()
        {
            recordsPanel = uiFactory.CreateBasePanel();
            Controls.Add(recordsPanel);
        }

        private void UpdateRecordsView()
        {
            recordsPanel.Controls.Clear();
            recordsPanel.Controls.Add(uiFactory.CreateLabel("Najlepsze Czasy (TOP 5)", 130, 40, 22));

            string[] diffs = { "Łatwy", "Średni", "Trudny" };
            int xPos = 40;

            foreach (var diff in diffs)
            {
                Panel card = new Panel { Size = new Size(160, 320), Location = new Point(xPos, 120), BackColor = theme.Card };
                Label header = new Label
                {
                    Text = diff,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = theme.Accent,
                    Dock = DockStyle.Top,
                    Height = 40,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                card.Controls.Add(header);

                var times = highscoreManager.GetTopHighscores(diff);
                for (int i = 0; i < 5; i++)
                {
                    string text = (i < times.Count) ? $"{i + 1}. {FormatTime(times[i])}" : $"{i + 1}. --:--";
                    Label lblTime = new Label
                    {
                        Text = text,
                        Font = new Font("Segoe UI", 11, FontStyle.Regular),
                        ForeColor = theme.TextMuted,
                        Location = new Point(10, 50 + (i * 45)),
                        Size = new Size(140, 30),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    card.Controls.Add(lblTime);
                }

                recordsPanel.Controls.Add(card);
                xPos += 180;
            }

            Button btnBack = uiFactory.CreateButton("Powrót", 200, 480, 200, 50, true);
            btnBack.Click += (s, e) => SwitchPanel(menuPanel);
            recordsPanel.Controls.Add(btnBack);
        }

        private void BuildGamePanel()
        {
            gamePanel = uiFactory.CreateBasePanel();

            timerLabel = uiFactory.CreateLabel("Czas: 00:00", 60, 20, 15);
            gamePanel.Controls.Add(timerLabel);

            btnNoteMode = uiFactory.CreateButton("Tryb: Zwykły", 372, 15, 150, 34, true);
            btnNoteMode.Click += (s, e) => ToggleNoteMode();
            gamePanel.Controls.Add(btnNoteMode);

            Panel gridContainer = new Panel
            {
                Size = new Size(462, 462),
                Location = new Point(60, 62),
                BackColor = theme.GridBorder
            };

            int cellSize = 46, gapSize = 3, blockGapSize = 8;
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    int x = c * (cellSize + gapSize) + (c / 3) * blockGapSize + 4;
                    int y = r * (cellSize + gapSize) + (r / 3) * blockGapSize + 4;

                    Button btn = uiFactory.CreateGridCell(x, y, cellSize);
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
                Button numBtn = uiFactory.CreateButton(val.ToString(), 60 + (i - 1) * 46, 538, 40, 40, true);
                numBtn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                numBtn.Click += (s, e) => InputNumber(val);
                gamePanel.Controls.Add(numBtn);
            }

            Button btnClear = uiFactory.CreateButton("Wyczyść", 60, 590, 95, 36, true);
            btnClear.Click += (s, e) => InputNumber(0);

            Button btnUndo = uiFactory.CreateButton("Cofnij", 163, 590, 90, 36, true);
            btnUndo.Click += (s, e) => UndoMove();

            btnHint = uiFactory.CreateButton("Podpowiedź (3)", 261, 590, 145, 36, true);
            btnHint.Click += (s, e) => ApplyHint();

            Button btnMenu = uiFactory.CreateButton("Menu", 414, 590, 108, 36, true);
            btnMenu.Click += (s, e) => { gameTimer.Stop(); SwitchPanel(menuPanel); };

            gamePanel.Controls.AddRange(new Control[] { btnClear, btnUndo, btnHint, btnMenu });
            Controls.Add(gamePanel);
        }

        private void StartGame(string difficulty, int removedCells)
        {
            session.StartNew(difficulty, removedCells);
            selectedRow = -1;
            selectedCol = -1;
            UpdateStatusLabels();
            RefreshBoardUI();
            gameTimer.Start();
            SwitchPanel(gamePanel);
        }

        private void ToggleNoteMode()
        {
            session.ToggleNoteMode();
            UpdateStatusLabels();
        }

        private void SelectCell(int r, int c)
        {
            if (!session.Board.IsEditable(r, c)) return;
            selectedRow = r;
            selectedCol = c;
            HighlightBoard();
        }

        private void InputNumber(int val)
        {
            if (selectedRow == -1 || selectedCol == -1) return;
            if (!session.MakeMove(selectedRow, selectedCol, val)) return;

            // W trybie zwykłym lub przy czyszczeniu zdejmujemy zaznaczenie;
            // w trybie roboczym zostawiamy zaznaczenie, aby wygodnie wpisać kilka cyferek naraz
            if (!session.IsNoteMode || val == 0)
            {
                selectedRow = -1;
                selectedCol = -1;
            }

            RefreshBoardUI();
            CheckEndGame();
        }

        private void UndoMove()
        {
            if (session.UndoLastMove())
            {
                selectedRow = -1;
                selectedCol = -1;
                RefreshBoardUI();
            }
        }

        private void ApplyHint()
        {
            if (session.UseHint())
            {
                selectedRow = -1;
                selectedCol = -1;
                UpdateStatusLabels();
                RefreshBoardUI();
                CheckEndGame();
            }
        }

        private void CheckEndGame()
        {
            if (session.CheckVictory())
            {
                gameTimer.Stop();
                highscoreManager.AddHighscore(session.Difficulty, session.SecondsElapsed);
                MessageBox.Show($"Gratulacje! Rozwiązałeś Sudoku w czasie: {FormatTime(session.SecondsElapsed)}",
                                "Wygrana!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SwitchPanel(menuPanel);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (gamePanel.Visible)
            {
                if (keyData == Keys.N)
                {
                    ToggleNoteMode();
                    return true;
                }
                if (keyData == (Keys.Control | Keys.Z))
                {
                    UndoMove();
                    return true;
                }
                if (selectedRow != -1 && selectedCol != -1)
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
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void RefreshBoardUI()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    Field field = session.Board[r, c];
                    Button cellBtn = boardButtons[r, c];

                    if (field.IsFixed)
                    {
                        cellBtn.Font = normalCellFont;
                        cellBtn.Text = field.CurrentValue.ToString();
                        cellBtn.BackColor = theme.CellFixed;
                        cellBtn.ForeColor = theme.Text;
                    }
                    else if (!field.IsEmpty)
                    {
                        cellBtn.Font = normalCellFont;
                        cellBtn.Text = field.CurrentValue.ToString();
                        cellBtn.BackColor = theme.CellBg;
                        cellBtn.ForeColor = theme.Accent;
                    }
                    else if (field.Notes.Count > 0)
                    {
                        cellBtn.Font = noteCellFont;
                        cellBtn.Text = field.FormatNotes();
                        cellBtn.BackColor = theme.CellBg;
                        cellBtn.ForeColor = theme.NoteText;
                    }
                    else
                    {
                        cellBtn.Font = normalCellFont;
                        cellBtn.Text = "";
                        cellBtn.BackColor = theme.CellBg;
                        cellBtn.ForeColor = theme.Accent;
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
                    Field field = session.Board[r, c];

                    if (!field.IsFixed)
                        boardButtons[r, c].BackColor = theme.CellBg;

                    if (!field.IsEmpty && !field.IsFixed && session.Validator.HasConflict(session.Board, r, c, field.CurrentValue))
                    {
                        boardButtons[r, c].BackColor = theme.CellError;
                    }
                }
            }

            if (selectedRow != -1 && selectedCol != -1)
            {
                boardButtons[selectedRow, selectedCol].BackColor = theme.CellSelected;
            }
        }

        private void UpdateStatusLabels()
        {
            timerLabel.Text = $"Czas: {FormatTime(session.SecondsElapsed)}  |  {session.Difficulty}";
            btnHint.Text = $"Podpowiedź ({session.Hints.RemainingHints})";
            btnHint.Enabled = session.Hints.RemainingHints > 0;

            if (session.IsNoteMode)
            {
                btnNoteMode.Text = "Tryb: Roboczy";
                btnNoteMode.BackColor = theme.NoteActive;
                btnNoteMode.ForeColor = Color.White;
            }
            else
            {
                btnNoteMode.Text = "Tryb: Zwykły";
                btnNoteMode.BackColor = theme.Card;
                btnNoteMode.ForeColor = theme.Text;
            }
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
            return TimeSpan.FromSeconds(seconds).ToString(@"mm\:ss");
        }
    }
}
