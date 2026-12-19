using Microsoft.Data.Sqlite;
using TravelAgency.Models;

namespace TravelAgency.Data
{
    // All the SQL for the Bookings table (bookings and their payments).
    public class BookingRepository
    {
        // READ: bookings for the grid.
        // status = "All" or one status. search = part of the customer or package name.
        public List<Booking> GetAll(string search, string status)
        {
            List<Booking> all = new List<Booking>();

            using (var con = Db.GetConnection())
            {
                using var cmd = con.CreateCommand();
                cmd.CommandText = @"SELECT Id, CustomerId, PackageId, UserId, BookingDate, Persons, TotalPrice, Paid, Method, Status
                                    FROM Bookings
                                    WHERE $status = 'All' OR Status = $status
                                    ORDER BY Id DESC;";
                cmd.Parameters.AddWithValue("$status", status);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    all.Add(ReadBooking(reader));
                }
            }

            // Names for each booking, then keep only the ones that match the search.
            List<Booking> result = new List<Booking>();
            foreach (Booking b in all)
            {
                AddExtraInfo(b);
                if (b.Customer.ToLower().Contains(search.ToLower()) || b.Package.ToLower().Contains(search.ToLower()))
                {
                    result.Add(b);
                }
            }
            return result;
        }

        // READ one booking (used by the Payments form).
        public Booking GetById(int id)
        {
            Booking b = null;

            using (var con = Db.GetConnection())
            {
                using var cmd = con.CreateCommand();
                cmd.CommandText = @"SELECT Id, CustomerId, PackageId, UserId, BookingDate, Persons, TotalPrice, Paid, Method, Status
                                    FROM Bookings WHERE Id = $id;";
                cmd.Parameters.AddWithValue("$id", id);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    b = ReadBooking(reader);
                }
            }

            if (b != null)
                AddExtraInfo(b);
            return b;
        }

        // CREATE: a new booking with its first payment (Paid).
        public void Add(Booking b)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"INSERT INTO Bookings (CustomerId, PackageId, UserId, BookingDate, Persons, TotalPrice, Paid, Method, Status)
                                VALUES ($customer, $package, $user, $date, $persons, $total, $paid, $method, $status);";
            cmd.Parameters.AddWithValue("$customer", b.CustomerId);
            cmd.Parameters.AddWithValue("$package", b.PackageId);
            cmd.Parameters.AddWithValue("$user", b.UserId);
            cmd.Parameters.AddWithValue("$date", b.BookingDate);
            cmd.Parameters.AddWithValue("$persons", b.Persons);
            cmd.Parameters.AddWithValue("$total", b.TotalPrice);
            cmd.Parameters.AddWithValue("$paid", b.Paid);
            cmd.Parameters.AddWithValue("$method", b.Method);
            cmd.Parameters.AddWithValue("$status", b.Status);
            cmd.ExecuteNonQuery();
        }

        // UPDATE: the customer pays more money.
        // Two commands in ONE transaction: both are saved, or nothing is saved.
        //   1) add the amount to Paid
        //   2) if everything is paid now, a Pending booking becomes Confirmed
        public void AddPayment(int id, double amount)
        {
            using var con = Db.GetConnection();
            using var transaction = con.BeginTransaction();
            try
            {
                using var payCmd = con.CreateCommand();
                payCmd.Transaction = transaction;
                payCmd.CommandText = "UPDATE Bookings SET Paid = Paid + $amount WHERE Id = $id;";
                payCmd.Parameters.AddWithValue("$amount", amount);
                payCmd.Parameters.AddWithValue("$id", id);
                payCmd.ExecuteNonQuery();

                using var statusCmd = con.CreateCommand();
                statusCmd.Transaction = transaction;
                statusCmd.CommandText = @"UPDATE Bookings SET Status = 'Confirmed'
                                          WHERE Id = $id AND Status = 'Pending' AND Paid >= TotalPrice;";
                statusCmd.Parameters.AddWithValue("$id", id);
                statusCmd.ExecuteNonQuery();

                transaction.Commit();     // all succeed
            }
            catch
            {
                transaction.Rollback();   // none applied
                throw;                    // the form shows the error
            }
        }

        // UPDATE: change the status.
        public void UpdateStatus(int id, string status)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "UPDATE Bookings SET Status = $status WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$status", status);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // DELETE
        public void Delete(int id)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Bookings WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // Money received between two dates (by booking date), for the dashboard and reports.
        public double GetPaidBetween(DateTime from, DateTime to)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT SUM(Paid) FROM Bookings WHERE BookingDate BETWEEN $from AND $to;";
            cmd.Parameters.AddWithValue("$from", Db.ToText(from));
            cmd.Parameters.AddWithValue("$to", Db.ToText(to));

            object result = cmd.ExecuteScalar();
            if (result == DBNull.Value)   // SUM gives NULL when there is no row
                return 0;
            return Convert.ToDouble(result);
        }

        // ---------- helpers ----------

        // One row of the reader → one Booking object (same order as the SELECT).
        private Booking ReadBooking(SqliteDataReader reader)
        {
            Booking b = new Booking();
            b.Id = reader.GetInt32(0);
            b.CustomerId = reader.GetInt32(1);
            b.PackageId = reader.GetInt32(2);
            b.UserId = reader.GetInt32(3);
            b.BookingDate = reader.GetString(4);
            b.Persons = reader.GetInt32(5);
            b.TotalPrice = reader.GetDouble(6);
            b.Paid = reader.GetDouble(7);
            b.Method = reader.GetString(8);
            b.Status = reader.GetString(9);
            b.Balance = b.TotalPrice - b.Paid;
            return b;
        }

        // Fills the names from the other tables (instead of a JOIN).
        private void AddExtraInfo(Booking b)
        {
            b.Customer = new CustomerRepository().GetName(b.CustomerId);
            b.Package = new PackageRepository().GetName(b.PackageId);
        }
    }
}
