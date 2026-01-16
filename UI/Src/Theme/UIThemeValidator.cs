using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sorted.UI.Theme
{
    /// <summary>
    /// Form used to validate and visualize the application theme and control styling.
    /// </summary>
    public class UIThemeValidator : Form
    {
        public UIThemeValidator()
        {
            this.Text = "UI Theme Validator";
            this.Size = new Size(650, 600);
            this.BackColor = UITheme.ColorBackground;
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeControls();
        }

        private void InitializeControls()
        {
            var pnlMain = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };
            this.Controls.Add(pnlMain);

            // Title
            var lblTitle = new Label 
            { 
                Text = "UI Theme Validation", 
                Font = UITheme.FontHeader, 
                ForeColor = UITheme.ColorTextPrimary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 20)
            };
            pnlMain.Controls.Add(lblTitle);

            // 1. Buttons
            pnlMain.Controls.Add(CreateLabel("Buttons:"));
            var pnlButtons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            
            var btnPrimary = new Button { Text = "Primary Action", AutoSize = true };
            btnPrimary.ApplyButtonStyle(isPrimary: true);
            pnlButtons.Controls.Add(btnPrimary);

            var btnSecondary = new Button { Text = "Secondary Action", AutoSize = true };
            btnSecondary.ApplyButtonStyle(isPrimary: false);
            pnlButtons.Controls.Add(btnSecondary);

            pnlMain.Controls.Add(pnlButtons);
            AddSpacer(pnlMain);

            // 2. inputs
            pnlMain.Controls.Add(CreateLabel("Inputs:"));
            
            var txt = new TextBox { Text = "Standard TextBox", Width = 250 };
            txt.ApplyTextBoxStyle();
            pnlMain.Controls.Add(txt);

            var cmb = new ComboBox { Width = 250 };
            cmb.Items.AddRange(new object[] { "Option 1", "Option 2", "Option 3" });
            cmb.SelectedIndex = 0;
            cmb.ApplyComboBoxStyle();
            pnlMain.Controls.Add(cmb); // ComboBox margin might need adjustment in FlowLayout
            
            AddSpacer(pnlMain);

            // 3. Containers
            pnlMain.Controls.Add(CreateLabel("Containers:"));
            var gb = new GroupBox { Text = "Group Box Header", Size = new Size(400, 100) };
            gb.ApplyGroupBoxStyle();
            
            var lblInside = new Label 
            { 
                Text = "This is content inside a styled GroupBox.\nThe font matches the header style.", 
                Location = new Point(15, 30), 
                AutoSize = true,
                Font = UITheme.FontDefault
            };
            gb.Controls.Add(lblInside);
            pnlMain.Controls.Add(gb);
            
            AddSpacer(pnlMain);

            // 4. Data Grid
            pnlMain.Controls.Add(CreateLabel("Data Grid:"));
            var dgv = new DataGridView { Size = new Size(550, 180) };
            dgv.Columns.Add("ID", "ID");
            dgv.Columns.Add("Name", "Name");
            dgv.Columns.Add("Status", "Status");
            
            dgv.Rows.Add("001", "Item Alpha", "Active");
            dgv.Rows.Add("002", "Item Beta", "Pending");
            dgv.Rows.Add("003", "Item Gamma", "Closed");
            dgv.Rows.Add("004", "Item Delta", "Active");
            
            dgv.ApplyDataGridViewStyle();
            pnlMain.Controls.Add(dgv);
        }

        private Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = UITheme.FontBold,
                ForeColor = UITheme.ColorTextSecondary,
                AutoSize = true,
                Margin = new Padding(0, 10, 0, 5)
            };
        }

        private void AddSpacer(Control container)
        {
            var spacer = new Panel { Height = 15, Width = 1 };
            container.Controls.Add(spacer);
        }
    }
}
