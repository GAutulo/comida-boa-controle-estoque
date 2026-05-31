using System;
using System.IO;

namespace RestauranteCompras.Database
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database");
            Directory.CreateDirectory(dir);
            string db = Path.Combine(dir, "restaurante.db");

            if (!File.Exists(db))
            {
                string source = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "script_banco.sql");
                using (var conn = DbConnectionFactory.CreateConnection())
                {
                    conn.Open();
                    string sql = File.Exists(source) ? File.ReadAllText(source) : string.Empty;
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            AplicarMigracoes();
        }

        private static void AplicarMigracoes()
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    try { cmd.CommandText = "ALTER TABLE produtos ADD COLUMN preco_medio REAL NOT NULL DEFAULT 0"; cmd.ExecuteNonQuery(); } catch { }
                    try { cmd.CommandText = "ALTER TABLE movimentacoes ADD COLUMN preco_unitario REAL"; cmd.ExecuteNonQuery(); } catch { }
                }
            }
        }
    }
}
