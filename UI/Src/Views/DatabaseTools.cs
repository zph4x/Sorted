using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Threading.Tasks;
using Sorted.Core.Interfaces;
using Sorted.Application.Services;
using Sorted.UI.Theme;
using Sorted.UI.Helpers;

namespace Sorted.UI.Views
{
    public class DatabaseTools : FormBase
    {
        private IEnumerable<IItem> _items;
        private ComboBox cmbTask;
        private ProgressBar progressBar;
        private Button btnGenerate;
        private Label lblStatus;
        private CancellationTokenSource _cts;
        private Label lblTask;
        private SqlGenerator _sqlGenerator;
        private ToolTip toolTip;

        public DatabaseTools(IEnumerable<IItem> items)
        {
            _items = items;
            _sqlGenerator = new SqlGenerator();
            InitializeComponent();
            SetupAccessibility();
        }

        private void SetupAccessibility()
        {
            cmbTask.AccessibleName = "Task Selector";
            cmbTask.AccessibleDescription = "Select a database tool task to run";

            btnGenerate.AccessibleName = "Generate Button";
            btnGenerate.AccessibleDescription = "Start or Cancel the selected task";

            // lblStatus acts as our status bar here
            lblStatus.AccessibleName = "Status Message";
            progressBar.AccessibleName = "Progress Indicator";

            // Tab Order
            int tabIndex = 0;
            cmbTask.TabIndex = tabIndex++;
            btnGenerate.TabIndex = tabIndex++;
            // Labels and ProgressBar usually not focusable via Tab, but ProgressBar might be?
            // ProgressBar is not interactive usually.
        }

        private void InitializeComponent()
        {
            this.cmbTask = new System.Windows.Forms.ComboBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblTask = new System.Windows.Forms.Label();
            this.toolTip = new System.Windows.Forms.ToolTip();
            var mainLayout = new System.Windows.Forms.TableLayoutPanel();

            this.SuspendLayout();

            // 
            // Form Settings
            // 
            this.ClientSize = new System.Drawing.Size(500, 200);
            this.Padding = new System.Windows.Forms.Padding(UITheme.SpacingLarge);
            this.Text = "Database Tools";
            // FormBase sets StartPosition and FormBorderStyle, but we can override if needed.
            // Keeping FormBase defaults effectively.

            // 
            // Main Layout
            // 
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.ColumnCount = 2;
            mainLayout.RowCount = 4;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            
            // Row 0: Task Label + Combo
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            // Row 1: ProgressBar
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            // Row 2: Status Label
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            // Row 3: Button
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            
            // 
            // lblTask
            // 
            this.lblTask.Text = "Task:";
            this.lblTask.AutoSize = true;
            this.lblTask.Anchor = AnchorStyles.Left;
            this.lblTask.Margin = new Padding(0, 0, UITheme.SpacingMedium, UITheme.SpacingMedium);
            
            // 
            // cmbTask
            // 
            this.cmbTask.Items.AddRange(new object[] {
            "Sort To DB (GoodsInfoList)",
            "Price To DB (ItemPrice)",
            "Update Price",
            "Update Visibility",
            "Coordi To Lua"});
            this.cmbTask.Location = new System.Drawing.Point(0, 0); // Location managed by layout
            this.cmbTask.Name = "cmbTask";
            this.cmbTask.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTask.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.cmbTask.Margin = new Padding(0, 0, 0, UITheme.SpacingMedium);
            ControlStyler.ApplyComboBoxStyle(this.cmbTask);

            // 
            // progressBar
            // 
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(100, 23); // Size managed by layout
            this.progressBar.Style = ProgressBarStyle.Continuous;
            this.progressBar.Dock = DockStyle.Top;
            this.progressBar.Margin = new Padding(0, 0, 0, UITheme.SpacingMedium);

            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Ready";
            this.lblStatus.AutoSize = true;
            this.lblStatus.Anchor = AnchorStyles.Left;
            this.lblStatus.ForeColor = UITheme.ColorTextSecondary;
            this.lblStatus.Font = UITheme.FontSmall;
            this.lblStatus.Margin = new Padding(0);

            // 
            // btnGenerate
            // 
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.AutoSize = true;
            this.btnGenerate.Anchor = AnchorStyles.Right;
            this.btnGenerate.Click += new System.EventHandler(this.BtnGenerate_Click);
            ControlStyler.ApplyButtonStyle(this.btnGenerate, true);

            // 
            // Add Controls to Layout
            // 
            mainLayout.Controls.Add(this.lblTask, 0, 0);
            mainLayout.Controls.Add(this.cmbTask, 1, 0);
            
            mainLayout.Controls.Add(this.progressBar, 0, 1);
            mainLayout.SetColumnSpan(this.progressBar, 2);
            
            mainLayout.Controls.Add(this.lblStatus, 0, 2);
            mainLayout.SetColumnSpan(this.lblStatus, 2);

            mainLayout.Controls.Add(this.btnGenerate, 0, 3);
            mainLayout.SetColumnSpan(this.btnGenerate, 2);

            this.Controls.Add(mainLayout);
            
            this.ResumeLayout(false);

            // ToolTips
            this.toolTip.IsBalloon = true;
            this.toolTip.ToolTipTitle = "Help";
            this.toolTip.SetToolTip(cmbTask, "Select the database tool to run");
            this.toolTip.SetToolTip(btnGenerate, "Start sql generation using selected task");
        }

