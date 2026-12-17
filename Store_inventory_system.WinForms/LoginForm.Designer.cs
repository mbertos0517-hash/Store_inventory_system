#nullable disable
namespace Store_inventory_system.WinForms
{
    partial class LoginForm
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
            lblSubtitle = new System.Windows.Forms.Label();
            cardLogin = new System.Windows.Forms.Panel();
            lblUsername = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            lblError = new System.Windows.Forms.Label();
            btnLogin = new System.Windows.Forms.Button();
            btnExit = new System.Windows.Forms.Button();
            panelHeader.SuspendLayout();
            cardLogin.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = System.Drawing.Color.FromArgb(11, 79, 92);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            panelHeader.Location = new System.Drawing.Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new System.Drawing.Size(380, 68);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(134, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Store Inventory";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(184, 220, 226);
            lblSubtitle.Location = new System.Drawing.Point(22, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(173, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Sign in with Admin or Staff account";
            // 
            // cardLogin
            // 
            cardLogin.BackColor = System.Drawing.Color.White;
            cardLogin.Controls.Add(lblUsername);
            cardLogin.Controls.Add(txtUsername);
            cardLogin.Controls.Add(lblPassword);
            cardLogin.Controls.Add(txtPassword);
            cardLogin.Controls.Add(lblError);
            cardLogin.Controls.Add(btnLogin);
            cardLogin.Controls.Add(btnExit);
            cardLogin.Location = new System.Drawing.Point(20, 84);
            cardLogin.Name = "cardLogin";
            cardLogin.Size = new System.Drawing.Size(340, 224);
            cardLogin.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblUsername.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblUsername.Location = new System.Drawing.Point(24, 20);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(58, 15);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUsername.Location = new System.Drawing.Point(24, 38);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(292, 24);
            txtUsername.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblPassword.ForeColor = System.Drawing.Color.FromArgb(91, 102, 114);
            lblPassword.Location = new System.Drawing.Point(24, 74);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(56, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPassword.Location = new System.Drawing.Point(24, 92);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new System.Drawing.Size(292, 24);
            txtPassword.TabIndex = 3;
            // 
            // lblError
            // 
            lblError.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            lblError.Location = new System.Drawing.Point(24, 124);
            lblError.Name = "lblError";
            lblError.Size = new System.Drawing.Size(292, 28);
            lblError.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = System.Drawing.Color.FromArgb(14, 124, 134);
            btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.Location = new System.Drawing.Point(24, 164);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(190, 36);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Sign in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = System.Drawing.Color.White;
            btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            btnExit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 210, 217);
            btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnExit.ForeColor = System.Drawing.Color.FromArgb(31, 42, 55);
            btnExit.Location = new System.Drawing.Point(222, 164);
            btnExit.Name = "btnExit";
            btnExit.Size = new System.Drawing.Size(94, 36);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(243, 245, 247);
            CancelButton = btnExit;
            ClientSize = new System.Drawing.Size(380, 328);
            Controls.Add(cardLogin);
            Controls.Add(panelHeader);
            Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Sign in - Store Inventory System";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            cardLogin.ResumeLayout(false);
            cardLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel cardLogin;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnExit;
    }
}
