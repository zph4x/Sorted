using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Sorted.UI.Theme;

namespace Sorted.UI.Controls
{
    /// <summary>
    /// A custom button control that implements the application's design system.
    /// Supports primary/secondary styling, hover effects, and rounded corners.
    /// </summary>
    public class StyledButton : Button
    {
        #region Private Fields

        private bool _isPrimary;
        private Color _hoverColor;
        private Color _pressedColor;
        private Color _originalBackColor;

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets or sets a value indicating whether this button uses the primary color scheme.
        /// </summary>
        public bool IsPrimary
        {
            get { return _isPrimary; }
            set
            {
                _isPrimary = value;
                ApplyDefaultStyles();
            }
        }

        /// <summary>
        /// Gets or sets the background color when the mouse hovers over the button.
        /// </summary>
        public Color HoverColor
        {
            get { return _hoverColor; }
            set { _hoverColor = value; }
        }

        /// <summary>
        /// Gets or sets the background color when the button is pressed.
        /// </summary>
        public Color PressedColor
        {
            get { return _pressedColor; }
            set { _pressedColor = value; }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="StyledButton"/> class.
        /// </summary>
        public StyledButton()
        {
            // Set base properties for flat appearance
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.UseVisualStyleBackColor = false;
            this.Cursor = Cursors.Hand;
            this.Size = new Size(100, 32); // Default size

            // Initialize with default secondary style
            IsPrimary = false; 
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Applies the default colors and fonts based on the IsPrimary property.
        /// </summary>
        private void ApplyDefaultStyles()
        {
            this.Font = UITheme.FontDefault;

            if (_isPrimary)
            {
                this.BackColor = UITheme.ColorPrimary;
                this.ForeColor = Color.White;
                _hoverColor = UITheme.ColorPrimaryDark;
                _pressedColor = UITheme.ColorPrimary; 
            }
            else
            {
                this.BackColor = UITheme.ColorSurface;
                this.ForeColor = UITheme.ColorTextPrimary;
                _hoverColor = Color.FromArgb(240, 240, 240);
                _pressedColor = Color.FromArgb(225, 225, 225);
            }

            _originalBackColor = this.BackColor;
            Invalidate();
        }

        /// <summary>
        /// Creates a rounded rectangle path.
        /// </summary>
        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 275, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        #endregion

        #region Protected Overrides

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Clear background with parent's color to handle rounded corners transparency
            Color parentColor = this.Parent?.BackColor ?? UITheme.ColorBackground;
            using (SolidBrush parentBrush = new SolidBrush(parentColor))
            {
                g.FillRectangle(parentBrush, this.ClientRectangle);
            }

            // Define the rectangle for the button shape (adjust for drawing)
            Rectangle rect = this.ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;

            using (GraphicsPath path = GetRoundedPath(rect, UITheme.BorderRadius))
            using (SolidBrush brush = new SolidBrush(this.BackColor)) 
            {
                g.FillPath(brush, path);
            }

            // Draw Text centered
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            TextRenderer.DrawText(g, this.Text, this.Font, this.ClientRectangle, this.ForeColor, flags);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.BackColor = _hoverColor;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.BackColor = _originalBackColor;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            this.BackColor = _pressedColor;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            
            // If mouse is still within the button, revert to hover color
            if (this.ClientRectangle.Contains(mevent.Location))
            {
                this.BackColor = _hoverColor;
            }
            else
            {
                this.BackColor = _originalBackColor;
            }
            Invalidate();
        }

        #endregion
    }
}
