using System.Drawing;

namespace SudokuApp
{
    public class AppTheme
    {
        public bool IsDarkMode { get; private set; } = true;

        public Color Bg => IsDarkMode ? Color.FromArgb(24, 24, 27) : Color.FromArgb(244, 244, 248);
        public Color Card => IsDarkMode ? Color.FromArgb(39, 39, 42) : Color.FromArgb(228, 228, 235);
        public Color GridBorder => IsDarkMode ? Color.FromArgb(15, 15, 18) : Color.FromArgb(180, 180, 195);
        public Color Accent => Color.FromArgb(99, 102, 241);
        public Color NoteActive => Color.FromArgb(16, 185, 129); // Szmaragdowy dla trybu roboczego
        public Color Text => IsDarkMode ? Color.FromArgb(244, 244, 245) : Color.FromArgb(24, 24, 27);
        public Color TextMuted => IsDarkMode ? Color.FromArgb(161, 161, 170) : Color.FromArgb(100, 100, 115);
        public Color NoteText => IsDarkMode ? Color.FromArgb(52, 211, 153) : Color.FromArgb(5, 150, 105);
        public Color CellBg => IsDarkMode ? Color.FromArgb(27, 27, 31) : Color.White;
        public Color CellFixed => IsDarkMode ? Color.FromArgb(52, 53, 65) : Color.FromArgb(215, 218, 230);
        public Color CellSelected => IsDarkMode ? Color.FromArgb(67, 56, 202) : Color.FromArgb(165, 180, 252);
        public Color CellError => IsDarkMode ? Color.FromArgb(153, 27, 27) : Color.FromArgb(254, 202, 202);

        public void ToggleTheme()
        {
            IsDarkMode = !IsDarkMode;
        }
    }
}
