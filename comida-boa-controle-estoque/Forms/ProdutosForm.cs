using System;
using System.Windows.Forms;
using RestauranteCompras.DAO;
using RestauranteCompras.Models;

namespace RestauranteCompras.Forms
{
    public partial class ProdutosForm : Form
    {
        private ProdutoDAO produtoDAO = new ProdutoDAO();
        private CategoriaDAO categoriaDAO = new CategoriaDAO();
        private int produtoId = 0;
        public ProdutosForm(){ InitializeComponent(); CarregarCategorias(); CarregarGrid(); }
        private void CarregarCategorias(){ cboCategoria.DataSource = categoriaDAO.Listar(); cboCategoria.DisplayMember="Nome"; cboCategoria.ValueMember="Id"; }
        private void CarregarGrid(){ grid.DataSource = produtoDAO.Listar(txtBusca.Text); if(grid.Columns.Contains("CategoriaId")) grid.Columns["CategoriaId"].Visible=false; if(grid.Columns.Contains("QuantidadeSugeridaCompra")) grid.Columns["QuantidadeSugeridaCompra"].Visible=false; if(grid.Columns.Contains("PrecoMedio")){ grid.Columns["PrecoMedio"].HeaderText="Preço Médio"; grid.Columns["PrecoMedio"].DefaultCellStyle.Format="C2"; } }
        private void txtBusca_TextChanged(object sender, EventArgs e){ CarregarGrid(); }
        private void SelecionarProduto(object sender, DataGridViewCellEventArgs e){ if(e.RowIndex<0)return; Produto p=(Produto)grid.Rows[e.RowIndex].DataBoundItem; produtoId=p.Id; txtNome.Text=p.Nome; cboCategoria.SelectedValue=p.CategoriaId; txtUnidade.Text=p.Unidade; numAtual.Value=(decimal)p.QuantidadeAtual; numMinimo.Value=(decimal)p.EstoqueMinimo; numCritica.Value=(decimal)p.QuantidadeCritica; numPrecoMedio.Value=(decimal)p.PrecoMedio; }
        private void btnNovo_Click(object sender, EventArgs e){ Limpar(); }
        private void Salvar(object sender, EventArgs e){ if(string.IsNullOrWhiteSpace(txtNome.Text)){ MessageBox.Show("Informe o nome do item."); return; } Produto p=new Produto{ Id=produtoId, Nome=txtNome.Text.Trim(), CategoriaId=(int)cboCategoria.SelectedValue, Unidade=txtUnidade.Text.Trim(), QuantidadeAtual=(double)numAtual.Value, EstoqueMinimo=(double)numMinimo.Value, QuantidadeCritica=(double)numCritica.Value, PrecoMedio=(double)numPrecoMedio.Value}; produtoDAO.Salvar(p); Limpar(); CarregarGrid(); MessageBox.Show("Item salvo com sucesso."); }
        private void Excluir(object sender, EventArgs e){ if(produtoId==0)return; if(MessageBox.Show("Deseja excluir este item?","Confirmar",MessageBoxButtons.YesNo)==DialogResult.Yes){ produtoDAO.Excluir(produtoId); Limpar(); CarregarGrid(); } }
        private void Sair(object sender, EventArgs e){ Close(); }
        private void Limpar(){ produtoId=0; txtNome.Clear(); txtUnidade.Text="kg"; numAtual.Value=0; numMinimo.Value=0; numCritica.Value=0; numPrecoMedio.Value=0; if(cboCategoria.Items.Count>0)cboCategoria.SelectedIndex=0; }
    }
}
