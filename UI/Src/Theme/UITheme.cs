using System.Drawing;

namespace Sorted.UI.Theme
{
    /// <summary>
    /// Centralized design system definitions for the Sorted application.
    /// Provides consistent colors, fonts, spacing, and border settings.
    /// </summary>
    public static class UITheme
    {
        #region Color Palette

        /// <summary>
        /// Primary accent color (Blue).
        /// </summary>
        public static readonly Color ColorPrimary = Color.FromArgb(0, 120, 215);

        /// <summary>
        /// Darker shade of primary color for hover states.
        /// </summary>
        public static readonly Color ColorPrimaryDark = Color.FromArgb(0, 90, 160);

        /// <summary>
        /// Lighter shade of primary color for selection backgrounds.
        /// </summary>
        public static readonly Color ColorPrimaryLight = Color.FromArgb(173, 216, 230);

        /// <summary>
        /// Main background color for forms.
        /// </summary>
        public static readonly Color ColorBackground = Color.FromArgb(250, 250, 250);

        /// <summary>
        /// Surface color for panels, inputs, and cards.
        /// </summary>
        public static readonly Color ColorSurface = Color.White;

        /// <summary>
        /// Standard border color for controls.
        /// </summary>
        public static readonly Color ColorBorder = Color.FromArgb(200, 200, 200);

        /// <summary>
        /// Primary text color (Dark Gray).
        /// </summary>
        public static readonly Color ColorTextPrimary = Color.FromArgb(33, 33, 33);

        /// <summary>
        /// Secondary text color (Medium Gray).
        /// </summary>
        public static readonly Color ColorTextSecondary = Color.FromArgb(117, 117, 117);

        /// <summary>
        /// Color for success states (Green).
        /// </summary>
        public static readonly Color ColorSuccess = Color.FromArgb(76, 175, 80);

        /// <summary>
        /// Color for warning states (Orange).
        /// </summary>
        public static readonly Color ColorWarning = Color.FromArgb(255, 152, 0);

        /// <summary>
        /// Color for error states (Red).
        /// </summary>
        public static readonly Color ColorError = Color.FromArgb(244, 67, 54);

        #endregion

        #region Fonts

        /// <summary>
        /// Default font for standard text (Segoe UI, 9pt).
        /// </summary>
        public static readonly Font FontDefault = new Font("Segoe UI", 9F, FontStyle.Regular);

        /// <summary>
        /// Bold font for emphasis (Segoe UI, 9pt, Bold).
        /// </summary>
        public static readonly Font FontBold = new Font("Segoe UI", 9F, FontStyle.Bold);

        /// <summary>
        /// Header font for titles (Segoe UI, 11pt, Bold).
        /// </summary>
        public static readonly Font FontHeader = new Font("Segoe UI", 11F, FontStyle.Bold);

        /// <summary>
        /// Small font for less important text (Segoe UI, 8.25pt).
        /// </summary>
        public static readonly Font FontSmall = new Font("Segoe UI", 8.25F, FontStyle.Regular);

        #endregion

        #region Spacing & Layout

        /// <summary>
        /// Small spacing unit (4px).
        /// </summary>
        public static readonly int SpacingSmall = 4;

        /// <summary>
        /// Medium spacing unit (8px).
        /// </summary>
        public static readonly int SpacingMedium = 8;

        /// <summary>
        /// Large spacing unit (16px).
        /// </summary>
        public static readonly int SpacingLarge = 16;

        /// <summary>
        /// Extra large spacing unit (24px).
        /// </summary>
        public static readonly int SpacingXLarge = 24;

        /// <summary>
        /// Standard border radius (3px).
        /// </summary>
        public static readonly int BorderRadius = 3;

        #endregion
    }
}
