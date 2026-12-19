using TravelAgency.Data;
using TravelAgency.Helpers;
using TravelAgency.Models;

namespace TravelAgency.Forms
{
    public partial class PaymentsForm : Form
    {
        private BookingRepository repository = new BookingRepository();
        private int bookingId;
        private double balance;

        // The BookingsForm gives us the Id of the booking (passing data with a constructor).
        public PaymentsForm(int bookingId)
        {
            InitializeComponent();
            this.bookingId = bookingId;
        }

        private void PaymentsForm_Load(object sender, EventArgs e)
        {
            pnlHeader.BackgroundImage = Pictures.Load("header.png");   // design: picture in the top band

            LoadBooking();
        }

        // Shows the money of the booking: total, paid and balance.
        private void LoadBooking()
        {
            try
            {
                Booking b = repository.GetById(bookingId);
                balance = b.Balance;

                lblInfo.Text = "Booking #" + b.Id + "  -  " + b.Customer + "\n" + b.Package + "   (" + b.Status + ")";
                lblTotal.Text = "Total: " + b.TotalPrice.ToString("N2") + " TL";
                lblPaid.Text = "Paid: " + b.Paid.ToString("N2") + " TL";
                lblBalance.Text = "Balance: " + b.Balance.ToString("N2") + " TL";

                // Nothing left to pay, or the booking is cancelled → no new payment
                btnAddPayment.Enabled = balance > 0 && b.Status != "Cancelled";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Payments");
            }
        }

        private void btnFullBalance_Click(object sender, EventArgs e)
        {
            numAmount.Value = Convert.ToDecimal(balance);
        }

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            double amount = (double)numAmount.Value;

            if (amount <= 0)
            {
                MessageBox.Show("The amount must be more than 0.", "Payments");
                return;
            }
            if (amount > balance)
            {
                MessageBox.Show("The amount cannot be more than the balance (" + balance.ToString("N2") + " TL).", "Payments");
                return;
            }

            try
            {
                // Transaction: Paid + amount, and Confirmed if everything is paid
                repository.AddPayment(bookingId, amount);

                MessageBox.Show("Payment added.", "Payments");
                numAmount.Value = 0;
                LoadBooking();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Payments");
            }
        }
    }
}
