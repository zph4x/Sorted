using System.Windows;
using Sorted.UI.WPF.Theme;

namespace Sorted.UI.WPF.Base
{
    /// <summary>
    /// Base class for all windows in the application.
    /// Provides common functionality and theming support.
    /// </summary>
    public abstract class WindowBase : Window
    {
        protected WindowBase()
        {
            // Default window properties can be set here if needed
            // e.g., using a common icon or startup location
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
            
            // Ensure the correct theme is applied when the window initializes
            // This might eventually look for local resource overrides
            ThemeManager.Instance.ApplyTheme(ThemeManager.Instance.CurrentTheme);
        }
    }
}
