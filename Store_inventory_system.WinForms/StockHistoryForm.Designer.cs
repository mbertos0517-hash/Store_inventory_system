#nullable disable
namespace Store_inventory_system.WinForms
{
    partial class StockHistoryForm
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
            cardGrid = new System.Windows.Forms.Panel();
            gridHistory = new System.Windows.Forms.DataGridView();
            colWhen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colChange = new System.Windows.Forms.DataGridViewTextBoxColumn();
            panelTop = new System.Windows.Forms.Panel();
            chkSelectedOnly = new System.Windows.Forms.CheckBox();
            lblSummary = new System.Windows.Forms.Label();
            btnExportHistoryCsv = new System.Windows.Forms.Button();
            cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridHistory).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // cardGrid
            // 
            cardGrid.BackColor = System.Drawing.Color.White;
            cardGrid.Controls.Add(gridHistory);
            cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            cardGrid.Location = new System.Drawing.Point(16, 52);
            cardGrid.Name = "cardGrid";
            cardGrid.Size = new System.Drawing.Size(608, 332);
            cardGrid.TabIndex = 1;
            // 
            // gridHistory
            // 
            gridHistory.AllowUserToAddRows = false;
            gridHistory.AllowUserToDeleteRows = false;
            gridHistory.AllowUserToResizeRows = false;
            gridHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            gridHistory.BackgroundColor = System.Drawing.Color.White;
            gridHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            gridHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            gridHistory.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(247, 249, 250);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(247, 249, 250);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            gridHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridHistory.ColumnHeadersHeight = 40;
            gridHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colWhen, colProduct, colReason, colChange });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(214, 238, 240);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            gridHistory.DefaultCellStyle = dataGridViewCellStyle2;
            gridHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            gridHistory.EnableHeadersVisualStyles = false;
            gridHistory.GridColor = System.Drawing.Color.FromArgb(232, 236, 239);
            gridHistory.Location = new System.Drawing.Point(0, 0);
            gridHistory.MultiSelect = false;
            gridHistory.Name = "gridHistory";
            gridHistory.ReadOnly = true;
            gridHistory.RowHeadersVisible = false;
            gridHistory.RowTemplate.Height = 34;
            gridHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            gridHistory.Size = new System.Drawing.Size(608, 332);
            gridHistory.TabIndex = 0;
            // 
            // colWhen
            // 
            colWhen.DataPropertyName = "When";
            colWhen.FillWeight = 30F;
            colWhen.HeaderText = "When";
            colWhen.Name = "colWhen";
            colWhen.ReadOnly = true;
            // 
            // colProduct
            // 
            colProduct.DataPropertyName = "Product";
            colProduct.FillWeight = 38F;
            colProduct.HeaderText = "Product";
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            // 
            // colReason
            // 
            colReason.DataPropertyName = "Reason";
            colReason.FillWeight = 18F;
            colReason.HeaderText = "Reason";
            colReason.Name = "colReason";
            colReason.ReadOnly = true;
            // 
            // colChange
            // 
            colChange.DataPropertyName = "Change";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            colChange.DefaultCellStyle = dataGridViewCellStyle3;
            colChange.FillWeight = 14F;
            colChange.HeaderText = "Change";
            colChange.Name = "colChange";
            colChange.ReadOnly = true;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(chkSelectedOnly);
            panelTop.Controls.Add(lblSummary);
            panelTop.Controls.Add(btnExportHistoryCsv);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(16, 16);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(608, 36);
            panelTop.TabIndex = 0;
            // 
            // chkSelectedOnly
            // 
            chkSelectedOnly.AutoSize = true;
            chkSelectedOnly.Cursor = System.Windows.Forms.Cursors.Hand;
            chkSelectedOnly.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            chkSelectedOnly.Location = new System.Drawing.Point(2, 6);
            chkSelectedOnly.Name = "chkSelectedOnly";
            chkSelectedOnly.Size = new System.Drawing.Size(120, 19);
            chkSelectedOnly.TabIndex = 0;
            chkSelectedOnly.Text = "Selected product";
            chkSelectedOnly.UseVisualStyleBackColor = true;
            chkSelectedOnly.CheckedChanged += chkSelectedOnly_CheckedChanged;
            // 
            // lblSummary
            // 
            lblSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblSummary.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblSummary.Location = new System.Drawing.Point(248, 7);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new System.Drawing.Size(250, 17);
            lblSummary.TabIndex = 1;
            lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnExportHistoryCsv
            // 
            btnExportHistoryCsv.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExportHistoryCsv.BackColor = System.Drawing.Color.White;
            btnExportHistoryCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            btnExportHistoryCsv.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 210, 217);
            btnExportHistoryCsv.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 231, 235);
            btnExportHistoryCsv.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            btnExportHistoryCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExportHistoryCsv.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnExportHistoryCsv.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            btnExportHistoryCsv.Location = new System.Drawing.Point(508, 2);
            btnExportHistoryCsv.Name = "btnExportHistoryCsv";
            btnExportHistoryCsv.Size = new System.Drawing.Size(100, 28);
            btnExportHistoryCsv.TabIndex = 2;
            btnExportHistoryCsv.Text = "Export CSV";
            btnExportHistoryCsv.UseVisualStyleBackColor = false;
            btnExportHistoryCsv.Click += btnExportHistoryCsv_Click;
            // 
            // StockHistoryForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            ClientSize = new System.Drawing.Size(640, 400);
            Controls.Add(cardGrid);
            Controls.Add(panelTop);
            Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(520, 320);
            Name = "StockHistoryForm";
            Padding = new System.Windows.Forms.Padding(16);
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Stock history";
            cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridHistory).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel cardGrid;
        private System.Windows.Forms.DataGridView gridHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReason;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChange;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.CheckBox chkSelectedOnly;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Button btnExportHistoryCsv;
    }
}
