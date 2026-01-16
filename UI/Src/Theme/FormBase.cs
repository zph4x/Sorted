using System.Windows.Forms;
using System.Drawing;

namespace Sorted.UI.Theme
{
    /// <summary>
    /// Abstract base class for all forms in the application.
    /// Enforces consistent styling and layout behavior.
    /// </summary>
    public abstract class FormBase : Form
    {
        protected FormBase()
        {
            // Apply base styling
            BackColor = UITheme.ColorBackground;
            ForeColor = UITheme.ColorTextPrimary;
            Font = UITheme.FontDefault;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            StartPosition = FormStartPosition.CenterParent;

            // Performance and DPI
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.Font;
        }

        protected override void OnLoad(System.EventArgs e)
        {
            base.OnLoad(e);
            if (!DesignMode)
            {
                ApplyTheme();
                SetupLayout();
            }
        }

        /// <summary>
        /// Derived classes should override this to apply specific theme settings 
        /// to their controls (e.g. using ControlStyler).
        /// </summary>
        protected virtual void ApplyTheme()
        {
            // Base implementation can be empty or apply common rules
        }

        /// <summary>
        /// Derived classes should override this to configure layout properties
        /// (margins, padding, docking) that might need dynamic adjustment.
        /// </summary>
        protected virtual void SetupLayout()
        {
            // Base implementation can be empty
        }
    }
}
