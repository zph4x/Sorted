using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Sorted.UI.Theme;

namespace Sorted.UI.Controls
{
    public class LoadingIndicator : Control
    {
        private Timer _timer;
        private float _angle;
        private bool _isLoading;

        /// <summary>
        /// Gets or sets a value indicating whether the loading animation is active.
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading != value)
                {
                    if (value) Start();
                    else Stop();
                }
            }
        }

        /// <summary>
        /// Gets or sets the color of the spinner.
        /// </summary>
        public Color SpinnerColor { get; set; } = UITheme.ColorPrimary;

        public LoadingIndicator()
        {
            // Enable double buffering for smooth animation
            SetStyle(ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.OptimizedDoubleBuffer | 
                     ControlStyles.ResizeRedraw | 
                     ControlStyles.UserPaint | 
                     ControlStyles.SupportsTransparentBackColor, true);
            
            DoubleBuffered = true;
            BackColor = Color.Transparent; // Transparent background
            Size = new Size(50, 50); // Default size
            Visible = false; // Hidden by default

            _timer = new Timer();
            _timer.Interval = 50; // Update every 50ms
            _timer.Tick += _timer_Tick;
        }

        private void _timer_Tick(object sender, EventArgs e)
        {
            // Rotate 30 degrees per tick
            _angle = (_angle + 30) % 360;
            Invalidate();
        }

        public void Start()
        {
            if (_isLoading) return;

            _isLoading = true;
            Visible = true;
            _timer.Start();
            Invalidate();
        }

        public void Stop()
        {
            if (!_isLoading) return;

            _isLoading = false;
            Visible = false;
            _timer.Stop();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (_isLoading)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Define pen constraints
                float penWidth = 4f;
                using (var pen = new Pen(SpinnerColor, penWidth))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;

                    // Draw a rotating arc (270 degrees)
                    // Calculate rectangle with padding for pen width
                    float offset = penWidth / 2;
                    var rect = new RectangleF(
                        offset, 
                        offset, 
                        Width - penWidth - 1, 
                        Height - penWidth - 1);

                    e.Graphics.DrawArc(pen, rect, _angle, 270);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_timer != null)
                {
                    _timer.Stop();
                    _timer.Dispose();
                    _timer = null;
                }
            }
            base.Dispose(disposing);
        }
    }
}
