using Microsoft.Data.Sqlite;
using TravelAgency.Data;
using TravelAgency.Helpers;
using TravelAgency.Models;

namespace TravelAgency.Forms
{
    public partial class CustomersForm : Form
    {
        private CustomerRepository repository = new CustomerRepository();

        public CustomersForm()
        {
            InitializeComponent();
        }

        private void CustomersForm_Load(object sender, EventArgs e)
        {
            pnlHeader.BackgroundImage = Pictures.Load("header.png");   // design: picture in the top band

            dtpBirth.MaxDate = DateTime.Today;   // a birth date cannot be in the future
            LoadCustomers();
        }

        // READ: fill the grid. Called again after every Add / Update / Delete.
        private void LoadCustomers()
        {
            try
            {
                gridCustomers.DataSource = repository.GetAll(txtSearch.Text.Trim());

                // Clear titles for the columns (HeaderText = the title shown in the grid)
                gridCustomers.Columns["Id"].HeaderText = "#";
                gridCustomers.Columns["FullName"].HeaderText = "Full name";
                gridCustomers.Columns["PassportNo"].HeaderText = "Passport no.";
                gridCustomers.Columns["DateOfBirth"].HeaderText = "Date of birth";
                lblCount.Text = gridCustomers.Rows.Count + " customers";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Customers");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        // The Id of the selected row (like SelectedId() in Week 11)
        private int SelectedId()
        {
            return Convert.ToInt32(gridCustomers.CurrentRow.Cells["Id"].Value);
        }

        // The user selects a row → copy its values into the text boxes
        private void gridCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (gridCustomers.CurrentRow == null)
                return;

            DataGridViewRow row = gridCustomers.CurrentRow;
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtPassport.Text = row.Cells["PassportNo"].Value.ToString();
            cboNationality.Text = row.Cells["Nationality"].Value.ToString();
            dtpBirth.Value = DateTime.Parse(row.Cells["DateOfBirth"].Value.ToString());
            errorProvider.Clear();
        }

        // Validate before saving. A red icon appears next to each wrong field.
        private bool ValidateCustomer()
        {
            errorProvider.Clear();
            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errorProvider.SetError(txtFullName, "Name is required.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                errorProvider.SetError(txtPhone, "Phone is required.");
                valid = false;
            }
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !txtEmail.Text.Contains("@"))
            {
                errorProvider.SetError(txtEmail, "Email must contain @.");
                valid = false;
            }
            if (txtPassport.Text.Trim().Length < 6)
            {
                errorProvider.SetError(txtPassport, "Passport must have at least 6 characters.");
                valid = false;
            }

            if (!valid)
                MessageBox.Show("Please correct the fields marked in red.", "Customers");
            return valid;
        }

        // Creates a Customer object from the text boxes
        private Customer ReadForm()
        {
            Customer c = new Customer();
            c.FullName = txtFullName.Text.Trim();
            c.Phone = txtPhone.Text.Trim();
            c.Email = txtEmail.Text.Trim();
            c.PassportNo = txtPassport.Text.Trim();
            c.Nationality = cboNationality.Text.Trim();
            c.DateOfBirth = Db.ToText(dtpBirth.Value);
            return c;
        }

        // CREATE
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateCustomer())
                return;

            try
            {
                Customer c = ReadForm();
                if (repository.PassportExists(c.PassportNo, 0))
                {
                    MessageBox.Show("A customer with this passport already exists.", "Customers");
                    return;
                }
                repository.Add(c);
                MessageBox.Show("Customer added.", "Customers");
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Customers");
            }
        }

        // UPDATE the selected customer
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (gridCustomers.CurrentRow == null)
            {
                MessageBox.Show("Select a customer first.", "Customers");
                return;
            }
            if (!ValidateCustomer())
                return;

            try
            {
                Customer c = ReadForm();
                c.Id = SelectedId();
                if (repository.PassportExists(c.PassportNo, c.Id))
                {
                    MessageBox.Show("Another customer already has this passport.", "Customers");
                    return;
                }
                repository.Update(c);
                MessageBox.Show("Customer updated.", "Customers");
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Customers");
            }
        }

        // DELETE the selected customer (ask first)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridCustomers.CurrentRow == null)
            {
                MessageBox.Show("Select a customer first.", "Customers");
                return;
            }

            DialogResult answer = MessageBox.Show("Delete this customer?", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                repository.Delete(SelectedId());
                LoadCustomers();
            }
            catch (SqliteException)
            {
                // FOREIGN KEY: the customer is used in the Bookings table
                MessageBox.Show("This customer has bookings, so it cannot be deleted.", "Customers");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Customers");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtPassport.Clear();
            cboNationality.Text = "";
            dtpBirth.Value = DateTime.Today;
            errorProvider.Clear();
            txtFullName.Focus();
        }
    }
}
