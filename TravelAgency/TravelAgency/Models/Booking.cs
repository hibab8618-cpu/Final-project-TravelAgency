namespace TravelAgency.Models
{
    // One row of the Bookings table (a customer reserving seats on a package).
    // The order of the properties is the order of the columns in the grid.
    public class Booking
    {
        public int Id { get; set; }
        public string Customer { get; set; }     // customer name: filled in C#, not a column of the table
        public string Package { get; set; }      // package name: filled in C#, not a column of the table
        public int Persons { get; set; }
        public double TotalPrice { get; set; }
        public double Paid { get; set; }         // money paid until now
        public double Balance { get; set; }      // TotalPrice - Paid: calculated in C#, not a column of the table
        public string Method { get; set; }       // Cash, Card or Transfer
        public string Status { get; set; }       // Pending, Confirmed, Completed, Cancelled
        public string BookingDate { get; set; }

        // Hidden in the grid
        public int CustomerId { get; set; }
        public int PackageId { get; set; }
        public int UserId { get; set; }          // the employee who made the booking
    }
}
