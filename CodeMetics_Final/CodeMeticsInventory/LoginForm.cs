using System;
using System.Windows.Forms;

namespace CodeMeticsInventory
{
    public partial class LoginForm : Form
    {
        private readonly DatabaseManager _database = new DatabaseManager();

        public LoginForm()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
            btnLogin.Click += LoginButton_Click;
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Enter both your username and password.");
                    return;
                }

                Employee? employee = _database.AuthenticateEmployee(txtUsername.Text, txtPassword.Text);
                if (employee == null)
                {
                    MessageBox.Show("The username or password is incorrect.", "Login failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Hide();
                using (var inventory = new InventoryForm(employee))
                    inventory.ShowDialog();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to CodeMetics_DB.\n\n" + ex.Message,
                    "Database connection error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
