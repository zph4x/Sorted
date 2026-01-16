using System.Windows.Forms;
using System.Drawing;

namespace Sorted.UI.Theme
{
    /// <summary>
    /// Test form to validate FormBase inheritance and styling.
    /// </summary>
    public class TestForm : FormBase
    {
        public TestForm()
        {
            Text = "Theme Test Form";
            Size = new Size(400, 300);
            
            // Add some controls to verify default inheritance
            var lbl = new Label
            {
                Text = "This form inherits from FormBase",
                AutoSize = true,
                Location = new Point(20, 20)
            };
            Controls.Add(lbl);
        }

        protected override void ApplyTheme()
        {
            base.ApplyTheme();
            // Additional specific theming verification could go here
        }
    }
}
