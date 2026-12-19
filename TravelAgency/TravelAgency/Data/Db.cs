using Microsoft.Data.Sqlite;

namespace TravelAgency.Data
{
    // The only class that knows where the database is (like Data/Db.cs in Week 11).
    public static class Db
    {
        // The file TravelAgency.db is created next to the .exe file.
        public static string DbPath = Path.Combine(AppContext.BaseDirectory, "TravelAgency.db");

        // Opens a connection and turns foreign keys ON
        // (SQLite has foreign keys OFF by default, so we do it every time).
        public static SqliteConnection GetConnection()
        {
            SqliteConnection con = new SqliteConnection("Data Source=" + DbPath);
            con.Open();

            using var cmd = con.CreateCommand();
            cmd.CommandText = "PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();

            return con;
        }

        // Creates the 4 tables the first time the program runs.
        public static void CreateDatabase()
        {
            using var con = GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username     TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    FullName     TEXT NOT NULL,
                    Role         TEXT NOT NULL,
                    IsActive     INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS Customers (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName    TEXT NOT NULL,
                    Phone       TEXT NOT NULL,
                    Email       TEXT,
                    PassportNo  TEXT NOT NULL UNIQUE,
                    Nationality TEXT,
                    DateOfBirth TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Packages (
                    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name          TEXT NOT NULL,
                    City          TEXT NOT NULL,
                    StartDate     TEXT NOT NULL,
                    Days          INTEGER NOT NULL CHECK (Days BETWEEN 1 AND 60),
                    Price         REAL NOT NULL CHECK (Price > 0),
                    Seats         INTEGER NOT NULL CHECK (Seats > 0),
                    IsActive      INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS Bookings (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    CustomerId  INTEGER NOT NULL,
                    PackageId   INTEGER NOT NULL,
                    UserId      INTEGER NOT NULL,
                    BookingDate TEXT NOT NULL,
                    Persons     INTEGER NOT NULL CHECK (Persons > 0),
                    TotalPrice  REAL NOT NULL,
                    Paid        REAL NOT NULL CHECK (Paid >= 0),
                    Method      TEXT NOT NULL,
                    Status      TEXT NOT NULL,
                    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
                    FOREIGN KEY (PackageId)  REFERENCES Packages(Id),
                    FOREIGN KEY (UserId)     REFERENCES Users(Id)
                );";
            cmd.ExecuteNonQuery();

            // No users yet? Then this is the first run: add the demo data.
            cmd.CommandText = "SELECT COUNT(*) FROM Users;";
            long users = (long)cmd.ExecuteScalar();
            if (users == 0)
            {
                DemoData.Add();
            }
        }

        // Dates are saved as text "yyyy-MM-dd" (SQLite has no DATE type).
        public static string ToText(DateTime date)
        {
            return date.ToString("yyyy-MM-dd");
        }
    }
}
