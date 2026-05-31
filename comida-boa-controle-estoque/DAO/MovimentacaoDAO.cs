using System;
using RestauranteCompras.Database;
using RestauranteCompras.Models;

namespace RestauranteCompras.DAO
{
    public class MovimentacaoDAO
    {
        public void Registrar(Movimentacao m)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    using (var mov = conn.CreateCommand())
                    {
                        mov.Transaction = tx;
                        mov.CommandText = @"INSERT INTO movimentacoes (produto_id, tipo, quantidade, preco_unitario, data_movimentacao, observacao)
                                            VALUES ($produto, $tipo, $quantidade, $preco, $data, $obs)";
                        mov.Parameters.AddWithValue("$produto", m.ProdutoId);
                        mov.Parameters.AddWithValue("$tipo", m.Tipo);
                        mov.Parameters.AddWithValue("$quantidade", m.Quantidade);
                        mov.Parameters.AddWithValue("$preco", m.Tipo == "Entrada" ? (object)m.PrecoUnitario : DBNull.Value);
                        mov.Parameters.AddWithValue("$data", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        mov.Parameters.AddWithValue("$obs", m.Observacao ?? "");
                        mov.ExecuteNonQuery();
                    }

                    using (var upd = conn.CreateCommand())
                    {
                        upd.Transaction = tx;
                        string operador = m.Tipo == "Entrada" ? "+" : "-";
                        upd.CommandText = "UPDATE produtos SET quantidade_atual = quantidade_atual " + operador + " $quantidade WHERE id = $produto";
                        upd.Parameters.AddWithValue("$quantidade", m.Quantidade);
                        upd.Parameters.AddWithValue("$produto", m.ProdutoId);
                        upd.ExecuteNonQuery();
                    }

                    if (m.Tipo == "Entrada")
                    {
                        using (var preco = conn.CreateCommand())
                        {
                            preco.Transaction = tx;
                            preco.CommandText = @"UPDATE produtos SET preco_medio = IFNULL((
                                                   SELECT AVG(preco_unitario) FROM (
                                                       SELECT preco_unitario FROM movimentacoes
                                                       WHERE produto_id = $produto AND tipo = 'Entrada' AND preco_unitario IS NOT NULL
                                                       ORDER BY data_movimentacao DESC, id DESC LIMIT 5
                                                   )
                                               ), 0) WHERE id = $produto";
                            preco.Parameters.AddWithValue("$produto", m.ProdutoId);
                            preco.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
            }
        }
    }
}
