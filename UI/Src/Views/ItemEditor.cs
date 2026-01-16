using System;
using System.Drawing;
using System.Windows.Forms;
using Sorted.Core.Entities;
using Sorted.Core.Enums;
using Sorted.UI.Theme;
using Sorted.UI.Helpers;

namespace Sorted.UI.Views
{
    public class ItemEditor : FormBase
    {
        private Item _item;

        // GroupBoxes - Declared at class level
        private GroupBox grpItem;
        private GroupBox grpDetails;
        private GroupBox grpProperties;
        private GroupBox grpPet;

        // Panels
        private TableLayoutPanel pnlDetails;

        // Item Controls
        private TextBox txtId;
        private TextBox txtTitle;
        private TextBox txtDesc;

        // Detail Controls
        private TextBox txtLevel;
        private TextBox txtRecom;
        private TextBox txtPrice;
        private TextBox txtAttack;
        private TextBox txtDefense;
        private TextBox txtHp;
        private TextBox txtSetNum;
        private TextBox txtPeriod;

        // Property Controls
        private ComboBox cmbItemKind;
        private ComboBox cmbMoneyType;
        private ComboBox cmbCharType;
        private ComboBox cmbCharJob;
        private TextBox txtSlotPos;
        private CheckBox chkShop;

        // Pet Controls
        private ComboBox cmbPetKind;
        private ComboBox cmbPetItemAttr;
        private TextBox txtPetAttr;
        private CheckBox chkPetSupply;
        private TextBox txtPetSlot;
        private TextBox txtSkillId;

        // Buttons
        private Button btnSave;
        private Button btnCancel;
        
        // ToolTip and ErrorProvider
        private ToolTip toolTip;
        private ErrorProvider errorProvider;

        public ItemEditor(Item item) : base()
        {
            _item = item;

            // Standard form setup
            InitializeComponent();

            // Custom UI Layout construction
            InitializeLayout();
            
            this.Text = $"Edit Item - {_item.szItemName}";

            // Data binding
            InitializeEnums();
            PopulateControls();
            
            // Apply initial theme
            // Apply initial theme
            ApplyTheme();
            
            SetupAccessibility();
        }

