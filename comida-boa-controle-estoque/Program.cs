using System;
using System.Windows.Forms;
using RestauranteCompras.Database;
using RestauranteCompras.Forms;

namespace RestauranteCompras
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            DbInitializer.Initialize();
            Application.Run(new LoginForm());
        }
    }
}
