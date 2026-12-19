namespace TravelAgency.Models
{
    // One row of the Customers table (a traveller).
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string PassportNo { get; set; }
        public string Nationality { get; set; }
        public string DateOfBirth { get; set; }  // saved as text "1990-01-22"
    }
}
