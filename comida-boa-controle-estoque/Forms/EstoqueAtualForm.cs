using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RestauranteCompras.DAO;

namespace RestauranteCompras.Forms
{
    public partial class EstoqueAtualForm : Form
    {
        private ProdutoDAO produtoDAO = new ProdutoDAO();
        private CategoriaDAO categoriaDAO = new CategoriaDAO();

        public EstoqueAtualForm()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            CarregarCategorias();
            CarregarEstoque();
        }

        private void CarregarCategorias()
        {
            var categorias = categoriaDAO.Listar();
            categorias.Insert(0, new Models.Categoria { Id = 0, Nome = "Todas" });
            cboCategoria.DataSource = categorias;
            cboCategoria.DisplayMember = "Nome";
            cboCategoria.ValueMember = "Id";
        }

        private void CarregarEstoque()
        {
            string filtro = txtPesquisa.Text.Trim();
            int categoriaId = cboCategoria.SelectedValue is int ? (int)cboCategoria.SelectedValue : 0;
            var produtos = produtoDAO.Listar(filtro);

            if (categoriaId > 0)
                produtos = produtos.Where(p => p.CategoriaId == categoriaId).ToList();

            var dados = produtos.Select(p => new
            {
                Codigo = p.Id,
                Produto = p.Nome,
                Categoria = p.Categoria,
                Unidade = p.Unidade,
                QuantidadeAtual = p.QuantidadeAtual,
                EstoqueMinimo = p.EstoqueMinimo,
                QuantidadeCritica = p.QuantidadeCritica,
                PrecoMedio = p.PrecoMedio,
                Status = p.QuantidadeAtual <= p.QuantidadeCritica ? "CRÍTICO" :
                         p.QuantidadeAtual < p.EstoqueMinimo ? "ABAIXO DO MÍNIMO" : "NORMAL"
            }).ToList();

            dgvEstoque.DataSource = dados;
            if (dgvEstoque.Columns.Contains("PrecoMedio"))
            {
                dgvEstoque.Columns["PrecoMedio"].HeaderText = "Preço Médio";
                dgvEstoque.Columns["PrecoMedio"].DefaultCellStyle.Format = "C2";
            }
            AplicarCores();
            lblResumo.Text = "Itens exibidos: " + dados.Count + "  |  Críticos: " + dados.Count(x => x.Status == "CRÍTICO") + "  |  Abaixo do mínimo: " + dados.Count(x => x.Status == "ABAIXO DO MÍNIMO");
        }

        private void AplicarCores()
        {
            foreach (DataGridViewRow row in dgvEstoque.Rows)
            {
                if (row.Cells["Status"].Value == null) continue;
                string status = row.Cells["Status"].Value.ToString();

                if (status == "CRÍTICO")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(120, 0, 0);
                }
                else if (status == "ABAIXO DO MÍNIMO")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 200);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(120, 80, 0);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 245, 225);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(0, 90, 35);
                }
            }
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            CarregarEstoque();
        }

        private void cboCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregarEstoque();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarEstoque();
        }

        private void Sair(object sender, EventArgs e)
        {
            Close();
        }
    }
}
