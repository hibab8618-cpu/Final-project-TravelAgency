namespace TravelAgency.Helpers
{
    // Loads a picture from the Images folder (the pictures are copied next to the program).
    // Used only for the design: the background of the Login and Dashboard windows,
    // and the band at the top of the other windows.
    public static class Pictures
    {
        public static Image Load(string fileName)
        {
            try
            {
                return Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Images", fileName));
            }
            catch (Exception)
            {
                return null;   // picture missing: the window simply keeps its colour
            }
        }
    }
}
