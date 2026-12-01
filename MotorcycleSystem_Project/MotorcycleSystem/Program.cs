using System;
using System.Windows.Forms;

namespace MotorcycleSystem;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Db.ConnectionString = AppConfig.Load().ConnectionString;
        if (!Startup()) return;

        while (true)
        {
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) break;
            }
            var main = new MainForm();
            Application.Run(main);
            bool again = main.LoggedOut;
            main.Dispose();
            if (!again) break;
        }
    }

    // Connects to SQL Server and creates MotorcycleDB automatically on first run.
    private static bool Startup()
    {
        while (true)
        {
            string message;
            try
            {
                Db.EnsureDatabase();
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            using (var f = new ConnectionForm(message))
            {
                if (f.ShowDialog() != DialogResult.OK) return false;
            }
        }
    }
}
