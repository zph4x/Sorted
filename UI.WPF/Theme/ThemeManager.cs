using System;
using System.Windows;
using Sorted.UI.WPF.Mvvm;

namespace Sorted.UI.WPF.Theme
{
    /// <summary>
    /// Manages the application's visual theme.
    /// </summary>
    public class ThemeManager : ObservableObject
    {
        private static ThemeManager? _instance;
        public static ThemeManager Instance => _instance ??= new ThemeManager();

        private AppTheme _currentTheme;
        
        /// <summary>
        /// Gets or sets the current application theme.
        /// </summary>
        public AppTheme CurrentTheme
        {
            get => _currentTheme;
            set
            {
                if (SetProperty(ref _currentTheme, value))
                {
                    ApplyTheme(value);
                }
            }
        }

        private ThemeManager()
        {
            _currentTheme = AppTheme.Light;
        }

        /// <summary>
        /// Applies the specified theme to the application.
        /// </summary>
        public void ApplyTheme(AppTheme theme)
        {
            // TODO: Implement actual resource dictionary swapping in Phase 5.
            // Currently serves as a placeholder for the architecture.
        }
    }
}
