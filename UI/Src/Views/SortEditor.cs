using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.IO;
using Sorted.Core.Entities;
using Sorted.Core.Enums;
using Sorted.Application.Services;
using Sorted.Application.Models;
using Sorted.Infrastructure.IO;
using System.Threading.Tasks;

using Sorted.UI.Theme;
using Sorted.UI.Helpers;

namespace Sorted.UI.Views
{
    public class SortEditor : FormBase
    {
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem refreshToolStripMenuItem;
        //private ToolStripMenuItem closeToolStripMenuItem; // Placeholder
        private ToolStripMenuItem itemToolStripMenuItem;
        //private ToolStripMenuItem editItemToolStripMenuItem; // Placeholder
        //private ToolStripMenuItem newItemToolStripMenuItem; // Placeholder
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem databaseToolsToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem creditsToolStripMenuItem;

        private GroupBox searchGroupBox;
        private ComboBox searchTypeBox;
        private TextBox searchEdit;
        private ComboBox characterSearchBox;
        private Button searchButton;

        private DataGridView itemList;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel statusLabel;
        private ToolStripStatusLabel statusCountLabel;
        private ToolStripProgressBar statusProgressBar;
        
        private ToolTip toolTip;

        private Sorted.UI.Controls.LoadingIndicator loadingIndicator; // Task 3.4


        private SearchService _searchService;
        private List<Item> _allItems;
        private List<Item> _filteredItems;
        private string _currentFilePath;

        public SortEditor()
        {
            InitializeComponent();
            _searchService = new SearchService();
            _allItems = new List<Item>();
            _filteredItems = new List<Item>();
            SetupAccessibility();
        }

        private void SetupAccessibility()
        {
            // Search Group
            searchGroupBox.AccessibleName = "Search Filter Group";
            searchGroupBox.AccessibleDescription = "Contains controls to filter the item list";

            searchTypeBox.AccessibleName = "Search Type";
            searchTypeBox.AccessibleDescription = "Select the field to search by";

            searchEdit.AccessibleName = "Search Query";
            searchEdit.AccessibleDescription = "Enter text to search for";

            characterSearchBox.AccessibleName = "Character Filter";
            characterSearchBox.AccessibleDescription = "Filter items by character";

            searchButton.AccessibleName = "Search Button";
            searchButton.AccessibleDescription = "Executes the search with current criteria";

            // Main List
            itemList.AccessibleName = "Item List";
            itemList.AccessibleDescription = "List of items matching the search criteria. Use arrow keys to navigate.";

            // Menu
            menuStrip1.AccessibleName = "Main Menu";
            
            // Status Strip
            statusStrip1.AccessibleName = "Status Bar";
            statusLabel.AccessibleName = "Status Message";
            statusCountLabel.AccessibleName = "Item Count";

            // Tab Order is mostly handled by Designer/InitializeComponent order, 
            // but we enforce it here for clarity.
            int tabIndex = 0;
            menuStrip1.TabIndex = tabIndex++;
            searchGroupBox.TabIndex = tabIndex++;
            itemList.TabIndex = tabIndex++;
            statusStrip1.TabIndex = tabIndex++;
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.refreshToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.itemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.databaseToolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.creditsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchGroupBox = new System.Windows.Forms.GroupBox();
            this.searchTypeBox = new System.Windows.Forms.ComboBox();
            this.searchEdit = new System.Windows.Forms.TextBox();
            this.characterSearchBox = new System.Windows.Forms.ComboBox();
            this.searchButton = new System.Windows.Forms.Button();
            this.itemList = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusCountLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.toolTip = new System.Windows.Forms.ToolTip();
            this.loadingIndicator = new Sorted.UI.Controls.LoadingIndicator(); // Task 3.4


            this.SuspendLayout();

            // Form Layout
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.KeyPreview = true;
            this.Padding = new Padding(UITheme.SpacingLarge);

            // Styling
            ControlStyler.ApplyGroupBoxStyle(searchGroupBox);
            ControlStyler.ApplyComboBoxStyle(searchTypeBox);
            ControlStyler.ApplyComboBoxStyle(characterSearchBox);
            ControlStyler.ApplyTextBoxStyle(searchEdit);
            ControlStyler.ApplyButtonStyle(searchButton, isPrimary: true);
            ControlStyler.ApplyDataGridViewStyle(itemList);

            // Margins
            this.searchGroupBox.Margin = new Padding(0, 0, 0, UITheme.SpacingMedium);
            this.itemList.Margin = new Padding(0, UITheme.SpacingLarge, 0, 0);

            // StatusStrip Styling
            this.statusStrip1.BackColor = UITheme.ColorSurface;
            this.statusStrip1.ForeColor = UITheme.ColorTextSecondary;

            // statusLabel
            this.statusLabel.Spring = false;
            this.statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            
            // statusProgressBar
            this.statusProgressBar.Name = "statusProgressBar";
            this.statusProgressBar.Size = new System.Drawing.Size(100, 16);
            this.statusProgressBar.Visible = false;

            // statusCountLabel
            this.statusCountLabel.Name = "statusCountLabel";
            this.statusCountLabel.Spring = true;
            this.statusCountLabel.TextAlign = ContentAlignment.MiddleRight;
            this.statusCountLabel.Text = "Items: 0";

            // 
            // toolTip
            // 
            this.toolTip.IsBalloon = true;
            this.toolTip.ToolTipTitle = "Help";

            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.itemToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1061, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";

            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.refreshToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";

            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(113, 22);
            this.openToolStripMenuItem.Text = "Open... (Ctrl+O)";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);

