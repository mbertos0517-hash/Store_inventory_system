#nullable disable
namespace Store_inventory_system.WinForms
{
    partial class SuppliersForm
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
            gridSuppliers = new System.Windows.Forms.DataGridView();
            colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colContact = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblName = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            lblContact = new System.Windows.Forms.Label();
            txtContact = new System.Windows.Forms.TextBox();
            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)gridSuppliers).BeginInit();
            SuspendLayout();
            // 
            // gridSuppliers
            // 
            gridSuppliers.AllowUserToAddRows = false;
            gridSuppliers.AllowUserToDeleteRows = false;
            gridSuppliers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            gridSuppliers.BackgroundColor = System.Drawing.Color.White;
            gridSuppliers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            gridSuppliers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridSuppliers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colName, colContact });
            gridSuppliers.Location = new System.Drawing.Point(16, 16);
            gridSuppliers.MultiSelect = false;
            gridSuppliers.Name = "gridSuppliers";
            gridSuppliers.ReadOnly = true;
            gridSuppliers.RowHeadersVisible = false;
            gridSuppliers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            gridSuppliers.Size = new System.Drawing.Size(520, 230);
            gridSuppliers.TabIndex = 0;
            gridSuppliers.SelectionChanged += gridSuppliers_SelectionChanged;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.FillWeight = 15F;
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colName
            // 
            colName.DataPropertyName = "Name";
            colName.FillWeight = 45F;
            colName.HeaderText = "Supplier Name";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colContact
            // 
            colContact.DataPropertyName = "ContactName";
            colContact.FillWeight = 40F;
            colContact.HeaderText = "Contact Info";
            colContact.Name = "colContact";
            colContact.ReadOnly = true;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new System.Drawing.Point(16, 260);
            lblName.Name = "lblName";
            lblName.Size = new System.Drawing.Size(85, 15);
            lblName.TabIndex = 1;
            lblName.Text = "Supplier name";
            // 
            // txtName
            // 
            txtName.Location = new System.Drawing.Point(16, 278);
            txtName.MaxLength = 100;
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(250, 23);
            txtName.TabIndex = 2;
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Location = new System.Drawing.Point(282, 260);
            lblContact.Name = "lblContact";
            lblContact.Size = new System.Drawing.Size(70, 15);
            lblContact.TabIndex = 3;
            lblContact.Text = "Contact info";
            // 
            // txtContact
            // 
            txtContact.Location = new System.Drawing.Point(282, 278);
            txtContact.MaxLength = 100;
            txtContact.Name = "txtContact";
            txtContact.Size = new System.Drawing.Size(254, 23);
            txtContact.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = System.Drawing.Color.FromArgb(14, 124, 134);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Location = new System.Drawing.Point(16, 314);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(120, 34);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new System.Drawing.Point(148, 314);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(120, 34);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            btnDelete.Location = new System.Drawing.Point(280, 314);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(120, 34);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new System.Drawing.Point(412, 314);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(124, 34);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblStatus.Location = new System.Drawing.Point(16, 358);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(39, 15);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Ready";
            // 
            // SuppliersForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            ClientSize = new System.Drawing.Size(552, 388);
            Controls.Add(lblStatus);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtContact);
            Controls.Add(lblContact);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(gridSuppliers);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SuppliersForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Manage Suppliers";
            ((System.ComponentModel.ISupportInitialize)gridSuppliers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView gridSuppliers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContact;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblStatus;
    }
}
