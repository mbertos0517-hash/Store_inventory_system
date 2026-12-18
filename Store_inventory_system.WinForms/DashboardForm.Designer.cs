#nullable disable
namespace Store_inventory_system.WinForms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelHeader = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblCurrency = new System.Windows.Forms.Label();
            cmbCurrency = new System.Windows.Forms.ComboBox();
            btnRefresh = new System.Windows.Forms.Button();
            cardTotalProducts = new System.Windows.Forms.Panel();
            lblTotalProductsTitle = new System.Windows.Forms.Label();
            lblTotalProductsVal = new System.Windows.Forms.Label();
            cardTotalUnits = new System.Windows.Forms.Panel();
            lblTotalUnitsTitle = new System.Windows.Forms.Label();
            lblTotalUnitsVal = new System.Windows.Forms.Label();
            cardTotalValue = new System.Windows.Forms.Panel();
            lblTotalValueTitle = new System.Windows.Forms.Label();
            lblTotalValueVal = new System.Windows.Forms.Label();
            lblExchangeNote = new System.Windows.Forms.Label();
            cardLowStock = new System.Windows.Forms.Panel();
            lblLowStockTitle = new System.Windows.Forms.Label();
            lblLowStockVal = new System.Windows.Forms.Label();
            cardOutOfStock = new System.Windows.Forms.Panel();
            lblOutOfStockTitle = new System.Windows.Forms.Label();
            lblOutOfStockVal = new System.Windows.Forms.Label();
            cardExpiring = new System.Windows.Forms.Panel();
            lblExpiringTitle = new System.Windows.Forms.Label();
            lblExpiringVal = new System.Windows.Forms.Label();
            panelHeader.SuspendLayout();
            cardTotalProducts.SuspendLayout();
            cardTotalUnits.SuspendLayout();
            cardTotalValue.SuspendLayout();
            cardLowStock.SuspendLayout();
            cardOutOfStock.SuspendLayout();
            cardExpiring.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = System.Drawing.Color.FromArgb(11, 79, 92);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblCurrency);
            panelHeader.Controls.Add(cmbCurrency);
            panelHeader.Controls.Add(btnRefresh);
            panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            panelHeader.Location = new System.Drawing.Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new System.Drawing.Size(640, 56);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(230, 24);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Inventory Valuation Dashboard";
            // 
            // lblCurrency
            // 
            lblCurrency.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblCurrency.AutoSize = true;
            lblCurrency.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblCurrency.ForeColor = System.Drawing.Color.FromArgb(184, 220, 226);
            lblCurrency.Location = new System.Drawing.Point(378, 20);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new System.Drawing.Size(55, 15);
            lblCurrency.TabIndex = 2;
            lblCurrency.Text = "Currency:";
            // 
            // cmbCurrency
            // 
            cmbCurrency.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCurrency.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbCurrency.FormattingEnabled = true;
            cmbCurrency.Items.AddRange(new object[] { "PHP", "USD", "EUR", "JPY", "GBP" });
            cmbCurrency.Location = new System.Drawing.Point(438, 16);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new System.Drawing.Size(80, 24);
            cmbCurrency.TabIndex = 3;
            cmbCurrency.SelectedIndexChanged += cmbCurrency_SelectedIndexChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnRefresh.BackColor = System.Drawing.Color.White;
            btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = System.Drawing.Color.FromArgb(11, 79, 92);
            btnRefresh.Location = new System.Drawing.Point(530, 13);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(90, 30);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // cardTotalProducts
            // 
            cardTotalProducts.BackColor = System.Drawing.Color.White;
            cardTotalProducts.Controls.Add(lblTotalProductsTitle);
            cardTotalProducts.Controls.Add(lblTotalProductsVal);
            cardTotalProducts.Location = new System.Drawing.Point(20, 76);
            cardTotalProducts.Name = "cardTotalProducts";
            cardTotalProducts.Size = new System.Drawing.Size(190, 100);
            cardTotalProducts.TabIndex = 1;
            // 
            // lblTotalProductsTitle
            // 
            lblTotalProductsTitle.AutoSize = true;
            lblTotalProductsTitle.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblTotalProductsTitle.Location = new System.Drawing.Point(16, 16);
            lblTotalProductsTitle.Name = "lblTotalProductsTitle";
            lblTotalProductsTitle.Size = new System.Drawing.Size(94, 15);
            lblTotalProductsTitle.TabIndex = 0;
            lblTotalProductsTitle.Text = "Distinct Products";
            // 
            // lblTotalProductsVal
            // 
            lblTotalProductsVal.AutoSize = true;
            lblTotalProductsVal.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblTotalProductsVal.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            lblTotalProductsVal.Location = new System.Drawing.Point(14, 42);
            lblTotalProductsVal.Name = "lblTotalProductsVal";
            lblTotalProductsVal.Size = new System.Drawing.Size(34, 40);
            lblTotalProductsVal.TabIndex = 1;
            lblTotalProductsVal.Text = "0";
            // 
            // cardTotalUnits
            // 
            cardTotalUnits.BackColor = System.Drawing.Color.White;
            cardTotalUnits.Controls.Add(lblTotalUnitsTitle);
            cardTotalUnits.Controls.Add(lblTotalUnitsVal);
            cardTotalUnits.Location = new System.Drawing.Point(225, 76);
            cardTotalUnits.Name = "cardTotalUnits";
            cardTotalUnits.Size = new System.Drawing.Size(190, 100);
            cardTotalUnits.TabIndex = 2;
            // 
            // lblTotalUnitsTitle
            // 
            lblTotalUnitsTitle.AutoSize = true;
            lblTotalUnitsTitle.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblTotalUnitsTitle.Location = new System.Drawing.Point(16, 16);
            lblTotalUnitsTitle.Name = "lblTotalUnitsTitle";
            lblTotalUnitsTitle.Size = new System.Drawing.Size(102, 15);
            lblTotalUnitsTitle.TabIndex = 0;
            lblTotalUnitsTitle.Text = "Total Units in Stock";
            // 
            // lblTotalUnitsVal
            // 
            lblTotalUnitsVal.AutoSize = true;
            lblTotalUnitsVal.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblTotalUnitsVal.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            lblTotalUnitsVal.Location = new System.Drawing.Point(14, 42);
            lblTotalUnitsVal.Name = "lblTotalUnitsVal";
            lblTotalUnitsVal.Size = new System.Drawing.Size(34, 40);
            lblTotalUnitsVal.TabIndex = 1;
            lblTotalUnitsVal.Text = "0";
            // 
            // cardTotalValue
            // 
            cardTotalValue.BackColor = System.Drawing.Color.White;
            cardTotalValue.Controls.Add(lblTotalValueTitle);
            cardTotalValue.Controls.Add(lblTotalValueVal);
            cardTotalValue.Controls.Add(lblExchangeNote);
            cardTotalValue.Location = new System.Drawing.Point(430, 76);
            cardTotalValue.Name = "cardTotalValue";
            cardTotalValue.Size = new System.Drawing.Size(190, 100);
            cardTotalValue.TabIndex = 3;
            // 
            // lblTotalValueTitle
            // 
            lblTotalValueTitle.AutoSize = true;
            lblTotalValueTitle.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblTotalValueTitle.Location = new System.Drawing.Point(16, 16);
            lblTotalValueTitle.Name = "lblTotalValueTitle";
            lblTotalValueTitle.Size = new System.Drawing.Size(113, 15);
            lblTotalValueTitle.TabIndex = 0;
            lblTotalValueTitle.Text = "Total Inventory Value";
            // 
            // lblTotalValueVal
            // 
            lblTotalValueVal.AutoSize = true;
            lblTotalValueVal.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblTotalValueVal.ForeColor = System.Drawing.Color.FromArgb(14, 124, 134);
            lblTotalValueVal.Location = new System.Drawing.Point(14, 42);
            lblTotalValueVal.Name = "lblTotalValueVal";
            lblTotalValueVal.Size = new System.Drawing.Size(74, 31);
            lblTotalValueVal.TabIndex = 1;
            lblTotalValueVal.Text = "₱0.00";
            // 
            // lblExchangeNote
            // 
            lblExchangeNote.AutoSize = true;
            lblExchangeNote.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblExchangeNote.ForeColor = System.Drawing.Color.FromArgb(120, 130, 142);
            lblExchangeNote.Location = new System.Drawing.Point(16, 76);
            lblExchangeNote.Name = "lblExchangeNote";
            lblExchangeNote.Size = new System.Drawing.Size(96, 12);
            lblExchangeNote.TabIndex = 2;
            lblExchangeNote.Text = "Base currency: PHP";
            // 
            // cardLowStock
            // 
            cardLowStock.BackColor = System.Drawing.Color.FromArgb(255, 243, 176);
            cardLowStock.Controls.Add(lblLowStockTitle);
            cardLowStock.Controls.Add(lblLowStockVal);
            cardLowStock.Location = new System.Drawing.Point(20, 192);
            cardLowStock.Name = "cardLowStock";
            cardLowStock.Size = new System.Drawing.Size(190, 100);
            cardLowStock.TabIndex = 4;
            // 
            // lblLowStockTitle
            // 
            lblLowStockTitle.AutoSize = true;
            lblLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblLowStockTitle.Location = new System.Drawing.Point(16, 16);
            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Size = new System.Drawing.Size(89, 15);
            lblLowStockTitle.TabIndex = 0;
            lblLowStockTitle.Text = "Low Stock Items";
            // 
            // lblLowStockVal
            // 
            lblLowStockVal.AutoSize = true;
            lblLowStockVal.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblLowStockVal.ForeColor = System.Drawing.Color.FromArgb(133, 77, 14);
            lblLowStockVal.Location = new System.Drawing.Point(14, 42);
            lblLowStockVal.Name = "lblLowStockVal";
            lblLowStockVal.Size = new System.Drawing.Size(34, 40);
            lblLowStockVal.TabIndex = 1;
            lblLowStockVal.Text = "0";
            // 
            // cardOutOfStock
            // 
            cardOutOfStock.BackColor = System.Drawing.Color.FromArgb(255, 199, 199);
            cardOutOfStock.Controls.Add(lblOutOfStockTitle);
            cardOutOfStock.Controls.Add(lblOutOfStockVal);
            cardOutOfStock.Location = new System.Drawing.Point(225, 192);
            cardOutOfStock.Name = "cardOutOfStock";
            cardOutOfStock.Size = new System.Drawing.Size(190, 100);
            cardOutOfStock.TabIndex = 5;
            // 
            // lblOutOfStockTitle
            // 
            lblOutOfStockTitle.AutoSize = true;
            lblOutOfStockTitle.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblOutOfStockTitle.Location = new System.Drawing.Point(16, 16);
            lblOutOfStockTitle.Name = "lblOutOfStockTitle";
            lblOutOfStockTitle.Size = new System.Drawing.Size(96, 15);
            lblOutOfStockTitle.TabIndex = 0;
            lblOutOfStockTitle.Text = "Out of Stock Items";
            // 
            // lblOutOfStockVal
            // 
            lblOutOfStockVal.AutoSize = true;
            lblOutOfStockVal.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblOutOfStockVal.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            lblOutOfStockVal.Location = new System.Drawing.Point(14, 42);
            lblOutOfStockVal.Name = "lblOutOfStockVal";
            lblOutOfStockVal.Size = new System.Drawing.Size(34, 40);
            lblOutOfStockVal.TabIndex = 1;
            lblOutOfStockVal.Text = "0";
            // 
            // cardExpiring
            // 
            cardExpiring.BackColor = System.Drawing.Color.White;
            cardExpiring.Controls.Add(lblExpiringTitle);
            cardExpiring.Controls.Add(lblExpiringVal);
            cardExpiring.Location = new System.Drawing.Point(430, 192);
            cardExpiring.Name = "cardExpiring";
            cardExpiring.Size = new System.Drawing.Size(190, 100);
            cardExpiring.TabIndex = 6;
            // 
            // lblExpiringTitle
            // 
            lblExpiringTitle.AutoSize = true;
            lblExpiringTitle.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblExpiringTitle.Location = new System.Drawing.Point(16, 16);
            lblExpiringTitle.Name = "lblExpiringTitle";
            lblExpiringTitle.Size = new System.Drawing.Size(102, 15);
            lblExpiringTitle.TabIndex = 0;
            lblExpiringTitle.Text = "Expiring Soon (7-30d)";
            // 
            // lblExpiringVal
            // 
            lblExpiringVal.AutoSize = true;
            lblExpiringVal.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblExpiringVal.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            lblExpiringVal.Location = new System.Drawing.Point(14, 42);
            lblExpiringVal.Name = "lblExpiringVal";
            lblExpiringVal.Size = new System.Drawing.Size(34, 40);
            lblExpiringVal.TabIndex = 1;
            lblExpiringVal.Text = "0";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            ClientSize = new System.Drawing.Size(640, 316);
            Controls.Add(cardExpiring);
            Controls.Add(cardOutOfStock);
            Controls.Add(cardLowStock);
            Controls.Add(cardTotalValue);
            Controls.Add(cardTotalUnits);
            Controls.Add(cardTotalProducts);
            Controls.Add(panelHeader);
            Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DashboardForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Inventory Valuation Dashboard";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            cardTotalProducts.ResumeLayout(false);
            cardTotalProducts.PerformLayout();
            cardTotalUnits.ResumeLayout(false);
            cardTotalUnits.PerformLayout();
            cardTotalValue.ResumeLayout(false);
            cardTotalValue.PerformLayout();
            cardLowStock.ResumeLayout(false);
            cardLowStock.PerformLayout();
            cardOutOfStock.ResumeLayout(false);
            cardOutOfStock.PerformLayout();
            cardExpiring.ResumeLayout(false);
            cardExpiring.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel cardTotalProducts;
        private System.Windows.Forms.Label lblTotalProductsTitle;
        private System.Windows.Forms.Label lblTotalProductsVal;
        private System.Windows.Forms.Panel cardTotalUnits;
        private System.Windows.Forms.Label lblTotalUnitsTitle;
        private System.Windows.Forms.Label lblTotalUnitsVal;
        private System.Windows.Forms.Panel cardTotalValue;
        private System.Windows.Forms.Label lblTotalValueTitle;
        private System.Windows.Forms.Label lblTotalValueVal;
        private System.Windows.Forms.Label lblExchangeNote;
        private System.Windows.Forms.Panel cardLowStock;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.Label lblLowStockVal;
        private System.Windows.Forms.Panel cardOutOfStock;
        private System.Windows.Forms.Label lblOutOfStockTitle;
        private System.Windows.Forms.Label lblOutOfStockVal;
        private System.Windows.Forms.Panel cardExpiring;
        private System.Windows.Forms.Label lblExpiringTitle;
        private System.Windows.Forms.Label lblExpiringVal;
    }
}
