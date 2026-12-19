using Microsoft.Data.Sqlite;
using TravelAgency.Data;
using TravelAgency.Helpers;
using TravelAgency.Models;

namespace TravelAgency.Forms
{
    public partial class UsersForm : Form
    {
        private UserRepository repository = new UserRepository();

        public UsersForm()
        {
            InitializeComponent();
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            pnlHeader.BackgroundImage = Pictures.Load("header.png");   // design: picture in the top band

            cboRole.SelectedIndex = 1;   // Agent
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                gridUsers.DataSource = repository.GetAll();

                // Clear titles for the columns (HeaderText = the title shown in the grid)
                gridUsers.Columns["Id"].HeaderText = "#";
                gridUsers.Columns["FullName"].HeaderText = "Full name";
                gridUsers.Columns["IsActive"].HeaderText = "Active";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Users");
            }
        }

        private int SelectedId()
        {
            return Convert.ToInt32(gridUsers.CurrentRow.Cells["Id"].Value);
        }

        private void gridUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null)
                return;

            DataGridViewRow row = gridUsers.CurrentRow;
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            cboRole.Text = row.Cells["Role"].Value.ToString();
            chkActive.Checked = (bool)row.Cells["IsActive"].Value;
            txtPassword.Clear();   // the password is never shown
            errorProvider.Clear();
        }

        // isNew = true for Add (password required), false for Update (password optional)
        private bool ValidateUser(bool isNew)
        {
            errorProvider.Clear();
            bool valid = true;

            if (txtUsername.Text.Trim().Length < 3)
            {
                errorProvider.SetError(txtUsername, "At least 3 characters.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errorProvider.SetError(txtFullName, "Full name is required.");
                valid = false;
            }
            if (isNew && txtPassword.Text.Length < 6)
            {
                errorProvider.SetError(txtPassword, "At least 6 characters.");
                valid = false;
            }
            if (!isNew && txtPassword.Text.Length > 0 && txtPassword.Text.Length < 6)
            {
                errorProvider.SetError(txtPassword, "At least 6 characters (or leave empty).");
                valid = false;
            }
            return valid;
        }

        private User ReadForm()
        {
            User u = new User();
            u.Username = txtUsername.Text.Trim();
            u.FullName = txtFullName.Text.Trim();
            u.Role = cboRole.Text;
            u.IsActive = chkActive.Checked;
            return u;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateUser(true))
                return;
            try
            {
                User u = ReadForm();
                if (repository.UsernameExists(u.Username, 0))
                {
                    MessageBox.Show("This username already exists.", "Users");
                    return;
                }
                repository.Add(u, txtPassword.Text);
                MessageBox.Show("User added.", "Users");
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Users");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null || !ValidateUser(false))
                return;
            try
            {
                User u = ReadForm();
                u.Id = SelectedId();

                // The admin cannot remove his own admin rights or disable himself.
                if (u.Id == Session.CurrentUser.Id && (u.Role != "Admin" || !u.IsActive))
                {
                    MessageBox.Show("You cannot remove your own admin rights or disable yourself.", "Users");
                    return;
                }
                if (repository.UsernameExists(u.Username, u.Id))
                {
                    MessageBox.Show("This username already exists.", "Users");
                    return;
                }

                repository.Update(u, txtPassword.Text);
                MessageBox.Show("User updated.", "Users");
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Users");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null)
                return;

            if (SelectedId() == Session.CurrentUser.Id)
            {
                MessageBox.Show("You cannot delete your own account.", "Users");
                return;
            }

            DialogResult answer = MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                repository.Delete(SelectedId());
                LoadUsers();
            }
            catch (SqliteException)
            {
                MessageBox.Show("This user has made bookings, so it cannot be deleted. Untick Active instead.", "Users");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Users");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            cboRole.SelectedIndex = 1;
            chkActive.Checked = true;
            errorProvider.Clear();
        }
    }
}
