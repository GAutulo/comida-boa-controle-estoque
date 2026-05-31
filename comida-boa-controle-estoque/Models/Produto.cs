using System;

namespace RestauranteCompras.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int CategoriaId { get; set; }
        public string Categoria { get; set; }
        public string Unidade { get; set; }
        public double QuantidadeAtual { get; set; }
        public double EstoqueMinimo { get; set; }
        public double QuantidadeCritica { get; set; }
        public double PrecoMedio { get; set; }

        // Campos usados somente na tela de Lista de Compras.
        // Eles precisam ter get e set para o DataGridView permitir edição direta.
        public double QuantidadeCompra { get; set; }
        public double PrecoCompra { get; set; }

        public string Status
        {
            get
            {
                if (QuantidadeAtual <= QuantidadeCritica) return "CRÍTICO";
                if (QuantidadeAtual < EstoqueMinimo) return "COMPRAR";
                return "OK";
            }
        }

        public double QuantidadeSugeridaCompra
        {
            get { return Math.Max(0, EstoqueMinimo - QuantidadeAtual); }
        }
    }
}
