using Microsoft.Data.Sqlite;
using TravelAgency.Data;
using TravelAgency.Helpers;
using TravelAgency.Models;

namespace TravelAgency.Forms
{
    public partial class PackagesForm : Form
    {
        private PackageRepository repository = new PackageRepository();

        public PackagesForm()
        {
            InitializeComponent();
        }

        private void PackagesForm_Load(object sender, EventArgs e)
        {
            pnlHeader.BackgroundImage = Pictures.Load("header.png");   // design: picture in the top band

            if (!Session.IsAdmin())
            {
                grpPackage.Enabled = false;
                btnAdd.Visible = false;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;
                btnClear.Visible = false;
                lblViewOnly.Visible = true;
            }

            LoadPackages();
        }

        private void LoadPackages()
        {
            try
            {
                gridPackages.DataSource = repository.GetAll();
                gridPackages.Columns["Price"].DefaultCellStyle.Format = "N2";   // 4200 → 4,200.00

                // Clear titles for the columns (HeaderText = the title shown in the grid)
                gridPackages.Columns["Id"].HeaderText = "#";
                gridPackages.Columns["Name"].HeaderText = "Package";
                gridPackages.Columns["StartDate"].HeaderText = "Start date";
                gridPackages.Columns["Price"].HeaderText = "Price (TL)";
                gridPackages.Columns["SeatsLeft"].HeaderText = "Seats left";
                gridPackages.Columns["IsActive"].HeaderText = "Active";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Packages");
            }
        }

        private int SelectedId()
        {
            return Convert.ToInt32(gridPackages.CurrentRow.Cells["Id"].Value);
        }

        private void gridPackages_SelectionChanged(object sender, EventArgs e)
        {
            if (gridPackages.CurrentRow == null)
                return;

            DataGridViewRow row = gridPackages.CurrentRow;
            txtName.Text = row.Cells["Name"].Value.ToString();
            cboCity.Text = row.Cells["City"].Value.ToString();
            dtpStart.Value = DateTime.Parse(row.Cells["StartDate"].Value.ToString());
            numDays.Value = Convert.ToDecimal(row.Cells["Days"].Value);
            numPrice.Value = Convert.ToDecimal(row.Cells["Price"].Value);
            numSeats.Value = Convert.ToDecimal(row.Cells["Seats"].Value);
            chkActive.Checked = (bool)row.Cells["IsActive"].Value;
            errorProvider.Clear();
        }

        private bool ValidatePackage()
        {
            errorProvider.Clear();
            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorProvider.SetError(txtName, "Name is required.");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(cboCity.Text))
            {
                errorProvider.SetError(cboCity, "City is required.");
                valid = false;
            }
            if (numPrice.Value <= 0)
            {
                errorProvider.SetError(numPrice, "Price must be more than 0.");
                valid = false;
            }
            return valid;
        }

        private TourPackage ReadForm()
        {
            TourPackage p = new TourPackage();
            p.Name = txtName.Text.Trim();
            p.City = cboCity.Text.Trim();
            p.StartDate = Db.ToText(dtpStart.Value);
            p.Days = (int)numDays.Value;
            p.Price = (double)numPrice.Value;
            p.Seats = (int)numSeats.Value;
            p.IsActive = chkActive.Checked;
            return p;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidatePackage())
                return;
            try
            {
                repository.Add(ReadForm());
                MessageBox.Show("Package added.", "Packages");
                LoadPackages();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Packages");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (gridPackages.CurrentRow == null || !ValidatePackage())
                return;
            try
            {
                TourPackage p = ReadForm();
                p.Id = SelectedId();

                // Rule: there cannot be fewer seats than the seats already booked.
                int booked = repository.GetBookedSeats(p.Id);
                if (p.Seats < booked)
                {
                    MessageBox.Show(booked + " seats are already booked. Seats cannot be less than " + booked + ".", "Packages");
                    return;
                }

                repository.Update(p);
                MessageBox.Show("Package updated.", "Packages");
                LoadPackages();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Packages");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridPackages.CurrentRow == null)
                return;

            DialogResult answer = MessageBox.Show("Delete this package?", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                repository.Delete(SelectedId());
                LoadPackages();
            }
            catch (SqliteException)
            {
                MessageBox.Show("This package has bookings, so it cannot be deleted. Untick Active instead.", "Packages");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Packages");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            cboCity.Text = "";
            dtpStart.Value = DateTime.Today.AddDays(30);
            numDays.Value = 7;
            numPrice.Value = 0;
            numSeats.Value = 20;
            chkActive.Checked = true;
            errorProvider.Clear();
        }
    }
}
