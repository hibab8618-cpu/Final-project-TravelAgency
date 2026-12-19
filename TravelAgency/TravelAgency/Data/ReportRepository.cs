using Microsoft.Data.Sqlite;
using TravelAgency.Models;

namespace TravelAgency.Data
{
    // Numbers for the dashboard and the Reports window.
    // Each number is one COUNT(*) or SUM(...) query with ExecuteScalar (Week 10).
    public class ReportRepository
    {
        private BookingRepository bookings = new BookingRepository();
        private PackageRepository packages = new PackageRepository();

        // ---------- Dashboard ----------

        public long CountCustomers()
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Customers;";
            return (long)cmd.ExecuteScalar();
        }

        public long CountUpcomingPackages()
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Packages WHERE IsActive = 1 AND StartDate >= $today;";
            cmd.Parameters.AddWithValue("$today", Db.ToText(DateTime.Today));
            return (long)cmd.ExecuteScalar();
        }

        public long CountBookingsBetween(DateTime from, DateTime to)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Bookings WHERE BookingDate BETWEEN $from AND $to AND Status <> 'Cancelled';";
            cmd.Parameters.AddWithValue("$from", Db.ToText(from));
            cmd.Parameters.AddWithValue("$to", Db.ToText(to));
            return (long)cmd.ExecuteScalar();
        }

        // ---------- Reports (each returns a list for the grid and the chart) ----------

        // Money received in each of the last 6 months (bookings made in that month).
        public List<ReportItem> RevenueByMonth()
        {
            List<ReportItem> list = new List<ReportItem>();
            DateTime thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            for (int i = 5; i >= 0; i--)
            {
                DateTime first = thisMonth.AddMonths(-i);              // first day of the month
                DateTime last = first.AddMonths(1).AddDays(-1);        // last day of the month

                ReportItem item = new ReportItem();
                item.Name = first.ToString("yyyy-MM");
                item.Value = bookings.GetPaidBetween(first, last);
                list.Add(item);
            }
            return list;
        }

        // Sales of each package (bookings that are not cancelled).
        public List<ReportItem> SalesByPackage()
        {
            List<ReportItem> list = new List<ReportItem>();

            foreach (TourPackage p in packages.GetAll())
            {
                using var con = Db.GetConnection();
                using var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT SUM(TotalPrice) FROM Bookings WHERE PackageId = $id AND Status <> 'Cancelled';";
                cmd.Parameters.AddWithValue("$id", p.Id);
                object result = cmd.ExecuteScalar();

                ReportItem item = new ReportItem();
                item.Name = p.Name;
                if (result == DBNull.Value)
                    item.Value = 0;
                else
                    item.Value = Convert.ToDouble(result);
                list.Add(item);
            }
            return list;
        }

        // Number of bookings for each status.
        public List<ReportItem> BookingsByStatus()
        {
            List<ReportItem> list = new List<ReportItem>();
            string[] statuses = { "Pending", "Confirmed", "Completed", "Cancelled" };

            foreach (string status in statuses)
            {
                using var con = Db.GetConnection();
                using var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT COUNT(*) FROM Bookings WHERE Status = $status;";
                cmd.Parameters.AddWithValue("$status", status);

                ReportItem item = new ReportItem();
                item.Name = status;
                item.Value = (long)cmd.ExecuteScalar();
                list.Add(item);
            }
            return list;
        }
    }
}