            // 
            // refreshToolStripMenuItem
            // 
            this.refreshToolStripMenuItem.Name = "refreshToolStripMenuItem";
            this.refreshToolStripMenuItem.Size = new System.Drawing.Size(113, 22);
            this.refreshToolStripMenuItem.Text = "Refresh (F5)";
            this.refreshToolStripMenuItem.Click += new System.EventHandler(this.refreshToolStripMenuItem_Click);

            // 
            // itemToolStripMenuItem
            // 
            this.itemToolStripMenuItem.Name = "itemToolStripMenuItem";
            this.itemToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.itemToolStripMenuItem.Text = "Item";

            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.databaseToolsToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.toolsToolStripMenuItem.Text = "Tools";

            // 
            // databaseToolsToolStripMenuItem
            // 
            this.databaseToolsToolStripMenuItem.Name = "databaseToolsToolStripMenuItem";
            this.databaseToolsToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.databaseToolsToolStripMenuItem.Text = "Database Tools";
            this.databaseToolsToolStripMenuItem.Click += new System.EventHandler(this.databaseToolsToolStripMenuItem_Click);

            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.creditsToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";

            // 
            // creditsToolStripMenuItem
            // 
            this.creditsToolStripMenuItem.Name = "creditsToolStripMenuItem";
            this.creditsToolStripMenuItem.Size = new System.Drawing.Size(111, 22);
            this.creditsToolStripMenuItem.Text = "Credits";
            this.creditsToolStripMenuItem.Click += new System.EventHandler(this.creditsToolStripMenuItem_Click);

            // 
            // searchGroupBox
            // 
            this.searchGroupBox.Location = new System.Drawing.Point(12, 30);
            this.searchGroupBox.Name = "searchGroupBox";
            this.searchGroupBox.Size = new System.Drawing.Size(1040, 72); // Height might adjust with AutoSize
            this.searchGroupBox.AutoSize = true;
            this.searchGroupBox.TabIndex = 1;
            this.searchGroupBox.TabStop = false;
            this.searchGroupBox.Text = "Filter";
            this.searchGroupBox.Padding = new Padding(UITheme.SpacingMedium);
            this.searchGroupBox.Margin = new Padding(0, 0, 0, UITheme.SpacingMedium);

