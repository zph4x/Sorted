using System;
using System.Drawing;
using System.Windows.Forms;
using Sorted.UI.Controls;
using Sorted.UI.Theme;

namespace Sorted.UI.Views
{
    public class TestStyledButtonForm : Form
    {
        private StyledButton btnPrimary;
        private StyledButton btnSecondary;

        public TestStyledButtonForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "StyledButton Validation";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UITheme.ColorBackground;
            this.ForeColor = UITheme.ColorTextPrimary;

            // Primary Button
            btnPrimary = new StyledButton();
            btnPrimary.Text = "Primary Button";
            btnPrimary.IsPrimary = true;
            btnPrimary.Location = new Point(50, 50);
            btnPrimary.Size = new Size(150, 40);
            btnPrimary.Click += (s, e) => MessageBox.Show("Primary Button Clicked!", "Validation");

            // Secondary Button
            btnSecondary = new StyledButton();
            btnSecondary.Text = "Secondary Button";
            btnSecondary.IsPrimary = false;
            btnSecondary.Location = new Point(50, 120);
            btnSecondary.Size = new Size(150, 40);
            btnSecondary.Click += (s, e) => MessageBox.Show("Secondary Button Clicked!", "Validation");

            // Add controls
            this.Controls.Add(btnPrimary);
            this.Controls.Add(btnSecondary);
        }
        

    }
}
