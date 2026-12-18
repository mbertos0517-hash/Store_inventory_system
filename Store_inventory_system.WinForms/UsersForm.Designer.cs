#nullable disable
namespace Store_inventory_system.WinForms
{
    partial class UsersForm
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
            gridUsers = new System.Windows.Forms.DataGridView();
            lblUsername = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            lblRole = new System.Windows.Forms.Label();
            cboRole = new System.Windows.Forms.ComboBox();
            btnAddUser = new System.Windows.Forms.Button();
            btnUpdateRole = new System.Windows.Forms.Button();
            btnResetPassword = new System.Windows.Forms.Button();
            btnDeleteUser = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)gridUsers).BeginInit();
            SuspendLayout();
            // 
            // gridUsers
            // 
            gridUsers.AllowUserToAddRows = false;
            gridUsers.AllowUserToDeleteRows = false;
            gridUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            gridUsers.BackgroundColor = System.Drawing.Color.White;
            gridUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            gridUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridUsers.Location = new System.Drawing.Point(16, 16);
            gridUsers.MultiSelect = false;
            gridUsers.Name = "gridUsers";
            gridUsers.ReadOnly = true;
            gridUsers.RowHeadersVisible = false;
            gridUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            gridUsers.Size = new System.Drawing.Size(540, 260);
            gridUsers.TabIndex = 0;
            gridUsers.SelectionChanged += gridUsers_SelectionChanged;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new System.Drawing.Point(16, 294);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(60, 15);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new System.Drawing.Point(16, 312);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(170, 23);
            txtUsername.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(198, 294);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(110, 15);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password / New pass";
            // 
            // txtPassword
            // 
            txtPassword.Location = new System.Drawing.Point(198, 312);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(180, 23);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new System.Drawing.Point(390, 294);
            lblRole.Name = "lblRole";
            lblRole.Size = new System.Drawing.Size(30, 15);
            lblRole.TabIndex = 5;
            lblRole.Text = "Role";
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboRole.FormattingEnabled = true;
            cboRole.Location = new System.Drawing.Point(390, 312);
            cboRole.Name = "cboRole";
            cboRole.Size = new System.Drawing.Size(166, 23);
            cboRole.TabIndex = 6;
            // 
            // btnAddUser
            // 
            btnAddUser.BackColor = System.Drawing.Color.FromArgb(14, 124, 134);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddUser.ForeColor = System.Drawing.Color.White;
            btnAddUser.Location = new System.Drawing.Point(16, 352);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new System.Drawing.Size(124, 34);
            btnAddUser.TabIndex = 7;
            btnAddUser.Text = "Add user";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // btnUpdateRole
            // 
            btnUpdateRole.Location = new System.Drawing.Point(150, 352);
            btnUpdateRole.Name = "btnUpdateRole";
            btnUpdateRole.Size = new System.Drawing.Size(124, 34);
            btnUpdateRole.TabIndex = 8;
            btnUpdateRole.Text = "Update role";
            btnUpdateRole.UseVisualStyleBackColor = true;
            btnUpdateRole.Click += btnUpdateRole_Click;
            // 
            // btnResetPassword
            // 
            btnResetPassword.Location = new System.Drawing.Point(284, 352);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new System.Drawing.Size(136, 34);
            btnResetPassword.TabIndex = 9;
            btnResetPassword.Text = "Reset password";
            btnResetPassword.UseVisualStyleBackColor = true;
            btnResetPassword.Click += btnResetPassword_Click;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            btnDeleteUser.Location = new System.Drawing.Point(430, 352);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new System.Drawing.Size(126, 34);
            btnDeleteUser.TabIndex = 10;
            btnDeleteUser.Text = "Delete user";
            btnDeleteUser.UseVisualStyleBackColor = true;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // UsersForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            ClientSize = new System.Drawing.Size(572, 404);
            Controls.Add(btnDeleteUser);
            Controls.Add(btnResetPassword);
            Controls.Add(btnUpdateRole);
            Controls.Add(btnAddUser);
            Controls.Add(cboRole);
            Controls.Add(lblRole);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(gridUsers);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UsersForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Manage Users";
            ((System.ComponentModel.ISupportInitialize)gridUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView gridUsers;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnUpdateRole;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Button btnDeleteUser;
    }
}
