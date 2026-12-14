using System.Drawing;
using System.Windows.Forms;

namespace SudokuApp
{
    public class UIControlFactory
    {
        private readonly AppTheme theme;

        public UIControlFactory(AppTheme theme)
        {
            this.theme = theme;
        }

        public Panel CreateBasePanel()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = theme.Bg,
                Visible = false
            };
        }

        public Button CreateButton(string text, int x, int y, int width = 200, int height = 50, bool isSecondary = false)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                Location = new Point(x, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = isSecondary ? theme.Card : theme.Accent,
                ForeColor = isSecondary ? theme.Text : Color.White,
                Font = new Font("Segoe UI", height >= 45 ? 12 : 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public Label CreateLabel(string text, int x, int y, int fontSize, bool isBold = true, bool isMuted = false)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Font = new Font("Segoe UI", fontSize, isBold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = isMuted ? theme.TextMuted : theme.Text,
                AutoSize = true
            };
        }

        public Button CreateGridCell(int x, int y, int size)
        {
            Button btn = new Button
            {
                Size = new Size(size, size),
                Location = new Point(x, y),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = theme.Text,
                BackColor = theme.CellBg,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