        private void SetupAccessibility()
        {
            // --- Buttons ---
            btnSave.AccessibleName = "Save Button";
            btnSave.AccessibleDescription = "Save changes and close the editor";
            
            btnCancel.AccessibleName = "Cancel Button";
            btnCancel.AccessibleDescription = "Close the editor without saving";

            // --- Item Info ---
            grpItem.AccessibleName = "Item Information Group";
            txtId.AccessibleName = "Item ID";
            txtId.AccessibleDescription = "Unique identifier for the item (Read Only)";
            
            txtTitle.AccessibleName = "Item Name";
            txtTitle.AccessibleDescription = "The name of the item";
            
            txtDesc.AccessibleName = "Item Description";
            txtDesc.AccessibleDescription = "Description text for the item";

            // --- Details ---
            grpDetails.AccessibleName = "Item Details Group";
            txtLevel.AccessibleName = "Required Level";
            txtRecom.AccessibleName = "Recommended Level";
            txtPrice.AccessibleName = "Price";
            txtAttack.AccessibleName = "Attack Power";
            txtDefense.AccessibleName = "Defense Power";
            txtHp.AccessibleName = "Health Points";
            txtSetNum.AccessibleName = "Set Number";
            txtPeriod.AccessibleName = "Period";

            // --- Properties ---
            grpProperties.AccessibleName = "Item Properties Group";
            cmbItemKind.AccessibleName = "Item Kind";
            cmbMoneyType.AccessibleName = "Money Type";
            cmbCharType.AccessibleName = "Character Type";
            cmbCharJob.AccessibleName = "Character Follow-up Job";
            txtSlotPos.AccessibleName = "Slot Position";
            chkShop.AccessibleName = "Show in Shop";

            // --- Pet ---
            grpPet.AccessibleName = "Pet Configuration Group";
            cmbPetKind.AccessibleName = "Pet Kind";
            cmbPetItemAttr.AccessibleName = "Pet Attribute";
            txtPetAttr.AccessibleName = "Pet Attribute Value";
            chkPetSupply.AccessibleName = "Supply Pet Food";
            txtPetSlot.AccessibleName = "Pet Slot";
            txtSkillId.AccessibleName = "Pet Skill ID";

            // --- Tab Order ---
            // Main Groups (handled by layout order usually, but let's be sure)
            // Note: Since we use TableLayoutPanel and FlowLayoutPanel, the TabIndex is determined by child index.
            // But we can force it if needed. 
            // Better to ensure the containers are in order.
            // mainLayout (0) -> grpItem (0), grpDetails (1), grpProperties (2), grpPet (3)
            // pnlButtons (flow) -> btnCancel, btnSave
            
            // Inside groups, we added them in order, so TabIndex should be sequential.
            // We can explicitly set them if we want to be pedantic.
            
            int tabIndex = 0;
            // Item Group
            txtId.TabIndex = tabIndex++;
            txtTitle.TabIndex = tabIndex++;
            txtDesc.TabIndex = tabIndex++;

            // Details Group
            txtLevel.TabIndex = tabIndex++;
            txtRecom.TabIndex = tabIndex++;
            txtPrice.TabIndex = tabIndex++;
            txtAttack.TabIndex = tabIndex++;
            txtDefense.TabIndex = tabIndex++;
            txtHp.TabIndex = tabIndex++;
            txtSetNum.TabIndex = tabIndex++;
            txtPeriod.TabIndex = tabIndex++;

            // Properties Group
            cmbItemKind.TabIndex = tabIndex++;
            cmbMoneyType.TabIndex = tabIndex++;
            cmbCharType.TabIndex = tabIndex++;
            cmbCharJob.TabIndex = tabIndex++;
            txtSlotPos.TabIndex = tabIndex++;
            chkShop.TabIndex = tabIndex++;

            // Pet Group
            cmbPetKind.TabIndex = tabIndex++;
            cmbPetItemAttr.TabIndex = tabIndex++;
            txtPetAttr.TabIndex = tabIndex++;
            chkPetSupply.TabIndex = tabIndex++;
            txtPetSlot.TabIndex = tabIndex++;
            txtSkillId.TabIndex = tabIndex++;

            // Buttons (Start high to be at end usually, or just continue)
            // But buttons are in a Bottom Dock panel which is usually LAST in the Controls collection check,
            // but in Tab order key navigation, it follows TabIndex.
            btnSave.TabIndex = tabIndex++;
            btnCancel.TabIndex = tabIndex++;
        }

        /// <summary>
        /// Standard Form Property Initialization.
        /// Kept minimal to avoid Designer parsing errors with custom logic.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ItemEditor
            // 
            this.ClientSize = new System.Drawing.Size(650, 650);
            this.MinimumSize = new System.Drawing.Size(600, 600);
            this.Padding = new Padding(UITheme.SpacingLarge);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ItemEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Item Editor";
            this.ResumeLayout(false);

            this.toolTip = new System.Windows.Forms.ToolTip();
            this.toolTip.IsBalloon = true;
            this.toolTip.ToolTipTitle = "Help";

