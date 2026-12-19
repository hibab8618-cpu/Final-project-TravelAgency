using TravelAgency.Data;
using TravelAgency.Helpers;
using TravelAgency.Models;

namespace TravelAgency.Forms
{
    public partial class MainForm : Form
    {
        private ReportRepository reports = new ReportRepository();
        private BookingRepository bookings = new BookingRepository();
        private PackageRepository packages = new PackageRepository();
        private List<ReportItem> chartItems;   // data for the chart (read by the Paint event)

        // Program.cs reads this to know if it must show the Login window again.
        public bool LoggedOut = false;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + Session.CurrentUser.FullName;
            lblStatusUser.Text = "User: " + Session.CurrentUser.Username + "   |   Role: " + Session.CurrentUser.Role;

            // Only the admin sees the Admin menu.
            mnuAdmin.Visible = Session.IsAdmin();

            // Design: the travel picture is the background of the window (Images/travel.png).
            BackgroundImage = Pictures.Load("travel.png");

            timerClock.Start();
            LoadDashboard();
        }

        // Reads the numbers from the database and shows them.
        private void LoadDashboard()
        {
            try
            {
                DateTime firstDayOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

                lblCustomers.Text = reports.CountCustomers().ToString();
                lblPackages.Text = reports.CountUpcomingPackages().ToString();
                lblBookings.Text = reports.CountBookingsBetween(firstDayOfMonth, DateTime.Today).ToString();
                lblRevenue.Text = bookings.GetPaidBetween(firstDayOfMonth, DateTime.Today).ToString("N0");

                gridUpcoming.DataSource = packages.GetUpcoming();
                gridUpcoming.Columns["Id"].Visible = false;
                gridUpcoming.Columns["IsActive"].Visible = false;
                gridUpcoming.Columns["Days"].Visible = false;    // the dashboard shows only the main columns
                gridUpcoming.Columns["Seats"].Visible = false;
                gridUpcoming.Columns["Price"].DefaultCellStyle.Format = "N2";   // 4200 → 4,200.00
                gridUpcoming.Columns["Name"].HeaderText = "Package";
                gridUpcoming.Columns["StartDate"].HeaderText = "Start date";
                gridUpcoming.Columns["Price"].HeaderText = "Price (TL)";
                gridUpcoming.Columns["SeatsLeft"].HeaderText = "Seats left";

                chartItems = reports.RevenueByMonth();
                panelChart.Invalidate();   // asks Windows to run panelChart_Paint again
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the dashboard: " + ex.Message, "Error");
            }
        }

        // The chart is drawn here every time the panel is painted.
        private void panelChart_Paint(object sender, PaintEventArgs e)
        {
            ChartHelper.DrawBarChart(e.Graphics, panelChart.Width, panelChart.Height,
                                     "Revenue of the last 6 months (TL)", chartItems);
        }

        private void panelChart_Resize(object sender, EventArgs e)
        {
            panelChart.Invalidate();
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblStatusClock.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");
        }

        // ---------- Menu: each window opens with ShowDialog, then the dashboard is refreshed ----------

        private void mnuCustomers_Click(object sender, EventArgs e)
        {
            CustomersForm form = new CustomersForm();
            form.ShowDialog();
            LoadDashboard();
        }

        private void mnuPackages_Click(object sender, EventArgs e)
        {
            PackagesForm form = new PackagesForm();
            form.ShowDialog();
            LoadDashboard();
        }

        private void mnuBookings_Click(object sender, EventArgs e)
        {
            BookingsForm form = new BookingsForm();
            form.ShowDialog();
            LoadDashboard();
        }

        private void mnuReports_Click(object sender, EventArgs e)
        {
            ReportsForm form = new ReportsForm();
            form.ShowDialog();
        }

        private void mnuUsers_Click(object sender, EventArgs e)
        {
            UsersForm form = new UsersForm();
            form.ShowDialog();
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Do you want to log out?", "Log out", MessageBoxButtons.YesNo);
            if (answer == DialogResult.Yes)
            {
                LoggedOut = true;
                Close();
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
