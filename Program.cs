using System;
using System.Windows.Forms;
using NewMag.WinApp.Data;
using NewMag.WinApp.Forms;

namespace NewMag.WinApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                using (var db = new AppDbContext())
                {
                    DbInitializer.Initialize(db);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}");
            }

            Application.Run(new LoginForm());
        }
    }
}