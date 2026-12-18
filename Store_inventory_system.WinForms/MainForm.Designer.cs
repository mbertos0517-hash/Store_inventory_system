#nullable disable
namespace Store_inventory_system.WinForms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            panelHeader = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            btnLogout = new System.Windows.Forms.Button();
            btnDashboard = new System.Windows.Forms.Button();
            btnUsers = new System.Windows.Forms.Button();
            btnSuppliers = new System.Windows.Forms.Button();
            btnCategories = new System.Windows.Forms.Button();
            panelContent = new System.Windows.Forms.Panel();
            panelMain = new System.Windows.Forms.Panel();
            panelToolbar = new System.Windows.Forms.Panel();
            chkLowOnly = new System.Windows.Forms.CheckBox();
            pnlLowSwatch = new System.Windows.Forms.Panel();
            lblLowLegend = new System.Windows.Forms.Label();
            pnlOutSwatch = new System.Windows.Forms.Panel();
            lblOutLegend = new System.Windows.Forms.Label();
            btnRefresh = new System.Windows.Forms.Button();
            btnHistory = new System.Windows.Forms.Button();
            lblFilterCategory = new System.Windows.Forms.Label();
            cmbFilterCategory = new System.Windows.Forms.ComboBox();
            lblFilterSupplier = new System.Windows.Forms.Label();
            cmbFilterSupplier = new System.Windows.Forms.ComboBox();
            btnExpiringSoon = new System.Windows.Forms.Button();
            btnExportCsv = new System.Windows.Forms.Button();
            lblSearch = new System.Windows.Forms.Label();
            txtSearch = new System.Windows.Forms.TextBox();
            cardGrid = new System.Windows.Forms.Panel();
            gridProducts = new System.Windows.Forms.DataGridView();
            colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSupplier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colReorder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            panelSide = new System.Windows.Forms.Panel();
            cardDetails = new System.Windows.Forms.Panel();
            lblDetailsTitle = new System.Windows.Forms.Label();
            lblName = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            lblPrice = new System.Windows.Forms.Label();
            numPrice = new System.Windows.Forms.NumericUpDown();
            lblStock = new System.Windows.Forms.Label();
            numStock = new System.Windows.Forms.NumericUpDown();
            lblReorder = new System.Windows.Forms.Label();
            numReorder = new System.Windows.Forms.NumericUpDown();
            lblExpiry = new System.Windows.Forms.Label();
            dtpExpiration = new System.Windows.Forms.DateTimePicker();
            lblCategory = new System.Windows.Forms.Label();
            cmbCategory = new System.Windows.Forms.ComboBox();
            lblSupplier = new System.Windows.Forms.Label();
            cmbSupplier = new System.Windows.Forms.ComboBox();
            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            cardStock = new System.Windows.Forms.Panel();
            lblStockTitle = new System.Windows.Forms.Label();
            lblQuantity = new System.Windows.Forms.Label();
            numQuantity = new System.Windows.Forms.NumericUpDown();
            lblReason = new System.Windows.Forms.Label();
            cboReason = new System.Windows.Forms.ComboBox();
            btnStockIn = new System.Windows.Forms.Button();
            btnStockOut = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            statusStrip = new System.Windows.Forms.StatusStrip();
            lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)gridProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numReorder).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            panelHeader.SuspendLayout();
            panelContent.SuspendLayout();
            panelMain.SuspendLayout();
            panelToolbar.SuspendLayout();
            cardGrid.SuspendLayout();
            panelSide.SuspendLayout();
            cardDetails.SuspendLayout();
            cardStock.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(btnLogout);
            panelHeader.Controls.Add(btnDashboard);
            panelHeader.Controls.Add(btnUsers);
            panelHeader.Controls.Add(btnSuppliers);
            panelHeader.Controls.Add(btnCategories);
            panelHeader.BackColor = System.Drawing.Color.FromArgb(11, 79, 92);
            panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            panelHeader.Location = new System.Drawing.Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new System.Drawing.Size(1060, 64);
            panelHeader.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(22, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(142, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Store inventory";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(184, 220, 226);
            lblSubtitle.Location = new System.Drawing.Point(24, 38);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(176, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Track products and stock levels";
            // 
            // btnLogout
            // 
            btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnLogout.BackColor = System.Drawing.Color.FromArgb(180, 35, 24);
            btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnLogout.ForeColor = System.Drawing.Color.White;
            btnLogout.Location = new System.Drawing.Point(950, 16);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new System.Drawing.Size(90, 32);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnDashboard.BackColor = System.Drawing.Color.White;
            btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = System.Drawing.Color.FromArgb(11, 79, 92);
            btnDashboard.Location = new System.Drawing.Point(825, 16);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new System.Drawing.Size(115, 32);
            btnDashboard.TabIndex = 2;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnUsers
            // 
            btnUsers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnUsers.BackColor = System.Drawing.Color.White;
            btnUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUsers.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnUsers.ForeColor = System.Drawing.Color.FromArgb(11, 79, 92);
            btnUsers.Location = new System.Drawing.Point(695, 16);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new System.Drawing.Size(120, 32);
            btnUsers.TabIndex = 3;
            btnUsers.Text = "Manage users";
            btnUsers.UseVisualStyleBackColor = false;
            btnUsers.Click += btnUsers_Click;
            // 
            // btnSuppliers
            // 
            btnSuppliers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSuppliers.BackColor = System.Drawing.Color.White;
            btnSuppliers.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSuppliers.FlatAppearance.BorderSize = 0;
            btnSuppliers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSuppliers.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnSuppliers.ForeColor = System.Drawing.Color.FromArgb(11, 79, 92);
            btnSuppliers.Location = new System.Drawing.Point(580, 16);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new System.Drawing.Size(105, 32);
            btnSuppliers.TabIndex = 4;
            btnSuppliers.Text = "Suppliers";
            btnSuppliers.UseVisualStyleBackColor = false;
            btnSuppliers.Click += btnSuppliers_Click;
            // 
            // btnCategories
            // 
            btnCategories.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnCategories.BackColor = System.Drawing.Color.White;
            btnCategories.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCategories.FlatAppearance.BorderSize = 0;
            btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCategories.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnCategories.ForeColor = System.Drawing.Color.FromArgb(11, 79, 92);
            btnCategories.Location = new System.Drawing.Point(465, 16);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new System.Drawing.Size(105, 32);
            btnCategories.TabIndex = 5;
            btnCategories.Text = "Categories";
            btnCategories.UseVisualStyleBackColor = false;
            btnCategories.Click += btnCategories_Click;
            // 
            // panelContent
            // 
            panelContent.Controls.Add(panelMain);
            panelContent.Controls.Add(panelSide);
            panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            panelContent.Location = new System.Drawing.Point(0, 64);
            panelContent.Name = "panelContent";
            panelContent.Padding = new System.Windows.Forms.Padding(16);
            panelContent.Size = new System.Drawing.Size(1060, 614);
            panelContent.TabIndex = 0;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(cardGrid);
            panelMain.Controls.Add(panelToolbar);
            panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMain.Location = new System.Drawing.Point(16, 16);
            panelMain.Name = "panelMain";
            panelMain.Size = new System.Drawing.Size(688, 582);
            panelMain.TabIndex = 0;
            // 
            // panelToolbar
            // 
            panelToolbar.Controls.Add(chkLowOnly);
            panelToolbar.Controls.Add(pnlLowSwatch);
            panelToolbar.Controls.Add(lblLowLegend);
            panelToolbar.Controls.Add(pnlOutSwatch);
            panelToolbar.Controls.Add(lblOutLegend);
            panelToolbar.Controls.Add(btnRefresh);
            panelToolbar.Controls.Add(btnHistory);
            panelToolbar.Controls.Add(lblFilterCategory);
            panelToolbar.Controls.Add(cmbFilterCategory);
            panelToolbar.Controls.Add(lblFilterSupplier);
            panelToolbar.Controls.Add(cmbFilterSupplier);
            panelToolbar.Controls.Add(btnExpiringSoon);
            panelToolbar.Controls.Add(btnExportCsv);
            panelToolbar.Controls.Add(lblSearch);
            panelToolbar.Controls.Add(txtSearch);
            panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            panelToolbar.Location = new System.Drawing.Point(0, 0);
            panelToolbar.Name = "panelToolbar";
            panelToolbar.Size = new System.Drawing.Size(688, 126);
            panelToolbar.TabIndex = 1;
            // 
            // cardGrid
            // 
            cardGrid.Controls.Add(gridProducts);
            cardGrid.BackColor = System.Drawing.Color.White;
            cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            cardGrid.Location = new System.Drawing.Point(0, 126);
            cardGrid.Name = "cardGrid";
            cardGrid.Size = new System.Drawing.Size(688, 456);
            cardGrid.TabIndex = 0;
            // 
            // gridProducts
            // 
            gridProducts.AllowUserToAddRows = false;
            gridProducts.AllowUserToDeleteRows = false;
            gridProducts.AllowUserToResizeRows = false;
            gridProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            gridProducts.BackgroundColor = System.Drawing.Color.White;
            gridProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            gridProducts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            gridProducts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(247, 249, 250);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(247, 249, 250);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            gridProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridProducts.ColumnHeadersHeight = 40;
            gridProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colName, colCategory, colSupplier, colPrice, colStock, colReorder });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(214, 238, 240);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            gridProducts.DefaultCellStyle = dataGridViewCellStyle2;
            gridProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            gridProducts.EnableHeadersVisualStyles = false;
            gridProducts.GridColor = System.Drawing.Color.FromArgb(232, 236, 239);
            gridProducts.Location = new System.Drawing.Point(0, 0);
            gridProducts.MultiSelect = false;
            gridProducts.Name = "gridProducts";
            gridProducts.ReadOnly = true;
            gridProducts.RowHeadersVisible = false;
            gridProducts.RowTemplate.Height = 36;
            gridProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            gridProducts.Size = new System.Drawing.Size(688, 456);
            gridProducts.TabIndex = 0;
            gridProducts.CellFormatting += gridProducts_CellFormatting;
            gridProducts.DataBindingComplete += gridProducts_DataBindingComplete;
            gridProducts.SelectionChanged += gridProducts_SelectionChanged;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.FillWeight = 10F;
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colName
            // 
            colName.DataPropertyName = "Name";
            colName.FillWeight = 28F;
            colName.HeaderText = "Product";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.FillWeight = 18F;
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colSupplier
            // 
            colSupplier.FillWeight = 18F;
            colSupplier.HeaderText = "Supplier";
            colSupplier.Name = "colSupplier";
            colSupplier.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.DataPropertyName = "Price";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            colPrice.DefaultCellStyle = dataGridViewCellStyle3;
            colPrice.FillWeight = 14F;
            colPrice.HeaderText = "Price";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colStock
            // 
            colStock.DataPropertyName = "StockQuantity";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            colStock.DefaultCellStyle = dataGridViewCellStyle4;
            colStock.FillWeight = 11F;
            colStock.HeaderText = "Stock";
            colStock.Name = "colStock";
            colStock.ReadOnly = true;
            // 
            // colReorder
            // 
            colReorder.DataPropertyName = "ReorderLevel";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            colReorder.DefaultCellStyle = dataGridViewCellStyle5;
            colReorder.FillWeight = 11F;
            colReorder.HeaderText = "Reorder level";
            colReorder.Name = "colReorder";
            colReorder.ReadOnly = true;
            // 
            // panelSide
            // 
            panelSide.Controls.Add(cardDetails);
            panelSide.Controls.Add(cardStock);
            panelSide.Controls.Add(btnDelete);
            panelSide.Dock = System.Windows.Forms.DockStyle.Right;
            panelSide.Location = new System.Drawing.Point(704, 16);
            panelSide.Name = "panelSide";
            panelSide.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            panelSide.Size = new System.Drawing.Size(340, 582);
            panelSide.TabIndex = 1;
            // 
            // cardDetails
            // 
            cardDetails.Controls.Add(lblDetailsTitle);
            cardDetails.Controls.Add(lblName);
            cardDetails.Controls.Add(txtName);
            cardDetails.Controls.Add(lblPrice);
            cardDetails.Controls.Add(numPrice);
            cardDetails.Controls.Add(lblStock);
            cardDetails.Controls.Add(numStock);
            cardDetails.Controls.Add(lblReorder);
            cardDetails.Controls.Add(numReorder);
            cardDetails.Controls.Add(lblExpiry);
            cardDetails.Controls.Add(dtpExpiration);
            cardDetails.Controls.Add(lblCategory);
            cardDetails.Controls.Add(cmbCategory);
            cardDetails.Controls.Add(lblSupplier);
            cardDetails.Controls.Add(cmbSupplier);
            cardDetails.Controls.Add(btnAdd);
            cardDetails.Controls.Add(btnUpdate);
            cardDetails.Controls.Add(btnClear);
            cardDetails.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cardDetails.BackColor = System.Drawing.Color.White;
            cardDetails.Location = new System.Drawing.Point(16, 0);
            cardDetails.Name = "cardDetails";
            cardDetails.Size = new System.Drawing.Size(324, 284);
            cardDetails.TabIndex = 0;
            // 
            // cardStock
            // 
            cardStock.Controls.Add(lblStockTitle);
            cardStock.Controls.Add(lblQuantity);
            cardStock.Controls.Add(numQuantity);
            cardStock.Controls.Add(lblReason);
            cardStock.Controls.Add(cboReason);
            cardStock.Controls.Add(btnStockIn);
            cardStock.Controls.Add(btnStockOut);
            cardStock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cardStock.BackColor = System.Drawing.Color.White;
            cardStock.Location = new System.Drawing.Point(16, 296);
            cardStock.Name = "cardStock";
            cardStock.Size = new System.Drawing.Size(324, 212);
            cardStock.TabIndex = 1;
            // 
            // chkLowOnly
            // 
            chkLowOnly.AutoSize = true;
            chkLowOnly.Cursor = System.Windows.Forms.Cursors.Hand;
            chkLowOnly.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            chkLowOnly.Location = new System.Drawing.Point(2, 14);
            chkLowOnly.Name = "chkLowOnly";
            chkLowOnly.Size = new System.Drawing.Size(144, 19);
            chkLowOnly.TabIndex = 0;
            chkLowOnly.Text = "Show low stock only";
            chkLowOnly.UseVisualStyleBackColor = true;
            chkLowOnly.CheckedChanged += chkLowOnly_CheckedChanged;
            // 
            // pnlLowSwatch
            // 
            pnlLowSwatch.BackColor = System.Drawing.Color.FromArgb(255, 243, 176);
            pnlLowSwatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlLowSwatch.Location = new System.Drawing.Point(190, 16);
            pnlLowSwatch.Name = "pnlLowSwatch";
            pnlLowSwatch.Size = new System.Drawing.Size(14, 14);
            pnlLowSwatch.TabIndex = 1;
            // 
            // lblLowLegend
            // 
            lblLowLegend.AutoSize = true;
            lblLowLegend.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblLowLegend.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblLowLegend.Location = new System.Drawing.Point(210, 14);
            lblLowLegend.Name = "lblLowLegend";
            lblLowLegend.Size = new System.Drawing.Size(55, 15);
            lblLowLegend.TabIndex = 2;
            lblLowLegend.Text = "Low stock";
            // 
            // pnlOutSwatch
            // 
            pnlOutSwatch.BackColor = System.Drawing.Color.FromArgb(255, 199, 199);
            pnlOutSwatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlOutSwatch.Location = new System.Drawing.Point(284, 16);
            pnlOutSwatch.Name = "pnlOutSwatch";
            pnlOutSwatch.Size = new System.Drawing.Size(14, 14);
            pnlOutSwatch.TabIndex = 3;
            // 
            // lblOutLegend
            // 
            lblOutLegend.AutoSize = true;
            lblOutLegend.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblOutLegend.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblOutLegend.Location = new System.Drawing.Point(304, 14);
            lblOutLegend.Name = "lblOutLegend";
            lblOutLegend.Size = new System.Drawing.Size(66, 15);
            lblOutLegend.TabIndex = 4;
            lblOutLegend.Text = "Out of stock";
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnRefresh.BackColor = System.Drawing.Color.White;
            btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 210, 217);
            btnRefresh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 231, 235);
            btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            btnRefresh.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnRefresh.Location = new System.Drawing.Point(464, 8);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(90, 32);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnHistory
            // 
            btnHistory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnHistory.BackColor = System.Drawing.Color.White;
            btnHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            btnHistory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 210, 217);
            btnHistory.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 231, 235);
            btnHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            btnHistory.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnHistory.Location = new System.Drawing.Point(560, 8);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new System.Drawing.Size(128, 32);
            btnHistory.TabIndex = 6;
            btnHistory.Text = "Stock history";
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // lblFilterCategory
            // 
            lblFilterCategory.AutoSize = true;
            lblFilterCategory.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblFilterCategory.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblFilterCategory.Location = new System.Drawing.Point(2, 57);
            lblFilterCategory.Name = "lblFilterCategory";
            lblFilterCategory.Size = new System.Drawing.Size(51, 13);
            lblFilterCategory.TabIndex = 7;
            lblFilterCategory.Text = "Category";
            // 
            // cmbFilterCategory
            // 
            cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbFilterCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbFilterCategory.FormattingEnabled = true;
            cmbFilterCategory.Location = new System.Drawing.Point(62, 52);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.Size = new System.Drawing.Size(140, 25);
            cmbFilterCategory.TabIndex = 8;
            cmbFilterCategory.SelectedIndexChanged += cmbFilterCategory_SelectedIndexChanged;
            // 
            // lblFilterSupplier
            // 
            lblFilterSupplier.AutoSize = true;
            lblFilterSupplier.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblFilterSupplier.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblFilterSupplier.Location = new System.Drawing.Point(216, 57);
            lblFilterSupplier.Name = "lblFilterSupplier";
            lblFilterSupplier.Size = new System.Drawing.Size(47, 13);
            lblFilterSupplier.TabIndex = 9;
            lblFilterSupplier.Text = "Supplier";
            // 
            // cmbFilterSupplier
            // 
            cmbFilterSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbFilterSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbFilterSupplier.FormattingEnabled = true;
            cmbFilterSupplier.Location = new System.Drawing.Point(270, 52);
            cmbFilterSupplier.Name = "cmbFilterSupplier";
            cmbFilterSupplier.Size = new System.Drawing.Size(140, 25);
            cmbFilterSupplier.TabIndex = 10;
            cmbFilterSupplier.SelectedIndexChanged += cmbFilterSupplier_SelectedIndexChanged;
            // 
            // btnExportCsv
            // 
            btnExportCsv.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExportCsv.BackColor = System.Drawing.Color.White;
            btnExportCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            btnExportCsv.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 210, 217);
            btnExportCsv.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 231, 235);
            btnExportCsv.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            btnExportCsv.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExportCsv.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnExportCsv.Location = new System.Drawing.Point(464, 48);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new System.Drawing.Size(90, 32);
            btnExportCsv.TabIndex = 12;
            btnExportCsv.Text = "Export CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;
            // 
            // btnExpiringSoon
            // 
            btnExpiringSoon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExpiringSoon.BackColor = System.Drawing.Color.White;
            btnExpiringSoon.Cursor = System.Windows.Forms.Cursors.Hand;
            btnExpiringSoon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 210, 217);
            btnExpiringSoon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 231, 235);
            btnExpiringSoon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            btnExpiringSoon.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            btnExpiringSoon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExpiringSoon.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnExpiringSoon.Location = new System.Drawing.Point(560, 48);
            btnExpiringSoon.Name = "btnExpiringSoon";
            btnExpiringSoon.Size = new System.Drawing.Size(128, 32);
            btnExpiringSoon.TabIndex = 11;
            btnExpiringSoon.Text = "Expiring soon";
            btnExpiringSoon.UseVisualStyleBackColor = false;
            btnExpiringSoon.Click += btnExpiringSoon_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblSearch.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblSearch.Location = new System.Drawing.Point(2, 95);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new System.Drawing.Size(42, 15);
            lblSearch.TabIndex = 13;
            lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSearch.Location = new System.Drawing.Point(62, 91);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Type product name...";
            txtSearch.Size = new System.Drawing.Size(626, 24);
            txtSearch.TabIndex = 14;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblDetailsTitle
            // 
            lblDetailsTitle.AutoSize = true;
            lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            lblDetailsTitle.Location = new System.Drawing.Point(16, 14);
            lblDetailsTitle.Name = "lblDetailsTitle";
            lblDetailsTitle.Size = new System.Drawing.Size(105, 20);
            lblDetailsTitle.TabIndex = 0;
            lblDetailsTitle.Text = "Product details";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblName.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblName.Location = new System.Drawing.Point(16, 44);
            lblName.Name = "lblName";
            lblName.Size = new System.Drawing.Size(34, 13);
            lblName.TabIndex = 1;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtName.Location = new System.Drawing.Point(16, 62);
            txtName.MaxLength = 100;
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(292, 25);
            txtName.TabIndex = 2;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblPrice.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblPrice.Location = new System.Drawing.Point(16, 90);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new System.Drawing.Size(29, 13);
            lblPrice.TabIndex = 3;
            lblPrice.Text = "Price";
            // 
            // numPrice
            // 
            numPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            numPrice.DecimalPlaces = 2;
            numPrice.Location = new System.Drawing.Point(16, 108);
            numPrice.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new System.Drawing.Size(136, 25);
            numPrice.TabIndex = 4;
            numPrice.ThousandsSeparator = true;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblStock.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblStock.Location = new System.Drawing.Point(172, 90);
            lblStock.Name = "lblStock";
            lblStock.Size = new System.Drawing.Size(63, 13);
            lblStock.TabIndex = 5;
            lblStock.Text = "Initial stock";
            // 
            // numStock
            // 
            numStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            numStock.Location = new System.Drawing.Point(172, 108);
            numStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numStock.Name = "numStock";
            numStock.Size = new System.Drawing.Size(136, 25);
            numStock.TabIndex = 6;
            numStock.ThousandsSeparator = true;
            // 
            // lblReorder
            // 
            lblReorder.AutoSize = true;
            lblReorder.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblReorder.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblReorder.Location = new System.Drawing.Point(16, 136);
            lblReorder.Name = "lblReorder";
            lblReorder.Size = new System.Drawing.Size(70, 13);
            lblReorder.TabIndex = 7;
            lblReorder.Text = "Reorder level";
            // 
            // numReorder
            // 
            numReorder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            numReorder.Location = new System.Drawing.Point(16, 154);
            numReorder.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numReorder.Name = "numReorder";
            numReorder.Size = new System.Drawing.Size(136, 25);
            numReorder.TabIndex = 8;
            numReorder.ThousandsSeparator = true;
            numReorder.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblExpiry
            // 
            lblExpiry.AutoSize = true;
            lblExpiry.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblExpiry.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblExpiry.Location = new System.Drawing.Point(172, 136);
            lblExpiry.Name = "lblExpiry";
            lblExpiry.Size = new System.Drawing.Size(82, 13);
            lblExpiry.TabIndex = 9;
            lblExpiry.Text = "Expiration date";
            // 
            // dtpExpiration
            // 
            dtpExpiration.Checked = false;
            dtpExpiration.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpExpiration.Location = new System.Drawing.Point(172, 154);
            dtpExpiration.Name = "dtpExpiration";
            dtpExpiration.ShowCheckBox = true;
            dtpExpiration.Size = new System.Drawing.Size(136, 25);
            dtpExpiration.TabIndex = 10;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblCategory.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblCategory.Location = new System.Drawing.Point(16, 182);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new System.Drawing.Size(51, 13);
            lblCategory.TabIndex = 11;
            lblCategory.Text = "Category";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new System.Drawing.Point(16, 200);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new System.Drawing.Size(136, 25);
            cmbCategory.TabIndex = 12;
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblSupplier.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblSupplier.Location = new System.Drawing.Point(172, 182);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new System.Drawing.Size(47, 13);
            lblSupplier.TabIndex = 13;
            lblSupplier.Text = "Supplier";
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new System.Drawing.Point(172, 200);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new System.Drawing.Size(136, 25);
            cmbSupplier.TabIndex = 14;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = System.Drawing.Color.FromArgb(14, 124, 134);
            btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(8, 85, 93);
            btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(10, 102, 112);
            btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnAdd.Location = new System.Drawing.Point(16, 236);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(104, 34);
            btnAdd.TabIndex = 15;
            btnAdd.Text = "Add as new";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = System.Drawing.Color.White;
            btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            btnUpdate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 210, 217);
            btnUpdate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 231, 235);
            btnUpdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            btnUpdate.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnUpdate.Location = new System.Drawing.Point(126, 236);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(124, 34);
            btnUpdate.TabIndex = 16;
            btnUpdate.Text = "Update selected";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = System.Drawing.Color.White;
            btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 231, 235);
            btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            btnClear.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClear.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnClear.Location = new System.Drawing.Point(256, 236);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(52, 34);
            btnClear.TabIndex = 17;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblStockTitle
            // 
            lblStockTitle.AutoSize = true;
            lblStockTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblStockTitle.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            lblStockTitle.Location = new System.Drawing.Point(16, 14);
            lblStockTitle.Name = "lblStockTitle";
            lblStockTitle.Size = new System.Drawing.Size(90, 20);
            lblStockTitle.TabIndex = 0;
            lblStockTitle.Text = "Stock in / out";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblQuantity.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblQuantity.Location = new System.Drawing.Point(16, 48);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new System.Drawing.Size(46, 13);
            lblQuantity.TabIndex = 1;
            lblQuantity.Text = "Quantity";
            // 
            // numQuantity
            // 
            numQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            numQuantity.Location = new System.Drawing.Point(16, 68);
            numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new System.Drawing.Size(292, 25);
            numQuantity.TabIndex = 2;
            numQuantity.ThousandsSeparator = true;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblReason.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblReason.Location = new System.Drawing.Point(16, 102);
            lblReason.Name = "lblReason";
            lblReason.Size = new System.Drawing.Size(41, 13);
            lblReason.TabIndex = 3;
            lblReason.Text = "Reason";
            // 
            // cboReason
            // 
            cboReason.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cboReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboReason.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cboReason.FormattingEnabled = true;
            cboReason.Items.AddRange(new object[] { "Default (restock / sale)", "Return", "Adjustment" });
            cboReason.Location = new System.Drawing.Point(16, 122);
            cboReason.Name = "cboReason";
            cboReason.Size = new System.Drawing.Size(292, 25);
            cboReason.TabIndex = 4;
            // 
            // btnStockIn
            // 
            btnStockIn.BackColor = System.Drawing.Color.FromArgb(14, 124, 134);
            btnStockIn.Cursor = System.Windows.Forms.Cursors.Hand;
            btnStockIn.FlatAppearance.BorderSize = 0;
            btnStockIn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(8, 85, 93);
            btnStockIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(10, 102, 112);
            btnStockIn.ForeColor = System.Drawing.Color.White;
            btnStockIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStockIn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnStockIn.Location = new System.Drawing.Point(16, 162);
            btnStockIn.Name = "btnStockIn";
            btnStockIn.Size = new System.Drawing.Size(143, 34);
            btnStockIn.TabIndex = 5;
            btnStockIn.Text = "Stock in (+)";
            btnStockIn.UseVisualStyleBackColor = false;
            btnStockIn.Click += btnStockIn_Click;
            // 
            // btnStockOut
            // 
            btnStockOut.BackColor = System.Drawing.Color.White;
            btnStockOut.Cursor = System.Windows.Forms.Cursors.Hand;
            btnStockOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 210, 217);
            btnStockOut.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 231, 235);
            btnStockOut.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            btnStockOut.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            btnStockOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStockOut.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnStockOut.Location = new System.Drawing.Point(165, 162);
            btnStockOut.Name = "btnStockOut";
            btnStockOut.Size = new System.Drawing.Size(143, 34);
            btnStockOut.TabIndex = 6;
            btnStockOut.Text = "Stock out (-)";
            btnStockOut.UseVisualStyleBackColor = false;
            btnStockOut.Click += btnStockOut_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnDelete.BackColor = System.Drawing.Color.White;
            btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 180, 174);
            btnDelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 214, 210);
            btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 237, 235);
            btnDelete.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnDelete.Location = new System.Drawing.Point(16, 520);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(324, 36);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete selected product";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // statusStrip
            // 
            statusStrip.BackColor = System.Drawing.Color.White;
            statusStrip.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { lblStatus });
            statusStrip.Location = new System.Drawing.Point(0, 678);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new System.Drawing.Size(1060, 22);
            statusStrip.SizingGrip = false;
            statusStrip.TabIndex = 2;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(1045, 17);
            lblStatus.Spring = true;
            lblStatus.Text = "Ready";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            ClientSize = new System.Drawing.Size(1060, 700);
            Controls.Add(panelContent);
            Controls.Add(panelHeader);
            Controls.Add(statusStrip);
            Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(960, 720);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Store Inventory System";
            FormClosing += MainForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)gridProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)numReorder).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            panelHeader.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            panelToolbar.ResumeLayout(false);
            cardGrid.ResumeLayout(false);
            panelSide.ResumeLayout(false);
            cardDetails.ResumeLayout(false);
            cardStock.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            panelToolbar.PerformLayout();
            cardDetails.PerformLayout();
            cardStock.PerformLayout();
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnSuppliers;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.CheckBox chkLowOnly;
        private System.Windows.Forms.Panel pnlLowSwatch;
        private System.Windows.Forms.Label lblLowLegend;
        private System.Windows.Forms.Panel pnlOutSwatch;
        private System.Windows.Forms.Label lblOutLegend;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Label lblFilterCategory;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.Label lblFilterSupplier;
        private System.Windows.Forms.ComboBox cmbFilterSupplier;
        private System.Windows.Forms.Button btnExpiringSoon;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel cardGrid;
        private System.Windows.Forms.DataGridView gridProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReorder;
        private System.Windows.Forms.Panel panelSide;
        private System.Windows.Forms.Panel cardDetails;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown numStock;
        private System.Windows.Forms.Label lblReorder;
        private System.Windows.Forms.NumericUpDown numReorder;
        private System.Windows.Forms.Label lblExpiry;
        private System.Windows.Forms.DateTimePicker dtpExpiration;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel cardStock;
        private System.Windows.Forms.Label lblStockTitle;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.ComboBox cboReason;
        private System.Windows.Forms.Button btnStockIn;
        private System.Windows.Forms.Button btnStockOut;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
    }
}
