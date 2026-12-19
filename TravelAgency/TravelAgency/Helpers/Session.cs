using TravelAgency.Models;

namespace TravelAgency.Helpers
{
    // Remembers who is logged in. "static" = one copy for the whole program
    // (like the static AppData class in Week 7), so every form can read it.
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static bool IsAdmin()
        {
            return CurrentUser != null && CurrentUser.Role == "Admin";
        }
    }
}
