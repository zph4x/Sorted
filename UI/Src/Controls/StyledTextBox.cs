using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Sorted.UI.Theme;

namespace Sorted.UI.Controls
{
    public class StyledTextBox : TextBox
    {
        [DllImport("user32.dll")]
        static extern IntPtr GetWindowDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        private Color _currentBorderColor;
        private const int WM_NCPAINT = 0x85;
        private const int WM_PAINT = 0xF;

        public Color BorderColor { get; set; } = UITheme.ColorBorder;
        public Color FocusBorderColor { get; set; } = UITheme.ColorPrimary;

        public StyledTextBox()
        {
            BorderStyle = BorderStyle.FixedSingle;
            Font = UITheme.FontDefault;
            BackColor = UITheme.ColorSurface;
            ForeColor = UITheme.ColorTextPrimary;
            _currentBorderColor = BorderColor;
        }

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            _currentBorderColor = FocusBorderColor;
            RedrawBorder();
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            _currentBorderColor = BorderColor;
            RedrawBorder();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            
            // Trap WM_NCPAINT to repaint the border after the control paints itself
            if (m.Msg == WM_NCPAINT || m.Msg == WM_PAINT)
            {
                RedrawBorder();
            }
        }

        private void RedrawBorder()
        {
            IntPtr hDC = GetWindowDC(this.Handle);
            using (Graphics g = Graphics.FromHdc(hDC))
            {
                using (Pen p = new Pen(_currentBorderColor, 1))
                {
                    // Draw a rectangle over the border area
                    // The border is usually 1-2 pixels wide depending on the system, 
                    // drawing a 1px rect on the very edge usually covers it nicely for FixedSingle.
                    Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
                    g.DrawRectangle(p, rect);
                }
            }
            ReleaseDC(this.Handle, hDC);
        }
    }
}