            // TableLayoutPanel for search controls
            TableLayoutPanel searchLayout = new TableLayoutPanel();
            searchLayout.Dock = DockStyle.Fill;
            searchLayout.RowCount = 1;
            searchLayout.ColumnCount = 4;
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // SearchType
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F)); // SearchEdit
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Character
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Button
            searchLayout.AutoSize = true;
            this.searchGroupBox.Controls.Add(searchLayout);

            // 
            // searchTypeBox
            // 
            this.searchTypeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.searchTypeBox.FormattingEnabled = true;
            this.searchTypeBox.Name = "searchTypeBox";
            this.searchTypeBox.Size = new System.Drawing.Size(120, 21);
            this.searchTypeBox.TabIndex = 0;
            this.searchTypeBox.Margin = new Padding(0, 0, UITheme.SpacingMedium, 0);
            searchLayout.Controls.Add(this.searchTypeBox, 0, 0);

            // 
            // searchEdit
            // 
            this.searchEdit.Name = "searchEdit";
            this.searchEdit.Dock = DockStyle.Fill;
            this.searchEdit.TabIndex = 1;
            this.searchEdit.Margin = new Padding(0, 0, UITheme.SpacingMedium, 0);
            this.searchEdit.KeyDown += new KeyEventHandler(this.searchEdit_KeyDown);
            searchLayout.Controls.Add(this.searchEdit, 1, 0);

            // 
            // characterSearchBox
            // 
            this.characterSearchBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.characterSearchBox.FormattingEnabled = true;
            this.characterSearchBox.Name = "characterSearchBox";
            this.characterSearchBox.Size = new System.Drawing.Size(120, 21);
            this.characterSearchBox.TabIndex = 2;
            this.characterSearchBox.Margin = new Padding(0, 0, UITheme.SpacingMedium, 0);
            searchLayout.Controls.Add(this.characterSearchBox, 2, 0);

            // 
            // searchButton
            // 
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(75, 23); // AutoSize might override this if we set it, but Button usually fixed size is fine or AutoSize
            this.searchButton.AutoSize = true;
            this.searchButton.TabIndex = 3;
            this.searchButton.Text = "Search";
            this.searchButton.UseVisualStyleBackColor = true;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            searchLayout.Controls.Add(this.searchButton, 3, 0);

            // 
            // itemList
            // 
            this.itemList.AllowUserToAddRows = false;
            this.itemList.AllowUserToDeleteRows = false;
            this.itemList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.itemList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.itemList.Location = new System.Drawing.Point(0, 124);
            this.itemList.Name = "itemList";
            this.itemList.ReadOnly = true;
            this.itemList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.itemList.Size = new System.Drawing.Size(1061, 420);
            this.itemList.TabIndex = 2;
            this.itemList.VirtualMode = true;
            this.itemList.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.itemList_CellValueNeeded);
            this.itemList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.itemList_CellDoubleClick);

            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel,
            this.statusProgressBar,
            this.statusCountLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 546);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1061, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";

            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(39, 17);
            this.statusLabel.Size = new System.Drawing.Size(39, 17);
            this.statusLabel.Text = "Ready";
            
            // 
            // statusCountLabel
            // 
            this.statusCountLabel.Size = new System.Drawing.Size(50, 17);
            this.statusCountLabel.Text = "Items: 0";

            // 
            // loadingIndicator
            // 
            this.loadingIndicator.Name = "loadingIndicator";
            this.loadingIndicator.Size = new System.Drawing.Size(60, 60);
            this.loadingIndicator.Location = new System.Drawing.Point((this.ClientSize.Width - this.loadingIndicator.Width) / 2, (this.ClientSize.Height - this.loadingIndicator.Height) / 2);
            this.loadingIndicator.TabIndex = 4;
            this.loadingIndicator.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicator.SpinnerColor = UITheme.ColorPrimary;
            
            // 
            // SortEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1061, 568);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.loadingIndicator); // Task 3.4 - Add before other controls to overlap or after? 
            // Actually controls added later are on TOP (higher Z-order) in WinForms usually if we don't bring to front.
            // Let's add it last to be on top.

            this.Controls.Add(this.itemList);
            this.Controls.Add(this.searchGroupBox);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "SortEditor";
            this.Text = "GCM Shop Editor";
            this.Load += new System.EventHandler(this.SortEditor_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.searchGroupBox.ResumeLayout(false);
            this.searchGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemList)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        protected override void ApplyTheme()
        {
            base.ApplyTheme();
            ControlStyler.ApplyGroupBoxStyle(searchGroupBox);
            ControlStyler.ApplyComboBoxStyle(searchTypeBox);
            ControlStyler.ApplyComboBoxStyle(characterSearchBox);
            ControlStyler.ApplyTextBoxStyle(searchEdit);
            ControlStyler.ApplyButtonStyle(searchButton, isPrimary: true);
            ControlStyler.ApplyDataGridViewStyle(itemList);
            
            // Re-apply StatusStrip styling ensuring it sticks
            this.statusStrip1.BackColor = UITheme.ColorSurface;
            this.statusStrip1.ForeColor = UITheme.ColorTextSecondary;
        }

        private void SortEditor_Load(object sender, EventArgs e)
        {
            SetupSearchControls();
            SetupGridColumns();
            SetupTooltips();
        }

        private void SetupSearchControls()
        {
            searchTypeBox.Items.AddRange(Enum.GetNames(typeof(SearchType)));
            searchTypeBox.SelectedIndex = 0;

            characterSearchBox.Items.Add("All");
            // Add characters from usage code or enum if available. 
            // For now just basic list or reading from an Enum helper if implemented.
            // Assuming standard CHAR characters for now
            string[] chars = { "Elesis", "Lire", "Arme", "Lass", "Ryan", "Ronan", "Amy", "Jin", "Sieghart", "Mari", "Dio", "Zero", "Ley", "Rufus", "Rin", "Asin", "Lime", "Edel", "Veigas", "Uno" };
            characterSearchBox.Items.AddRange(chars);
            characterSearchBox.SelectedIndex = 0;
        }

        private void SetupGridColumns()
        {
            itemList.Columns.Add("GoodsID", "GoodsID");
            itemList.Columns.Add("ItemName", "ItemName");
            itemList.Columns.Add("Description", "Description");
            itemList.Columns.Add("MoneyType", "MoneyType");
            itemList.Columns.Add("Price", "Price");
            itemList.Columns.Add("CharType", "CharType");
            itemList.Columns.Add("NeedBlessing", "NeedBlessing");
            
            // Adjust widths
            itemList.Columns["GoodsID"].Width = 80;
            itemList.Columns["ItemName"].Width = 200;
            itemList.Columns["Description"].Width = 300;
            
            // Header Styling
            itemList.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold;
            itemList.EnableHeadersVisualStyles = false;

            // Task 3.3 Enhanced Selection Settings
            itemList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            itemList.MultiSelect = false;
            itemList.ReadOnly = true;
            itemList.AllowUserToAddRows = false;
            itemList.AllowUserToDeleteRows = false;
            itemList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            itemList.ColumnHeadersHeight = 32;
            itemList.RowTemplate.Height = 28;

            // Events
            itemList.SelectionChanged += itemList_SelectionChanged;
            itemList.CellFormatting += itemList_CellFormatting;
        }

        private void SetupTooltips()
        {
            toolTip.SetToolTip(searchTypeBox, "Select the type of search to perform");
            toolTip.SetToolTip(searchEdit, "Enter search term. Press Enter to search.");
            toolTip.SetToolTip(characterSearchBox, "Filter results by character type");
            toolTip.SetToolTip(searchButton, "Execute search (Ctrl+F)");
            toolTip.SetToolTip(itemList, "Double-click an item to edit");
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "STG Files (*.stg)|*.stg|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadFile(ofd.FileName);
                }
            }
        }

        private System.Threading.CancellationTokenSource _cts;

        private async void LoadFile(string path)
        {
            try
            {
                if (_cts != null)
                {
                    _cts.Cancel();
                    _cts.Dispose();
                }
                _cts = new System.Threading.CancellationTokenSource();

                loadingIndicator.Start(); 
                searchGroupBox.Enabled = false; 
                statusLabel.Text = "Loading...";
                statusLabel.ForeColor = UITheme.ColorPrimary;
                statusProgressBar.Visible = true;
                statusProgressBar.Value = 0;

                // Ensure UI updates before heavy work starts
                await Task.Yield();

                var progress = new Progress<int>(percent => 
                {
                    statusLabel.Text = $"Loading... {percent}%";
                    statusProgressBar.Value = percent;
                });

                _allItems = await Task.Run(() => 
                {
                    using (var reader = new ItemReader(path))
                    {
                        return reader.ReadAllItems(progress, _cts.Token);
                    }
                }, _cts.Token);

                _currentFilePath = path;

                _searchService.IndexItems(_allItems);
                _filteredItems = new List<Item>(_allItems);
                
                itemList.RowCount = _filteredItems.Count;
                statusLabel.Text = "Ready";
                statusCountLabel.Text = $"Items: {_allItems.Count}";
                statusLabel.ForeColor = UITheme.ColorSuccess;
            }
            catch (OperationCanceledException)
            {
                statusLabel.Text = "Loading canceled.";
                statusLabel.ForeColor = UITheme.ColorWarning;
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError($"Error loading file: {ex.Message}");
                statusLabel.Text = "Error loading file.";
                statusLabel.ForeColor = UITheme.ColorError;
            }
            finally
            {
                loadingIndicator.Stop();
                searchGroupBox.Enabled = true;
                statusProgressBar.Visible = false;
                
                // Reset color after a delay or immediately? Let's leave success color for a moment or reset?
                // For now, let's reset to default text color if it was successful after a user action if we wanted, 
                // but usually "Ready" state is black/grey.
                if (statusLabel.Text == "Ready") statusLabel.ForeColor = UITheme.ColorTextSecondary;
            }
        }

        private void webRefreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
             // Not implemented
        }

        private void refreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_currentFilePath))
            {
                LoadFile(_currentFilePath);
            }
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void searchEdit_KeyDown(object sender, KeyEventArgs e)
        {
             if (e.KeyCode == Keys.Enter)
             {
                 PerformSearch();
             }
        }

        private async void PerformSearch()
        {
            if (_allItems == null || _allItems.Count == 0) return;

            if (_cts != null)
            {
                 _cts.Cancel();
            }
            _cts = new System.Threading.CancellationTokenSource();

            statusLabel.Text = "Searching...";
            statusLabel.ForeColor = UITheme.ColorPrimary;
            statusProgressBar.Visible = true;
            statusProgressBar.Value = 0;
            
            loadingIndicator.Start();
            searchGroupBox.Enabled = false;

            var criteria = new SearchCriteria
            {
                SearchTerm = searchEdit.Text,
                Type = (SearchType)Enum.Parse(typeof(SearchType), searchTypeBox.SelectedItem.ToString())
            };

            // Parse character filter
            if (characterSearchBox.SelectedIndex > 0) // 0 is "All"
            {
                int charIndex = characterSearchBox.SelectedIndex - 1;
                criteria.CharacterFilter = 1 << charIndex;
            }

            var progress = new Progress<int>(percent => 
            {
                 if (percent < 100)
                 {
                     statusLabel.Text = $"Searching... {percent}%";
                     statusProgressBar.Value = percent;
                 }
            });

            try
            {
                var results = await _searchService.SearchAsync(_allItems, criteria, progress, _cts.Token);
                _filteredItems = results.OfType<Item>().ToList();
                
                itemList.RowCount = 0; // Reset
                itemList.RowCount = _filteredItems.Count;
                itemList.Invalidate();
                
                statusLabel.Text = "Ready";
                statusCountLabel.Text = $"Found: {_filteredItems.Count}";
                statusLabel.ForeColor = UITheme.ColorSuccess;
            }
            catch (OperationCanceledException)
            {
                statusLabel.Text = "Search canceled.";
                statusLabel.ForeColor = UITheme.ColorWarning;
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Error during search.";
                statusLabel.ForeColor = UITheme.ColorError;
                MessageBoxHelper.ShowError(ex.Message);
            }
            finally
            {
                loadingIndicator.Stop();
                searchGroupBox.Enabled = true;
                statusProgressBar.Visible = false;
                if (statusLabel.Text == "Ready") statusLabel.ForeColor = UITheme.ColorTextSecondary;
                // Ensure focus returns to search input if desired, or stay where user was
            }
        }

        private void itemList_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _filteredItems.Count)
            {
                var item = _filteredItems[e.RowIndex];
                switch (this.itemList.Columns[e.ColumnIndex].Name)
                {
                    case "GoodsID": e.Value = item.dwGoodsID; break;
                    case "ItemName": e.Value = item.szItemName; break;
                    case "Description": e.Value = item.szItemDesc; break;
                    case "MoneyType": e.Value = item.eMoneyType; break;
                    case "Price": e.Value = item.dwPrice; break;
                    case "CharType": e.Value = item.dwCharType; break; // Should format as string
                    case "NeedBlessing": e.Value = item.iNeedBlessing; break;
                }
            }
        }

        private void itemList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _filteredItems.Count)
            {
                var item = _filteredItems[e.RowIndex];
                using (var editor = new ItemEditor(item)) 
                { 
                    if (editor.ShowDialog() == DialogResult.OK)
                    {
                        itemList.InvalidateRow(e.RowIndex);
                    }
                }
            }
        }
        
        private void databaseToolsToolStripMenuItem_Click(object sender, EventArgs e)
        {
             if (_allItems == null) 
             {
                 MessageBoxHelper.ShowInfo("No items loaded.");
                 return;
             }
             using (var tools = new DatabaseTools(_allItems)) { tools.ShowDialog(); }
        }

        private void creditsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBoxHelper.ShowInfo("GCM Shop Editor\nRebuilt 2026", "Credits");
        }
        private void itemList_SelectionChanged(object sender, EventArgs e)
        {
            // Reset status color to normal if we are selecting
            statusLabel.Text = "Ready";
            statusLabel.ForeColor = UITheme.ColorTextSecondary;

            if (itemList.SelectedRows.Count > 0)
            {
                int index = itemList.SelectedRows[0].Index;
                if (index >= 0 && index < _filteredItems.Count)
                {
                    statusCountLabel.Text = $"Items: {_filteredItems.Count} | Selected: {index + 1}";
                }
            }
            else
            {
                statusCountLabel.Text = $"Items: {_filteredItems.Count}";
            }
        }

        private void itemList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _filteredItems.Count) return;

            if (itemList.Columns[e.ColumnIndex].Name == "Price")
            {
                if (e.Value != null)
                {
                    // Format numeric columns with thousand separators
                    if (long.TryParse(e.Value.ToString(), out long price))
                    {
                        e.Value = price.ToString("N0");
                        e.FormattingApplied = true;

                        // Apply conditional formatting (high-price items)
                        if (price > 500000) // Example threshold: 500k
                        {
                            e.CellStyle.ForeColor = Color.DarkRed; // Highlight high price
                            e.CellStyle.Font = UITheme.FontBold;
                        }
                    }
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.O))
            {
                openToolStripMenuItem.PerformClick();
                return true;
            }
            if (keyData == (Keys.Control | Keys.F))
            {
                if (searchEdit.CanFocus)
                {
                    searchEdit.Focus();
                    searchEdit.SelectAll();
                }
                return true;
            }
            if (keyData == Keys.F5)
            {
                refreshToolStripMenuItem.PerformClick();
                return true;
            }
            if (keyData == Keys.Escape)
            {
                if (searchEdit.Focused)
                {
                   searchEdit.Text = string.Empty;
                   // Reset filters? The requirement says "Clear search and show all items"
                   // PerformSearch handles empty string as "Show All" usually or we need to ensure it does.
                   // Let's verify PerformSearch logic. It uses searchEdit.Text.
                   PerformSearch();
                }
                else if (!string.IsNullOrEmpty(searchEdit.Text))
                {
                    searchEdit.Text = string.Empty;
                    PerformSearch();
                }
                return true;
            }
            if (keyData == Keys.Delete)
            {
                if (itemList.Focused && itemList.SelectedRows.Count > 0)
                {
                     // Requirement: "If item selected, show delete confirmation"
                     // Note: We don't have delete functionality implemented in the logic usually, the task says "if delete functionality exists"
                     // The grid has AllowUserToDeleteRows = false. 
                     // Let's just show a message or the confirmation as requested.
                     // "Show delete confirmation"
                     if (MessageBoxHelper.ShowConfirmation("Are you sure you want to delete this item? (Not actually implemented)", "Delete") == DialogResult.Yes)
                     {
                         // No-op for now as per "if delete functionality exists"
                         // Maybe we should delete from list?
                         // The prompt implies we should TRY.
                         // But _filteredItems is a List<Item>.
                         MessageBoxHelper.ShowInfo("Delete not fully implemented in backend yet.");
                     }
                     return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
