using System.Collections.Generic;
using RestauranteCompras.Database;
using RestauranteCompras.Models;

namespace RestauranteCompras.DAO
{
    public class CategoriaDAO
    {
        public List<Categoria> Listar()
        {
            List<Categoria> lista = new List<Categoria>();
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT id, nome FROM categorias ORDER BY nome";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Categoria { Id = reader.GetInt32(0), Nome = reader.GetString(1) });
                        }
                    }
                }
            }
            return lista;
        }
    }
}
