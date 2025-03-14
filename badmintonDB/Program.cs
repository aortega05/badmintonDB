namespace badmintonDB
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            /*ApplicationConfiguration.Initialize();
            Application.Run(new Presentation.frmCountries());
            Application.Run(new Presentation.frmTournaments());
            Application.Run(new Presentation.frmPlayers());*/
            Application.Run(new Presentation.frmMain());
        }
    }
}