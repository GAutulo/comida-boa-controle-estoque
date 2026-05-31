namespace RestauranteCompras.Models
{
    public class Movimentacao
    {
        public int ProdutoId { get; set; }
        public string Tipo { get; set; }
        public double Quantidade { get; set; }
        public double PrecoUnitario { get; set; }
        public string Observacao { get; set; }
    }
}
