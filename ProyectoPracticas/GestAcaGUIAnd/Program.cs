using GestAca.Persistence;
using GestAca.Services;

namespace GestAcaGUIAnd
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            IGestAcaService service = new GestAcaService(new GestAca.Persistence.EntityFrameworkDAL(new GestAca.Persistence.GestAcaDbContext()));
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GestAcaApp(service));
        }
    }
}