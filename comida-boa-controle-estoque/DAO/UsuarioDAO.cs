using System;
using RestauranteCompras.Database;

namespace RestauranteCompras.DAO
{
    public class UsuarioDAO
    {
        public bool ValidarLogin(string login, string senha)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM usuarios WHERE login = $login AND senha = $senha";
                    cmd.Parameters.AddWithValue("$login", login);
                    cmd.Parameters.AddWithValue("$senha", senha);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }
    }
}
