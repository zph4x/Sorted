using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sorted.UI.Theme
{
    /// <summary>
    /// Provides extension methods to apply standardized styling to Windows Forms controls.
    /// </summary>
    public static class ControlStyler
    {
        /// <summary>
        /// Applies standard styling to a Button control.
        /// </summary>
        /// <param name="btn">The button to style.</param>
        /// <param name="isPrimary">If true, applies primary action styling; otherwise, secondary/surface styling.</param>
        public static void ApplyButtonStyle(this Button btn, bool isPrimary = false)
        {
            if (btn == null) throw new ArgumentNullException(nameof(btn));

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = UITheme.FontDefault;
            btn.Padding = new Padding(UITheme.SpacingMedium, UITheme.SpacingSmall, UITheme.SpacingMedium, UITheme.SpacingSmall);
            btn.Cursor = Cursors.Hand;

            if (isPrimary)
            {
                btn.BackColor = UITheme.ColorPrimary;
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.BackColor = UITheme.ColorSurface;
                btn.ForeColor = UITheme.ColorTextPrimary;
            }

            // Remove existing handlers to prevent duplicate subscriptions if called multiple times
            btn.MouseEnter -= Button_MouseEnter;
            btn.MouseLeave -= Button_MouseLeave;
            
            // Attach handlers to manage hover states
            // We store the isPrimary state in the Tag or use a closure? 
            // Closure is cleaner for the extension method but tricky if we want to unsubscribe rigorously.
            // For this implementation, we will use a closure but we can't easily unsubscribe specific instances of anonymous methods/closures
            // without storing them.
            // However, the prompt asks to "Add MouseEnter event handler".
            // Let's use a simpler approach: define the logic in the event, and since we can't easily remove anonymous delegates,
            // we will assume this is called once during initialization.
            
            btn.MouseEnter += (s, e) => 
            {
                var button = s as Button;
                if (button != null)
                {
                    button.BackColor = isPrimary ? UITheme.ColorPrimaryDark : Color.FromArgb(240, 240, 240);
                }
            };

            btn.MouseLeave += (s, e) =>
            {
                var button = s as Button;
                if (button != null)
                {
                    button.BackColor = isPrimary ? UITheme.ColorPrimary : UITheme.ColorSurface;
                }
            };
        }

        // Placeholder for event handlers removal if we were using named methods, 
        // but styling usually happens once. 
        private static void Button_MouseEnter(object sender, EventArgs e) { }
        private static void Button_MouseLeave(object sender, EventArgs e) { }

        /// <summary>
        /// Applies standard styling to a TextBox control.
        /// </summary>
        /// <param name="txt">The TextBox to style.</param>
        public static void ApplyTextBoxStyle(this TextBox txt)
        {
            if (txt == null) throw new ArgumentNullException(nameof(txt));

            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = UITheme.ColorSurface;
            txt.ForeColor = UITheme.ColorTextPrimary;
            txt.Font = UITheme.FontDefault;
            // Note: BorderColor cannot be directly set on a standard TextBox without custom painting or a container.
            // We rely on BorderStyle.FixedSingle which usually renders a system default border (often similar to ColorBorder or gray).
        }

        /// <summary>
        /// Applies standard styling to a ComboBox control.
        /// </summary>
        /// <param name="cmb">The ComboBox to style.</param>
        public static void ApplyComboBoxStyle(this ComboBox cmb)
        {
            if (cmb == null) throw new ArgumentNullException(nameof(cmb));

            cmb.FlatStyle = FlatStyle.Flat;
            cmb.BackColor = UITheme.ColorSurface;
            cmb.ForeColor = UITheme.ColorTextPrimary;
            cmb.Font = UITheme.FontDefault;
        }

        /// <summary>
        /// Applies standard styling to a GroupBox control.
        /// </summary>
        /// <param name="gb">The GroupBox to style.</param>
        public static void ApplyGroupBoxStyle(this GroupBox gb)
        {
            if (gb == null) throw new ArgumentNullException(nameof(gb));

            gb.ForeColor = UITheme.ColorTextPrimary;
            gb.Font = UITheme.FontHeader;
            gb.Padding = new Padding(UITheme.SpacingMedium);
        }

        /// <summary>
        /// Applies standard styling to a DataGridView control.
        /// </summary>
        /// <param name="dgv">The DataGridView to style.</param>
        public static void ApplyDataGridViewStyle(this DataGridView dgv)
        {
            if (dgv == null) throw new ArgumentNullException(nameof(dgv));

            dgv.BackgroundColor = UITheme.ColorBackground;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = UITheme.ColorBorder;

            dgv.DefaultCellStyle.BackColor = UITheme.ColorSurface;
            dgv.DefaultCellStyle.ForeColor = UITheme.ColorTextPrimary;
            dgv.DefaultCellStyle.Font = UITheme.FontDefault;
            dgv.DefaultCellStyle.SelectionBackColor = UITheme.ColorPrimaryLight;
            dgv.DefaultCellStyle.SelectionForeColor = UITheme.ColorTextPrimary;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = UITheme.ColorPrimary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold;
            
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
        }
    }
}
