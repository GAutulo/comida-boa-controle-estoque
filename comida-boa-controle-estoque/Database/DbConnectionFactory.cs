using System;
using System.IO;
using System.Data.SQLite;

namespace RestauranteCompras.Database
{
    public static class DbConnectionFactory
    {
        public static string DatabasePath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "restaurante.db"); }
        }

        public static SQLiteConnection CreateConnection()
        {
            return new SQLiteConnection("Data Source=" + DatabasePath);
        }
    }
}
