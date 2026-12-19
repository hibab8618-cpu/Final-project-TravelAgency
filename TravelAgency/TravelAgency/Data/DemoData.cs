using TravelAgency.Models;

namespace TravelAgency.Data
{
    // Demo data for the first run, so the program has something to show.
    // It uses the same Add methods as the forms, so there is no new SQL here.
    public static class DemoData
    {
        // A date "days" days from today (negative = in the past), as text.
        private static string Day(int days)
        {
            return Db.ToText(DateTime.Today.AddDays(days));
        }

        public static void Add()
        {
            // ----- Users -----
            UserRepository users = new UserRepository();
            users.Add(new User { Username = "admin", FullName = "System Administrator", Role = "Admin", IsActive = true }, "admin123");
            users.Add(new User { Username = "agent", FullName = "Ayse Yilmaz", Role = "Agent", IsActive = true }, "agent123");

            // ----- Packages (Id 1..7) -----
            PackageRepository packages = new PackageRepository();
            packages.Add(new TourPackage { Name = "Istanbul Weekend", City = "Istanbul", StartDate = Day(-40), Days = 3, Price = 6500, Seats = 30, IsActive = true });
            packages.Add(new TourPackage { Name = "Cappadocia Balloon Tour", City = "Cappadocia", StartDate = Day(-20), Days = 4, Price = 9800, Seats = 20, IsActive = true });
            packages.Add(new TourPackage { Name = "Antalya Beach Holiday", City = "Antalya", StartDate = Day(12), Days = 7, Price = 14500, Seats = 40, IsActive = true });
            packages.Add(new TourPackage { Name = "Magical Marrakech", City = "Marrakech", StartDate = Day(25), Days = 6, Price = 18900, Seats = 25, IsActive = true });
            packages.Add(new TourPackage { Name = "Paris Romantic Week", City = "Paris", StartDate = Day(40), Days = 7, Price = 32500, Seats = 16, IsActive = true });
            packages.Add(new TourPackage { Name = "Dubai Luxury Break", City = "Dubai", StartDate = Day(18), Days = 5, Price = 27800, Seats = 20, IsActive = true });
            packages.Add(new TourPackage { Name = "Istanbul Food Tour", City = "Istanbul", StartDate = Day(7), Days = 2, Price = 4200, Seats = 12, IsActive = true });

            // ----- Customers (Id 1..6) -----
            CustomerRepository customers = new CustomerRepository();
            customers.Add(new Customer { FullName = "Ahmet Demir", Phone = "+90 532 111 2233", Email = "ahmet@mail.com", PassportNo = "U12345678", Nationality = "Turkish", DateOfBirth = "1988-04-12" });
            customers.Add(new Customer { FullName = "Fatima Zahra", Phone = "+212 661 234 567", Email = "fatima@mail.com", PassportNo = "MA987654", Nationality = "Moroccan", DateOfBirth = "1995-09-03" });
            customers.Add(new Customer { FullName = "Youssef Alaoui", Phone = "+212 670 998 877", Email = "youssef@mail.com", PassportNo = "MA445566", Nationality = "Moroccan", DateOfBirth = "1990-01-22" });
            customers.Add(new Customer { FullName = "Elif Sahin", Phone = "+90 543 765 4321", Email = "elif@mail.com", PassportNo = "U99887766", Nationality = "Turkish", DateOfBirth = "1999-07-30" });
            customers.Add(new Customer { FullName = "John Smith", Phone = "+44 7700 900123", Email = "john@mail.co.uk", PassportNo = "GB5544332", Nationality = "British", DateOfBirth = "1979-11-05" });
            customers.Add(new Customer { FullName = "Sara Benali", Phone = "+212 650 112 233", Email = "", PassportNo = "MA778899", Nationality = "Moroccan", DateOfBirth = "1993-06-14" });

            // ----- Bookings -----
            BookingRepository bookings = new BookingRepository();
            bookings.Add(new Booking { CustomerId = 1, PackageId = 1, UserId = 2, BookingDate = Day(-150), Persons = 2, TotalPrice = 13000, Status = "Completed", Paid = 13000, Method = "Cash" });
            bookings.Add(new Booking { CustomerId = 2, PackageId = 1, UserId = 2, BookingDate = Day(-140), Persons = 1, TotalPrice = 6500, Status = "Completed", Paid = 6500, Method = "Card" });
            bookings.Add(new Booking { CustomerId = 3, PackageId = 2, UserId = 1, BookingDate = Day(-110), Persons = 2, TotalPrice = 19600, Status = "Completed", Paid = 19600, Method = "Transfer" });
            bookings.Add(new Booking { CustomerId = 4, PackageId = 2, UserId = 2, BookingDate = Day(-95), Persons = 1, TotalPrice = 9800, Status = "Completed", Paid = 9800, Method = "Cash" });
            bookings.Add(new Booking { CustomerId = 5, PackageId = 3, UserId = 2, BookingDate = Day(-70), Persons = 3, TotalPrice = 43500, Status = "Confirmed", Paid = 43500, Method = "Card" });
            bookings.Add(new Booking { CustomerId = 6, PackageId = 4, UserId = 1, BookingDate = Day(-50), Persons = 2, TotalPrice = 37800, Status = "Pending", Paid = 10000, Method = "Cash" });
            bookings.Add(new Booking { CustomerId = 1, PackageId = 6, UserId = 2, BookingDate = Day(-30), Persons = 2, TotalPrice = 55600, Status = "Confirmed", Paid = 55600, Method = "Transfer" });
            bookings.Add(new Booking { CustomerId = 2, PackageId = 5, UserId = 2, BookingDate = Day(-15), Persons = 2, TotalPrice = 65000, Status = "Pending", Paid = 20000, Method = "Card" });
            bookings.Add(new Booking { CustomerId = 3, PackageId = 7, UserId = 1, BookingDate = Day(-5), Persons = 4, TotalPrice = 16800, Status = "Pending", Paid = 4000, Method = "Cash" });
            bookings.Add(new Booking { CustomerId = 4, PackageId = 4, UserId = 2, BookingDate = Day(-3), Persons = 1, TotalPrice = 18900, Status = "Cancelled", Paid = 0, Method = "Cash" });
        }
    }
}
