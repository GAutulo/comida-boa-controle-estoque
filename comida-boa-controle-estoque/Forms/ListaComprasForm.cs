using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using RestauranteCompras.DAO;
using RestauranteCompras.Models;

namespace RestauranteCompras.Forms
{
    public partial class ListaComprasForm : Form
    {
        private ProdutoDAO produtoDAO = new ProdutoDAO();
        private MovimentacaoDAO movimentacaoDAO = new MovimentacaoDAO();

        public ListaComprasForm()
        {
            InitializeComponent();
            ConfigurarGrid();
            Carregar();
        }

        private void ConfigurarGrid()
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();

            DataGridViewCheckBoxColumn colComprar = new DataGridViewCheckBoxColumn();
            colComprar.Name = "Selecionado";
            colComprar.HeaderText = "Comprar";
            colComprar.Width = 80;
            grid.Columns.Add(colComprar);

            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "Id", DataPropertyName = "Id", Visible = false });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nome", HeaderText = "Produto", DataPropertyName = "Nome", ReadOnly = true, FillWeight = 180 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Categoria", HeaderText = "Categoria", DataPropertyName = "Categoria", ReadOnly = true, FillWeight = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Unidade", HeaderText = "Unidade", DataPropertyName = "Unidade", ReadOnly = true, FillWeight = 70 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "QuantidadeAtual", HeaderText = "Atual", DataPropertyName = "QuantidadeAtual", ReadOnly = true, FillWeight = 80 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "EstoqueMinimo", HeaderText = "Mínimo", DataPropertyName = "EstoqueMinimo", ReadOnly = true, FillWeight = 80 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "QuantidadeCompra", HeaderText = "Qtd. Compra", DataPropertyName = "QuantidadeCompra", ReadOnly = false, FillWeight = 95 });
            DataGridViewTextBoxColumn preco = new DataGridViewTextBoxColumn { Name = "PrecoEntrada", HeaderText = "Preço Unitário", DataPropertyName = "PrecoCompra", ReadOnly = false, FillWeight = 95 };
            preco.DefaultCellStyle.Format = "N2";
            grid.Columns.Add(preco);
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Status", DataPropertyName = "Status", ReadOnly = true, FillWeight = 90 });
        }

        private void Carregar()
        {
            grid.DataSource = null;
            grid.DataSource = produtoDAO.ListarParaCompra();

            foreach (DataGridViewRow row in grid.Rows)
            {
                row.Cells["Selecionado"].Value = false;
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            Carregar();
        }

        private void Sair(object sender, EventArgs e)
        {
            Close();
        }

        private void ColorirLinhas(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (!grid.Columns.Contains("Status")) return;
            object statusObj = grid.Rows[e.RowIndex].Cells["Status"].Value;
            string status = statusObj == null ? "" : statusObj.ToString();

            if (status == "CRÍTICO")
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
            else if (status == "COMPRAR")
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LemonChiffon;
        }


        private bool TryParseDecimal(object valor, out double numero)
        {
            string texto = Convert.ToString(valor);

            if (double.TryParse(texto, NumberStyles.Any, CultureInfo.CurrentCulture, out numero))
                return true;

            texto = (texto ?? string.Empty).Replace(",", ".");
            return double.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out numero);
        }

        private void RegistrarEntradas(object sender, EventArgs e)
        {
            grid.EndEdit();

            int total = 0;
            foreach (DataGridViewRow row in grid.Rows)
            {
                bool selecionado = false;
                if (row.Cells["Selecionado"].Value != null)
                    bool.TryParse(row.Cells["Selecionado"].Value.ToString(), out selecionado);

                if (!selecionado) continue;

                Produto produto = row.DataBoundItem as Produto;
                if (produto == null) continue;

                double quantidade;
                double preco;

                if (!TryParseDecimal(row.Cells["QuantidadeCompra"].Value, out quantidade) || quantidade <= 0)
                {
                    MessageBox.Show("Informe uma quantidade válida para o produto: " + produto.Nome);
                    return;
                }

                if (!TryParseDecimal(row.Cells["PrecoEntrada"].Value, out preco) || preco <= 0)
                {
                    MessageBox.Show("Informe um preço unitário válido para o produto: " + produto.Nome);
                    return;
                }

                movimentacaoDAO.Registrar(new Movimentacao
                {
                    ProdutoId = produto.Id,
                    Tipo = "Entrada",
                    Quantidade = quantidade,
                    PrecoUnitario = preco,
                    Observacao = "Entrada registrada pela lista de compras"
                });

                total++;
            }

            if (total == 0)
            {
                MessageBox.Show("Marque pelo menos um item para registrar a entrada.");
                return;
            }

            MessageBox.Show("Entrada registrada com sucesso para " + total + " item(ns).");
            Carregar();
        }
    }
}
