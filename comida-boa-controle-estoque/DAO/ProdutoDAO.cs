using System;
using System.Collections.Generic;
using System.Linq;
using RestauranteCompras.Database;
using RestauranteCompras.Models;

namespace RestauranteCompras.DAO
{
    public class ProdutoDAO
    {
        public List<Produto> Listar(string filtro)
        {
            List<Produto> lista = new List<Produto>();
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"SELECT p.id, p.nome, p.categoria_id, c.nome, p.unidade, p.quantidade_atual, p.estoque_minimo, p.quantidade_critica, IFNULL(p.preco_medio,0)
                                        FROM produtos p JOIN categorias c ON c.id = p.categoria_id
                                        WHERE p.ativo = 1 AND p.nome LIKE $filtro ORDER BY p.nome";
                    cmd.Parameters.AddWithValue("$filtro", "%" + filtro + "%");
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            lista.Add(new Produto
                            {
                                Id = r.GetInt32(0),
                                Nome = r.GetString(1),
                                CategoriaId = r.GetInt32(2),
                                Categoria = r.GetString(3),
                                Unidade = r.GetString(4),
                                QuantidadeAtual = r.GetDouble(5),
                                EstoqueMinimo = r.GetDouble(6),
                                QuantidadeCritica = r.GetDouble(7),
                                PrecoMedio = r.GetDouble(8)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public List<Produto> Listar()
        {
            return Listar("");
        }

        public List<Produto> ListarParaCompra()
        {
            List<Produto> lista = Listar().Where(p => p.QuantidadeAtual < p.EstoqueMinimo).ToList();

            foreach (Produto p in lista)
            {
                p.QuantidadeCompra = Math.Max(0, p.EstoqueMinimo - p.QuantidadeAtual);
                p.PrecoCompra = p.PrecoMedio > 0 ? p.PrecoMedio : 0;
            }

            return lista;
        }

        public int TotalProdutos() { return Listar().Count; }
        public int TotalCriticos() { return Listar().Count(p => p.QuantidadeAtual <= p.QuantidadeCritica); }
        public int TotalParaComprar() { return ListarParaCompra().Count; }
        public double TotalQuantidadeEstoque() { return Listar().Sum(p => p.QuantidadeAtual); }

        public void Salvar(Produto p)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    if (p.Id == 0)
                    {
                        cmd.CommandText = @"INSERT INTO produtos (nome, categoria_id, unidade, quantidade_atual, estoque_minimo, quantidade_critica, preco_medio)
                                            VALUES ($nome, $categoria, $unidade, $atual, $minimo, $critica, $precoMedio)";
                    }
                    else
                    {
                        cmd.CommandText = @"UPDATE produtos SET nome=$nome, categoria_id=$categoria, unidade=$unidade, quantidade_atual=$atual,
                                            estoque_minimo=$minimo, quantidade_critica=$critica, preco_medio=$precoMedio WHERE id=$id";
                        cmd.Parameters.AddWithValue("$id", p.Id);
                    }

                    cmd.Parameters.AddWithValue("$nome", p.Nome);
                    cmd.Parameters.AddWithValue("$categoria", p.CategoriaId);
                    cmd.Parameters.AddWithValue("$unidade", p.Unidade);
                    cmd.Parameters.AddWithValue("$atual", p.QuantidadeAtual);
                    cmd.Parameters.AddWithValue("$minimo", p.EstoqueMinimo);
                    cmd.Parameters.AddWithValue("$critica", p.QuantidadeCritica);
                    cmd.Parameters.AddWithValue("$precoMedio", p.PrecoMedio);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Excluir(int id)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE produtos SET ativo = 0 WHERE id = $id";
                    cmd.Parameters.AddWithValue("$id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
