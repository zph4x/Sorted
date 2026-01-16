using System.Windows.Media;

namespace Sorted.UI.WPF.Theme
{
    /// <summary>
    /// Static color palette for code-behind access, matching UITheme.cs colors.
    /// </summary>
    public static class ColorPalette
    {
        public static Color ColorPrimary { get; } = Color.FromRgb(0, 120, 215);
        public static SolidColorBrush BrushPrimary { get; } = new SolidColorBrush(ColorPrimary);

        public static Color ColorPrimaryDark { get; } = Color.FromRgb(0, 90, 160);
        public static SolidColorBrush BrushPrimaryDark { get; } = new SolidColorBrush(ColorPrimaryDark);

        public static Color ColorPrimaryLight { get; } = Color.FromRgb(173, 216, 230);
        public static SolidColorBrush BrushPrimaryLight { get; } = new SolidColorBrush(ColorPrimaryLight);

        public static Color ColorBackground { get; } = Color.FromRgb(250, 250, 250);
        public static SolidColorBrush BrushBackground { get; } = new SolidColorBrush(ColorBackground);

        public static Color ColorSurface { get; } = Colors.White;
        public static SolidColorBrush BrushSurface { get; } = Brushes.White;

        public static Color ColorBorder { get; } = Color.FromRgb(200, 200, 200);
        public static SolidColorBrush BrushBorder { get; } = new SolidColorBrush(ColorBorder);

        public static Color ColorTextPrimary { get; } = Color.FromRgb(33, 33, 33);
        public static SolidColorBrush BrushTextPrimary { get; } = new SolidColorBrush(ColorTextPrimary);

        public static Color ColorTextSecondary { get; } = Color.FromRgb(117, 117, 117);
        public static SolidColorBrush BrushTextSecondary { get; } = new SolidColorBrush(ColorTextSecondary);

        public static Color ColorSuccess { get; } = Color.FromRgb(76, 175, 80);
        public static SolidColorBrush BrushSuccess { get; } = new SolidColorBrush(ColorSuccess);

        public static Color ColorWarning { get; } = Color.FromRgb(255, 152, 0);
        public static SolidColorBrush BrushWarning { get; } = new SolidColorBrush(ColorWarning);

        public static Color ColorError { get; } = Color.FromRgb(244, 67, 54);
        public static SolidColorBrush BrushError { get; } = new SolidColorBrush(ColorError);

        static ColorPalette()
        {
            // Freeze brushes for performance
            BrushPrimary.Freeze();
            BrushPrimaryDark.Freeze();
            BrushPrimaryLight.Freeze();
            BrushBackground.Freeze();
            BrushBorder.Freeze();
            BrushTextPrimary.Freeze();
            BrushTextSecondary.Freeze();
            BrushSuccess.Freeze();
            BrushWarning.Freeze();
            BrushError.Freeze();
        }
    }
}