        protected override void ApplyTheme()
        {
            base.ApplyTheme();
            ControlStyler.ApplyComboBoxStyle(cmbTask);
            ControlStyler.ApplyButtonStyle(btnGenerate, true);
            
            if (lblStatus != null)
            {
                lblStatus.ForeColor = UITheme.ColorTextSecondary;
                lblStatus.Font = UITheme.FontSmall;
            }
        }

        private async void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (_items == null)
            {
                MessageBoxHelper.ShowError("No items loaded.");
                return;
            }

            if (btnGenerate.Text == "Cancel")
            {
                _cts?.Cancel();
                return;
            }

            btnGenerate.Text = "Cancel";
            cmbTask.Enabled = false;
            progressBar.Value = 0;
            _cts = new CancellationTokenSource();

            try
            {
                string taskName = cmbTask.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(taskName))
                {
                    MessageBoxHelper.ShowWarning("Please select a task.");
                    return;
                }

                lblStatus.Text = $"Running {taskName}...";
                
                await RunTask(taskName, _cts.Token);
                
                lblStatus.Text = "Completed.";
                MessageBoxHelper.ShowSuccess("Operation completed successfully.");
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "Cancelled.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error.";
                MessageBoxHelper.ShowError($"Error: {ex.Message}");
            }
            finally
            {
                btnGenerate.Text = "Generate";
                cmbTask.Enabled = true;
                _cts = null;
            }
        }

        private async Task RunTask(string taskName, CancellationToken token)
        {
            var exportService = new ExportService(_sqlGenerator);
            string result = "";
            string fileName = "";

            // 1. Generation Phase (Wrapped in Task.Run for UI responsiveness)
            token.ThrowIfCancellationRequested();

            progressBar.Value = 0;
            lblStatus.Text = "Generating SQL...";

            await Task.Run(() =>
            {
                if (taskName == "Sort To DB (GoodsInfoList)")
                {
                    result = _sqlGenerator.GenerateGoodsInfoListInsert(_items);
                    fileName = "GoodsInfoList.sql";
                }
                else
                {
                    // Placeholder for other tasks
                    result = "-- Not implemented yet";
                    fileName = "output.sql";
                }
            }, token);

            progressBar.Value = 50;
            lblStatus.Text = "Writing to file...";
            token.ThrowIfCancellationRequested();

            // 2. Writing Phase (Async with progress)
            var progress = new Progress<int>(percent => 
            {
                // Scale progress from 50 to 100
                int scaled = 50 + (percent / 2);
                progressBar.Value = scaled;
            });

            await exportService.ExportToSqlAsync(fileName, result, progress, token);
            
            progressBar.Value = 100;
        }
    }
}
