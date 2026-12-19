using TravelAgency.Data;
using TravelAgency.Helpers;
using TravelAgency.Models;

namespace TravelAgency.Forms
{
    public partial class BookingsForm : Form
    {
        private BookingRepository repository = new BookingRepository();
        private CustomerRepository customerRepository = new CustomerRepository();
        private PackageRepository packageRepository = new PackageRepository();

        public BookingsForm()
        {
            InitializeComponent();
        }

        private void BookingsForm_Load(object sender, EventArgs e)
        {
            pnlHeader.BackgroundImage = Pictures.Load("header.png");   // design: picture in the top band

            btnDelete.Visible = Session.IsAdmin();   // only the admin can delete a booking

            try
            {
                cboCustomer.DisplayMember = "FullName";
                cboCustomer.ValueMember = "Id";
                cboCustomer.DataSource = customerRepository.GetAll("");

                // Only active packages that have not started yet can be booked.
                cboPackage.DisplayMember = "Name";
                cboPackage.ValueMember = "Id";
                cboPackage.DataSource = packageRepository.GetBookable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Bookings");
            }

            cboFilter.SelectedIndex = 0;   // "All" → this also calls LoadBookings()
            ShowTotal(null, null);
        }

        private void LoadBookings()
        {
            try
            {
                List<Booking> list = repository.GetAll(txtSearch.Text.Trim(), cboFilter.Text);
                gridBookings.DataSource = list;
                gridBookings.Columns["CustomerId"].Visible = false;
                gridBookings.Columns["PackageId"].Visible = false;
                gridBookings.Columns["UserId"].Visible = false;

                // Money columns: 8400 → 8,400.00
                gridBookings.Columns["TotalPrice"].DefaultCellStyle.Format = "N2";
                gridBookings.Columns["Paid"].DefaultCellStyle.Format = "N2";
                gridBookings.Columns["Balance"].DefaultCellStyle.Format = "N2";

                // Clear titles for the columns (HeaderText = the title shown in the grid)
                gridBookings.Columns["Id"].HeaderText = "#";
                gridBookings.Columns["TotalPrice"].HeaderText = "Total (TL)";
                gridBookings.Columns["Paid"].HeaderText = "Paid (TL)";
                gridBookings.Columns["Balance"].HeaderText = "Balance (TL)";
                gridBookings.Columns["BookingDate"].HeaderText = "Booking date";

                // Small summary under the grid (a simple foreach, Week 11 style)
                double total = 0;
                foreach (Booking b in list)
                {
                    total = total + b.TotalPrice;
                }
                lblSummary.Text = list.Count + " bookings   |   Total: " + total.ToString("N2") + " TL";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Bookings");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadBookings();
        }

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBookings();
        }

        // Called when the package or the number of persons changes: shows the price and the total.
        private void ShowTotal(object sender, EventArgs e)
        {
            if (cboPackage.SelectedIndex < 0)
            {
                lblPackageInfo.Text = "No package available.";
                lblTotal.Text = "Total: 0 TL";
                return;
            }

            int packageId = Convert.ToInt32(cboPackage.SelectedValue);
            double price = packageRepository.GetPrice(packageId);
            int seatsLeft = packageRepository.GetSeatsLeft(packageId);
            double total = price * (int)numPersons.Value;

            lblPackageInfo.Text = "Price: " + price.ToString("N2") + " TL    Seats left: " + seatsLeft;
            lblTotal.Text = "Total: " + total.ToString("N2") + " TL";
        }

        private string SelectedMethod()
        {
            if (rbCard.Checked)
                return "Card";
            if (rbTransfer.Checked)
                return "Transfer";
            return "Cash";
        }

        // CREATE a booking (with its first payment)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboCustomer.SelectedIndex < 0 || cboPackage.SelectedIndex < 0)
            {
                MessageBox.Show("Choose a customer and a package.", "Bookings");
                return;
            }

            try
            {
                int packageId = Convert.ToInt32(cboPackage.SelectedValue);
                int persons = (int)numPersons.Value;
                double total = packageRepository.GetPrice(packageId) * persons;
                double firstPayment = (double)numFirstPayment.Value;

                // Rule 1: enough free seats
                int seatsLeft = packageRepository.GetSeatsLeft(packageId);
                if (persons > seatsLeft)
                {
                    MessageBox.Show("Only " + seatsLeft + " seats are left in this package.", "Bookings");
                    return;
                }

                // Rule 2: the first payment cannot be more than the total
                if (firstPayment > total)
                {
                    MessageBox.Show("The first payment cannot be more than the total (" + total.ToString("N2") + " TL).", "Bookings");
                    return;
                }

                Booking b = new Booking();
                b.CustomerId = Convert.ToInt32(cboCustomer.SelectedValue);
                b.PackageId = packageId;
                b.UserId = Session.CurrentUser.Id;
                b.BookingDate = Db.ToText(DateTime.Today);
                b.Persons = persons;
                b.TotalPrice = total;
                b.Paid = firstPayment;
                b.Method = SelectedMethod();

                // Rule 3: paid in full → Confirmed, otherwise Pending
                if (firstPayment == total)
                    b.Status = "Confirmed";
                else
                    b.Status = "Pending";

                repository.Add(b);

                MessageBox.Show("Booking created. Status: " + b.Status, "Bookings");
                numPersons.Value = 1;
                numFirstPayment.Value = 0;
                LoadBookings();
                ShowTotal(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Bookings");
            }
        }

        private int SelectedId()
        {
            return Convert.ToInt32(gridBookings.CurrentRow.Cells["Id"].Value);
        }

        private void gridBookings_SelectionChanged(object sender, EventArgs e)
        {
            if (gridBookings.CurrentRow == null)
                return;

            DataGridViewRow row = gridBookings.CurrentRow;
            lblSelected.Text = "#" + row.Cells["Id"].Value + "  " + row.Cells["Customer"].Value
                             + "\n" + row.Cells["Package"].Value;
            cboStatus.Text = row.Cells["Status"].Value.ToString();
        }

        // UPDATE: change the status of the selected booking
        private void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (gridBookings.CurrentRow == null)
            {
                MessageBox.Show("Select a booking first.", "Bookings");
                return;
            }

            try
            {
                repository.UpdateStatus(SelectedId(), cboStatus.Text);
                LoadBookings();
                ShowTotal(null, null);   // a cancelled booking frees its seats
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Bookings");
            }
        }

        // Opens the payments of the selected booking. The Id is passed in the constructor.
        private void btnPayments_Click(object sender, EventArgs e)
        {
            if (gridBookings.CurrentRow == null)
            {
                MessageBox.Show("Select a booking first.", "Bookings");
                return;
            }

            PaymentsForm form = new PaymentsForm(SelectedId());
            form.ShowDialog();
            LoadBookings();
        }

        // DELETE (admin only). Its payments are deleted too (ON DELETE CASCADE).
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridBookings.CurrentRow == null)
                return;

            DialogResult answer = MessageBox.Show("Delete this booking and all its payments?", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                repository.Delete(SelectedId());
                LoadBookings();
                ShowTotal(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Bookings");
            }
        }
    }
}
