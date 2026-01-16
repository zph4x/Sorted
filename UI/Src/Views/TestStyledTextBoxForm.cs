using System.Windows.Forms;
using Sorted.UI.Controls;
using Sorted.UI.Theme;

namespace Sorted.UI.Views
{
    public class TestStyledTextBoxForm : Form
    {
        public TestStyledTextBoxForm()
        {
            Text = "StyledTextBox Verification";
            Size = new System.Drawing.Size(400, 300);
            BackColor = UITheme.ColorBackground;
            StartPosition = FormStartPosition.CenterScreen;

            var lblInstruction = new Label
            {
                Text = "Click between the text boxes to verify focus border color behavior.",
                AutoSize = true,
                Location = new System.Drawing.Point(20, 20),
                Font = UITheme.FontDefault
            };

            var txt1 = new StyledTextBox
            {
                Location = new System.Drawing.Point(20, 50),
                Width = 200,
            };

            var txt2 = new StyledTextBox
            {
                Location = new System.Drawing.Point(20, 90),
                Width = 200,
                Text = "Another StyledTextBox"
            };

            var txt3 = new StyledTextBox
            {
                Location = new System.Drawing.Point(20, 130),
                Width = 200
            };
            // Removing PlaceholderText for compatibility with .NET Framework 4.5.2

            Controls.Add(lblInstruction);
            Controls.Add(txt1);
            Controls.Add(txt2);
            Controls.Add(txt3);
        }
    }
}
