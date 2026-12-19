namespace TravelAgency.Models
{
    // One row of the Packages table (a trip offer).
    // The order of the properties is the order of the columns in the grid.
    public class TourPackage
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string StartDate { get; set; }    // saved as text "2026-12-25"
        public int Days { get; set; }
        public double Price { get; set; }        // price for one person
        public int Seats { get; set; }           // total number of seats
        public int SeatsLeft { get; set; }       // calculated in C#, not a column of the table
        public bool IsActive { get; set; }
    }
}
