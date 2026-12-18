using Store_inventory_system.BLL.Services;
using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.WinForms
{
    public partial class UsersForm : Form
    {
        private readonly IAuthService _authService = null!;

        // Designer only
        public UsersForm()
        {
            InitializeComponent();
        }

        public UsersForm(IAuthService authService) : this()
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            cboRole.DataSource = Enum.GetValues<UserRole>();
            cboRole.SelectedItem = UserRole.Staff;
            LoadUsers();
        }

        private void LoadUsers()
        {
            gridUsers.DataSource = _authService.GetAllUsers()
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    Role = u.Role.ToString(),
                    CreatedAt = u.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
                })
                .ToList();
        }

        private int? GetSelectedUserId()
        {
            if (gridUsers.CurrentRow?.Cells["Id"].Value is int id)
                return id;
            return null;
        }

        private void gridUsers_SelectionChanged(object? sender, EventArgs e)
        {
            if (gridUsers.CurrentRow?.Cells["Role"].Value is string roleText &&
                Enum.TryParse<UserRole>(roleText, out var role))
            {
                cboRole.SelectedItem = role;
            }
        }

        private void btnAddUser_Click(object? sender, EventArgs e)
        {
            try
            {
                var role = cboRole.SelectedItem is UserRole r ? r : UserRole.Staff;
                _authService.CreateUser(txtUsername.Text, txtPassword.Text, role);
                txtUsername.Clear();
                txtPassword.Clear();
                LoadUsers();
                MessageBox.Show("User created successfully.", "User Management",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cannot create user",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdateRole_Click(object? sender, EventArgs e)
        {
            var id = GetSelectedUserId();
            if (!id.HasValue) return;

            try
            {
                var role = cboRole.SelectedItem is UserRole r ? r : UserRole.Staff;
                _authService.UpdateUserRole(id.Value, role);
                LoadUsers();
                MessageBox.Show("Role updated.", "User Management",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cannot update role",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnResetPassword_Click(object? sender, EventArgs e)
        {
            var id = GetSelectedUserId();
            if (!id.HasValue) return;

            try
            {
                _authService.ResetPassword(id.Value, txtPassword.Text);
                txtPassword.Clear();
                MessageBox.Show("Password reset successfully.", "User Management",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cannot reset password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteUser_Click(object? sender, EventArgs e)
        {
            var id = GetSelectedUserId();
            if (!id.HasValue) return;

            var username = gridUsers.CurrentRow?.Cells["Username"].Value?.ToString() ?? "";
            var confirm = MessageBox.Show(
                $"Delete user '{username}'?",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _authService.DeleteUser(id.Value);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cannot delete user",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
