using System;
using System.Windows.Forms;
using RestauranteCompras.DAO;
using RestauranteCompras.Models;

namespace RestauranteCompras.Forms
{
    public partial class EstoqueForm : Form
    {
        private ProdutoDAO produtoDAO = new ProdutoDAO();
        private MovimentacaoDAO movimentacaoDAO = new MovimentacaoDAO();

        public EstoqueForm()
        {
            InitializeComponent();
            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
            cboProduto.DataSource = produtoDAO.Listar();
            cboProduto.DisplayMember = "Nome";
            cboProduto.ValueMember = "Id";
        }

        private void Registrar(object sender, EventArgs e)
        {
            if (cboProduto.SelectedValue == null)
            {
                MessageBox.Show("Cadastre um produto antes de registrar saídas.");
                return;
            }

            Movimentacao m = new Movimentacao
            {
                ProdutoId = (int)cboProduto.SelectedValue,
                Tipo = "Saída",
                Quantidade = (double)numQuantidade.Value,
                PrecoUnitario = 0,
                Observacao = txtObs.Text.Trim()
            };

            movimentacaoDAO.Registrar(m);
            MessageBox.Show("Saída registrada com sucesso.");
            txtObs.Clear();
            numQuantidade.Value = 1;
            CarregarProdutos();
        }

        private void Sair(object sender, EventArgs e)
        {
            Close();
        }
    }
}
