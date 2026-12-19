using TravelAgency.Data;
using TravelAgency.Forms;
using TravelAgency.Helpers;

namespace TravelAgency
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1) Create the database file and tables (only the first time).
            try
            {
                Db.CreateDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not create the database:\n" + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2) Login -> Main window. After "Log out" we show the Login window again.
            while (true)
            {
                LoginForm login = new LoginForm();
                if (login.ShowDialog() != DialogResult.OK)
                    break;   // the user pressed Exit

                MainForm main = new MainForm();
                Application.Run(main);

                if (!main.LoggedOut)
                    break;   // the user closed the program

                Session.CurrentUser = null;
            }
        }
    }
}
