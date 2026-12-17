using Store_inventory_system.BLL.Services;
using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.WinForms
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService _authService = null!;
        public User? AuthenticatedUser { get; private set; }

        // Used by Visual Studio Designer only.
        public LoginForm()
        {
            InitializeComponent();
        }

        public LoginForm(IAuthService authService) : this()
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter both username and password.";
                return;
            }

            try
            {
                var user = _authService.Authenticate(username, password);
                if (user is null)
                {
                    lblError.Text = "Invalid username or password.";
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                    return;
                }

                AuthenticatedUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblError.Text = "Login error: " + ex.Message;
            }
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