            this.errorProvider = new ErrorProvider();
            this.errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        /// <summary>
        /// Contains all programmatic control creation and layout logic.
        /// Separated from InitializeComponent to prevent VS Designer errors.
        /// </summary>
        private void InitializeLayout()
        {
            // 1. Button Panel (Sticky Bottom)
            FlowLayoutPanel pnlButtons = new FlowLayoutPanel();
            pnlButtons.FlowDirection = FlowDirection.RightToLeft;
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.AutoSize = true;
            pnlButtons.Padding = new Padding(0, 5, 0, 0);
            // Margin is less relevant when Docked, but Padding of parent Form applies.
            
            this.Controls.Add(pnlButtons);

            btnCancel = new Button() { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 80 };
            ControlStyler.ApplyButtonStyle(btnCancel, false);
            btnCancel.Size = new Size(100, 32);
            btnCancel.Margin = new Padding(UITheme.SpacingSmall, 0, 0, 0);
            pnlButtons.Controls.Add(btnCancel);

            btnSave = new Button() { Text = "Save", DialogResult = DialogResult.OK, Width = 80 };
            ControlStyler.ApplyButtonStyle(btnSave, true);
            btnSave.Size = new Size(100, 32);
            btnSave.Margin = new Padding(UITheme.SpacingSmall, 0, 0, 0);
            btnSave.Click += BtnSave_Click;
            pnlButtons.Controls.Add(btnSave);

            // 2. Scrollable Content Panel
            Panel pnlContent = new Panel();
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.AutoScroll = true;
            this.Controls.Add(pnlContent);
            
            // Ensure Buttons take priority in Docking (keep at bottom) by being at Top of Z-Order
            pnlButtons.BringToFront();

            // 3. Main Grid (Inside Scrollable Panel)
            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Top;
            mainLayout.AutoSize = true;
            mainLayout.ColumnCount = 1;
            mainLayout.RowCount = 4;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Item
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Details
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Properties
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Pet
            mainLayout.Padding = new Padding(UITheme.SpacingMedium);
            pnlContent.Controls.Add(mainLayout);

            // --- GroupBox 1: Item Info ---
            grpItem = CreateStyledGroupBox("Item Information");
            mainLayout.Controls.Add(grpItem, 0, 0);

            TableLayoutPanel pnlItem = CreateGrid(2, 3);
            grpItem.Controls.Add(pnlItem);

            pnlItem.Controls.Add(new Label() { Text = "ID:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            txtId = new TextBox() { ReadOnly = true, Dock = DockStyle.Fill };
            pnlItem.Controls.Add(txtId, 1, 0);

            pnlItem.Controls.Add(new Label() { Text = "Title:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            txtTitle = new TextBox() { Dock = DockStyle.Fill };
            pnlItem.Controls.Add(txtTitle, 1, 1);

            pnlItem.Controls.Add(new Label() { Text = "Description:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            txtDesc = new TextBox() { Multiline = true, Height = 60, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };
            pnlItem.Controls.Add(txtDesc, 1, 2);

            // --- GroupBox 2: Details ---
            grpDetails = CreateStyledGroupBox("Details");
            mainLayout.Controls.Add(grpDetails, 0, 1);

            pnlDetails = CreateGrid(4, 4);
            grpDetails.Controls.Add(pnlDetails);

            AddGridRow(pnlDetails, 0, "Level:", out txtLevel, "Recom:", out txtRecom);
            AddGridRow(pnlDetails, 1, "Price:", out txtPrice, "Attack:", out txtAttack);
            AddGridRow(pnlDetails, 2, "Defense:", out txtDefense, "HP:", out txtHp);
            AddGridRow(pnlDetails, 3, "Set Num:", out txtSetNum, "Period:", out txtPeriod);

            // --- GroupBox 3: Properties ---
            grpProperties = CreateStyledGroupBox("Properties");
            mainLayout.Controls.Add(grpProperties, 0, 2);

            TableLayoutPanel pnlProps = CreateGrid(4, 3);
            grpProperties.Controls.Add(pnlProps);

            // Row 0
            pnlProps.Controls.Add(new Label() { Text = "Kind:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            cmbItemKind = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            pnlProps.Controls.Add(cmbItemKind, 1, 0);

            pnlProps.Controls.Add(new Label() { Text = "Money:", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 0);
            cmbMoneyType = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            pnlProps.Controls.Add(cmbMoneyType, 3, 0);

            // Row 1
            pnlProps.Controls.Add(new Label() { Text = "Char Type:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            cmbCharType = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            pnlProps.Controls.Add(cmbCharType, 1, 1);

            pnlProps.Controls.Add(new Label() { Text = "Job:", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 1);
            cmbCharJob = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            pnlProps.Controls.Add(cmbCharJob, 3, 1);

            // Row 2
            pnlProps.Controls.Add(new Label() { Text = "Slot Pos:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            txtSlotPos = new TextBox() { Dock = DockStyle.Fill };
            pnlProps.Controls.Add(txtSlotPos, 1, 2);

            chkShop = new CheckBox() { Text = "Show in Shop", AutoSize = true };
            pnlProps.Controls.Add(chkShop, 2, 2);
            pnlProps.SetColumnSpan(chkShop, 2);

            // --- GroupBox 4: Pet ---
            grpPet = CreateStyledGroupBox("Pet Configuration");
            mainLayout.Controls.Add(grpPet, 0, 3);

            TableLayoutPanel pnlPet = CreateGrid(4, 3);
            grpPet.Controls.Add(pnlPet);

            // Row 0
            pnlPet.Controls.Add(new Label() { Text = "Pet Kind:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            cmbPetKind = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            pnlPet.Controls.Add(cmbPetKind, 1, 0);

            pnlPet.Controls.Add(new Label() { Text = "Attribute:", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 0);
            cmbPetItemAttr = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            pnlPet.Controls.Add(cmbPetItemAttr, 3, 0);

            // Row 1
            pnlPet.Controls.Add(new Label() { Text = "Pet Attr:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            txtPetAttr = new TextBox() { Dock = DockStyle.Fill };
            pnlPet.Controls.Add(txtPetAttr, 1, 1);

            chkPetSupply = new CheckBox() { Text = "Supply With Food", AutoSize = true };
            pnlPet.Controls.Add(chkPetSupply, 2, 1);
            pnlPet.SetColumnSpan(chkPetSupply, 2);

            // Row 2
            pnlPet.Controls.Add(new Label() { Text = "Pet Slot:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            txtPetSlot = new TextBox() { Dock = DockStyle.Fill };
            pnlPet.Controls.Add(txtPetSlot, 1, 2);

            pnlPet.Controls.Add(new Label() { Text = "Skill ID:", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 2);
            txtSkillId = new TextBox() { Dock = DockStyle.Fill };
            pnlPet.Controls.Add(txtSkillId, 3, 2);
        }

        protected override void ApplyTheme()
        {
            base.ApplyTheme();
            
            // Re-apply styles to dynamic controls
            if (btnSave != null) ControlStyler.ApplyButtonStyle(btnSave, true);
            if (btnCancel != null) ControlStyler.ApplyButtonStyle(btnCancel, false);

            // GroupBoxes
            if (grpItem != null) ControlStyler.ApplyGroupBoxStyle(grpItem);
            if (grpDetails != null) ControlStyler.ApplyGroupBoxStyle(grpDetails);
            if (grpProperties != null) ControlStyler.ApplyGroupBoxStyle(grpProperties);
            if (grpPet != null) ControlStyler.ApplyGroupBoxStyle(grpPet);

            // TextBoxes
            ControlStyler.ApplyTextBoxStyle(txtId);
            ControlStyler.ApplyTextBoxStyle(txtTitle);
            ControlStyler.ApplyTextBoxStyle(txtDesc);
            
            ControlStyler.ApplyTextBoxStyle(txtLevel);
            ControlStyler.ApplyTextBoxStyle(txtRecom);
            ControlStyler.ApplyTextBoxStyle(txtPrice);
            ControlStyler.ApplyTextBoxStyle(txtAttack);
            ControlStyler.ApplyTextBoxStyle(txtDefense);
            ControlStyler.ApplyTextBoxStyle(txtHp);
            ControlStyler.ApplyTextBoxStyle(txtSetNum);
            ControlStyler.ApplyTextBoxStyle(txtPeriod);
            
            ControlStyler.ApplyTextBoxStyle(txtSlotPos);
            ControlStyler.ApplyTextBoxStyle(txtPetAttr);
            ControlStyler.ApplyTextBoxStyle(txtPetSlot);
            ControlStyler.ApplyTextBoxStyle(txtSkillId);

            // ComboBoxes
            ControlStyler.ApplyComboBoxStyle(cmbItemKind);
            ControlStyler.ApplyComboBoxStyle(cmbMoneyType);
            ControlStyler.ApplyComboBoxStyle(cmbCharType);
            ControlStyler.ApplyComboBoxStyle(cmbCharJob);
            ControlStyler.ApplyComboBoxStyle(cmbPetKind);
            ControlStyler.ApplyComboBoxStyle(cmbPetItemAttr);
        }

        // Helper: Create GroupBox
        private GroupBox CreateStyledGroupBox(string text)
        {
            GroupBox gb = new GroupBox();
            gb.Text = text;
            gb.Dock = DockStyle.Fill;
            gb.AutoSize = true;
            gb.ForeColor = UITheme.ColorTextPrimary;
            gb.Font = UITheme.FontHeader;
            gb.Padding = new Padding(UITheme.SpacingMedium);
            gb.Margin = new Padding(0, 0, 0, UITheme.SpacingMedium);
            return gb;
        }

        // Helper: Create Grid
        private TableLayoutPanel CreateGrid(int cols, int rows)
        {
            TableLayoutPanel tlp = new TableLayoutPanel();
            tlp.Dock = DockStyle.Fill;
            tlp.ColumnCount = cols;
            tlp.RowCount = rows;
            tlp.AutoSize = true;
            tlp.Padding = new Padding(UITheme.SpacingSmall);

            // Standard column styles: Label (Auto), Input (Percent), Label (Auto), Input (Percent)
            for (int i = 0; i < cols; i++)
            {
                if (i % 2 == 0)
                    tlp.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                else
                    tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            }

            // Standard row styles: AutoSize with minimum height
            for (int i = 0; i < rows; i++)
            {
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            return tlp;
        }

        // Helper: Add Grid Row
        private void AddGridRow(TableLayoutPanel panel, int row, string label1, out TextBox txt1, string label2, out TextBox txt2)
        {
            panel.Controls.Add(new Label() { Text = label1, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            txt1 = new TextBox() { Dock = DockStyle.Fill };
            // Style applied in ApplyTheme
            panel.Controls.Add(txt1, 1, row);

            panel.Controls.Add(new Label() { Text = label2, AutoSize = true, Anchor = AnchorStyles.Left }, 2, row);
            txt2 = new TextBox() { Dock = DockStyle.Fill };
            // Style applied in ApplyTheme
            panel.Controls.Add(txt2, 3, row);
        }

        private void InitializeEnums()
        {
            cmbItemKind.DataSource = Enum.GetValues(typeof(GCITEM_KIND));
            
            SetupTooltips();
        }

        private void SetupTooltips()
        {
            toolTip.SetToolTip(txtTitle, "Enter the item name");
            toolTip.SetToolTip(txtDesc, "Enter a description for the item");
            toolTip.SetToolTip(txtLevel, "Required level to equip this item");
            toolTip.SetToolTip(txtPrice, "Price of the item");
            toolTip.SetToolTip(btnSave, "Save changes and close");
            toolTip.SetToolTip(btnCancel, "Close without saving");
        }

        private void PopulateControls()
        {
            if (_item == null) return;
            
            // Stylize called in ApplyTheme


            txtId.Text = _item.dwGoodsID.ToString();
            txtTitle.Text = _item.szItemName;
            txtDesc.Text = _item.szItemDesc;

            txtLevel.Text = _item.iNeedLevelForEquippingItem.ToString();
            txtRecom.Text = _item.iRecomLevel.ToString();
            txtPrice.Text = _item.dwPrice.ToString();
            txtAttack.Text = _item.iAttack.ToString();
            txtDefense.Text = _item.iDefence.ToString();
            txtHp.Text = _item.iHealth.ToString();
            txtSetNum.Text = _item.iSetItemNumber.ToString();
            txtPeriod.Text = _item.iItemTypeValue.ToString();

            cmbItemKind.SelectedItem = _item.eItemKind;
            cmbMoneyType.SelectedItem = _item.eMoneyType;

            txtSlotPos.Text = _item.dwSlotPosition.ToString();
            chkShop.Checked = _item.bNotBuyItem == 0;

            cmbPetKind.SelectedItem = _item.ePetItemKind;
            cmbPetItemAttr.SelectedItem = _item.ePetEquipItemAttribute;
            txtPetAttr.Text = _item.dwPetAttribute.ToString();
            chkPetSupply.Checked = _item.iSupplyPetFood != 0;
            txtPetSlot.Text = _item.dwPetEquipItemSlot.ToString();
            txtSkillId.Text = _item.dwPetGoodsIDOfOriginalPetEquipItemOfSkill.ToString();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            bool hasError = false;

            try
            {
                // Validate Price
                if (!int.TryParse(txtPrice.Text, out int price))
                {
                    errorProvider.SetError(txtPrice, "Price must be a valid number.");
                    hasError = true;
                }
                else if (price < 0)
                {
                    errorProvider.SetError(txtPrice, "Price must be greater than or equal to 0.");
                    hasError = true;
                }

                // Validate Level
                if (!int.TryParse(txtLevel.Text, out int level))
                {
                    errorProvider.SetError(txtLevel, "Level must be a valid number.");
                    hasError = true;
                }
                else if (level < 0 || level > 100)
                {
                    errorProvider.SetError(txtLevel, "Level must be between 0 and 100.");
                    hasError = true;
                }

                // Validate Slot Position
                if (!byte.TryParse(txtSlotPos.Text, out byte slotPos))
                {
                    errorProvider.SetError(txtSlotPos, "Slot position must be a valid number (0-255).");
                    hasError = true;
                }

                // Validate other integer fields for parsing correctness
                if (!int.TryParse(txtRecom.Text, out _)) { errorProvider.SetError(txtRecom, "Invalid number."); hasError = true; }
                if (!int.TryParse(txtAttack.Text, out _)) { errorProvider.SetError(txtAttack, "Invalid number."); hasError = true; }
                if (!int.TryParse(txtDefense.Text, out _)) { errorProvider.SetError(txtDefense, "Invalid number."); hasError = true; }
                if (!int.TryParse(txtHp.Text, out _)) { errorProvider.SetError(txtHp, "Invalid number."); hasError = true; }
                if (!int.TryParse(txtSetNum.Text, out _)) { errorProvider.SetError(txtSetNum, "Invalid number."); hasError = true; }
                if (!int.TryParse(txtPeriod.Text, out _)) { errorProvider.SetError(txtPeriod, "Invalid number."); hasError = true; }
                if (!int.TryParse(txtPetAttr.Text, out _)) { errorProvider.SetError(txtPetAttr, "Invalid number."); hasError = true; }
                if (!int.TryParse(txtPetSlot.Text, out _)) { errorProvider.SetError(txtPetSlot, "Invalid number."); hasError = true; }
                if (!int.TryParse(txtSkillId.Text, out _)) { errorProvider.SetError(txtSkillId, "Invalid number."); hasError = true; }


                if (hasError)
                {
                    MessageBoxHelper.ShowWarning("Please correct the validation errors before saving.", "Validation Failed");
                    this.DialogResult = DialogResult.None;
                    return;
                }

                // If all good, update the object
                _item.szItemName = txtTitle.Text;
                _item.szItemDesc = txtDesc.Text;

                _item.iNeedLevelForEquippingItem = int.Parse(txtLevel.Text);
                _item.iRecomLevel = int.Parse(txtRecom.Text);
                _item.dwPrice = int.Parse(txtPrice.Text);
                _item.iAttack = int.Parse(txtAttack.Text);
                _item.iDefence = int.Parse(txtDefense.Text);
                _item.iHealth = int.Parse(txtHp.Text);
                _item.iSetItemNumber = int.Parse(txtSetNum.Text);
                _item.iItemTypeValue = int.Parse(txtPeriod.Text);

                _item.eItemKind = (GCITEM_KIND)cmbItemKind.SelectedItem;
                _item.eMoneyType = (EMONEYTYPE)cmbMoneyType.SelectedItem;

                _item.dwSlotPosition = byte.Parse(txtSlotPos.Text);
                _item.bNotBuyItem = (byte)(chkShop.Checked ? 0 : 1);

                _item.ePetItemKind = (EPET_ITEM_KIND)cmbPetKind.SelectedItem;
                _item.ePetEquipItemAttribute = (EPET_EQUIP_ITEM_ATTRIBUTE)cmbPetItemAttr.SelectedItem;
                _item.dwPetAttribute = int.Parse(txtPetAttr.Text);
                _item.iSupplyPetFood = (byte)(chkPetSupply.Checked ? 1 : 0);
                _item.dwPetEquipItemSlot = int.Parse(txtPetSlot.Text);
                _item.dwPetGoodsIDOfOriginalPetEquipItemOfSkill = int.Parse(txtSkillId.Text);

            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError($"An unexpected error occurred: {ex.Message}");
                this.DialogResult = DialogResult.None;
            }
        }
    }
}