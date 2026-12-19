using TravelAgency.Data;
using TravelAgency.Helpers;
using TravelAgency.Models;

namespace TravelAgency.Forms
{
    public partial class LoginForm : Form
    {
        private int failedAttempts = 0;

        public LoginForm()
        {
            InitializeComponent();
        }

        // Design: the travel picture is the background of the window (Images/travel.png).
        private void LoginForm_Load(object sender, EventArgs e)
        {
            BackgroundImage = Pictures.Load("travel.png");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1) Validate first: the fields must not be empty
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "Please enter your username and password.";
                return;
            }

            try
            {
                // 2) Ask the database
                UserRepository repository = new UserRepository();
                User user = repository.Login(txtUsername.Text.Trim(), txtPassword.Text);

                if (user == null)
                {
                    failedAttempts++;
                    if (failedAttempts >= 3)
                    {
                        MessageBox.Show("Too many wrong attempts. The program will close.", "Login");
                        DialogResult = DialogResult.Cancel;
                        return;
                    }
                    lblError.Text = "Wrong username or password. Attempts left: " + (3 - failedAttempts);
                    txtPassword.Clear();
                    return;
                }

                if (!user.IsActive)
                {
                    lblError.Text = "This account is disabled.";
                    return;
                }

                // 3) Success: remember the user and close this window with OK
                Session.CurrentUser = user;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Login");
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
