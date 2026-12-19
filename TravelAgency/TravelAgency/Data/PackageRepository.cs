using Microsoft.Data.Sqlite;
using TravelAgency.Models;

namespace TravelAgency.Data
{
    // All the SQL for the Packages table.
    public class PackageRepository
    {
        // READ: all packages, with the seats left.
        public List<TourPackage> GetAll()
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, City, StartDate, Days, Price, Seats, IsActive FROM Packages ORDER BY StartDate;";
            return ReadPackages(cmd);
        }

        // READ: packages that can be booked (active and not started yet), for the Bookings ComboBox.
        public List<TourPackage> GetBookable()
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"SELECT Id, Name, City, StartDate, Days, Price, Seats, IsActive FROM Packages
                                WHERE IsActive = 1 AND StartDate >= $today
                                ORDER BY StartDate;";
            cmd.Parameters.AddWithValue("$today", Db.ToText(DateTime.Today));
            return ReadPackages(cmd);
        }

        // READ: packages that start in the next 30 days (for the dashboard).
        public List<TourPackage> GetUpcoming()
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"SELECT Id, Name, City, StartDate, Days, Price, Seats, IsActive FROM Packages
                                WHERE IsActive = 1 AND StartDate BETWEEN $from AND $to
                                ORDER BY StartDate;";
            cmd.Parameters.AddWithValue("$from", Db.ToText(DateTime.Today));
            cmd.Parameters.AddWithValue("$to", Db.ToText(DateTime.Today.AddDays(30)));
            return ReadPackages(cmd);
        }

        // Runs the SELECT and fills a list (used by the 3 methods above).
        private List<TourPackage> ReadPackages(SqliteCommand cmd)
        {
            List<TourPackage> list = new List<TourPackage>();

            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    TourPackage p = new TourPackage();
                    p.Id = reader.GetInt32(0);
                    p.Name = reader.GetString(1);
                    p.City = reader.GetString(2);
                    p.StartDate = reader.GetString(3);
                    p.Days = reader.GetInt32(4);
                    p.Price = reader.GetDouble(5);
                    p.Seats = reader.GetInt32(6);
                    p.IsActive = reader.GetInt32(7) == 1;
                    list.Add(p);
                }
            }

            // Extra information for each package: the seats left.
            foreach (TourPackage p in list)
            {
                p.SeatsLeft = p.Seats - GetBookedSeats(p.Id);
            }
            return list;
        }

        public string GetName(int id)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT Name FROM Packages WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            return (string)cmd.ExecuteScalar();
        }

        public double GetPrice(int id)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT Price FROM Packages WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            return Convert.ToDouble(cmd.ExecuteScalar());
        }

        // Seats taken by bookings that are not cancelled.
        public int GetBookedSeats(int packageId)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT SUM(Persons) FROM Bookings WHERE PackageId = $id AND Status <> 'Cancelled';";
            cmd.Parameters.AddWithValue("$id", packageId);

            object result = cmd.ExecuteScalar();
            if (result == DBNull.Value)   // SUM gives NULL when there is no booking
                return 0;
            return Convert.ToInt32(result);
        }

        public int GetSeatsLeft(int packageId)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT Seats FROM Packages WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", packageId);
            int seats = Convert.ToInt32(cmd.ExecuteScalar());

            return seats - GetBookedSeats(packageId);
        }

        public void Add(TourPackage p)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"INSERT INTO Packages (Name, City, StartDate, Days, Price, Seats, IsActive)
                                VALUES ($name, $city, $start, $days, $price, $seats, $active);";
            cmd.Parameters.AddWithValue("$name", p.Name);
            cmd.Parameters.AddWithValue("$city", p.City);
            cmd.Parameters.AddWithValue("$start", p.StartDate);
            cmd.Parameters.AddWithValue("$days", p.Days);
            cmd.Parameters.AddWithValue("$price", p.Price);
            cmd.Parameters.AddWithValue("$seats", p.Seats);
            cmd.Parameters.AddWithValue("$active", p.IsActive ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public void Update(TourPackage p)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"UPDATE Packages
                                SET Name = $name, City = $city, StartDate = $start,
                                    Days = $days, Price = $price, Seats = $seats, IsActive = $active
                                WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$name", p.Name);
            cmd.Parameters.AddWithValue("$city", p.City);
            cmd.Parameters.AddWithValue("$start", p.StartDate);
            cmd.Parameters.AddWithValue("$days", p.Days);
            cmd.Parameters.AddWithValue("$price", p.Price);
            cmd.Parameters.AddWithValue("$seats", p.Seats);
            cmd.Parameters.AddWithValue("$active", p.IsActive ? 1 : 0);
            cmd.Parameters.AddWithValue("$id", p.Id);
            cmd.ExecuteNonQuery();
        }

        // SQLite refuses if the package has bookings (FOREIGN KEY).
        public void Delete(int id)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Packages WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
