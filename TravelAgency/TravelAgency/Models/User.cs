namespace TravelAgency.Models
{
    // One row of the Users table (an employee who can log in).
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }        // "Admin" or "Agent"
        public bool IsActive { get; set; }
    }
}
