using System;
using System.Drawing;
using System.Windows.Forms;
using RestauranteCompras.DAO;
using RestauranteCompras.Utils;

namespace RestauranteCompras.Forms
{
    public partial class MainForm : Form
    {
        private ProdutoDAO produtoDAO = new ProdutoDAO();

        public MainForm()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            Carregar();
            CentralizarDashboard();
            this.Resize += MainForm_Resize;
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            CentralizarDashboard();
        }

        private void CentralizarDashboard()
        {
            int larguraTotal = 4 * 240 + 3 * 25;
            int inicioX = Math.Max(35, (this.ClientSize.Width - larguraTotal) / 2);
            int inicioY = Math.Max(panelTopo.Bottom + 60, (this.ClientSize.Height - 170) / 2);
            title.Location = new Point(inicioX, inicioY - 60);
            lblProdutos.Location = new Point(inicioX, inicioY);
            lblCriticos.Location = new Point(inicioX + 265, inicioY);
            lblComprar.Location = new Point(inicioX + 530, inicioY);
            lblTotalEstoque.Location = new Point(inicioX + 795, inicioY);
        }

        private void Abrir(Form form)
        {
            form.WindowState = FormWindowState.Maximized;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.ShowDialog();
            Carregar();
        }

        private void menuInicio_Click(object sender, EventArgs e)
        {
            Carregar();
        }

        private void menuProdutos_Click(object sender, EventArgs e)
        {
            Abrir(new ProdutosForm());
        }

        private void menuEstoqueAtual_Click(object sender, EventArgs e)
        {
            Abrir(new EstoqueAtualForm());
        }

        private void menuEstoque_Click(object sender, EventArgs e)
        {
            Abrir(new EstoqueForm());
        }

        private void menuCompras_Click(object sender, EventArgs e)
        {
            Abrir(new ListaComprasForm());
        }

        private void menuAtualizar_Click(object sender, EventArgs e)
        {
            Carregar();
        }

        private void menuSobre_Click(object sender, EventArgs e)
        {
            using (var form = new SobreForm())
            {
                form.ShowDialog(this);
            }
        }

        private void menuSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Card(Label label, string titulo, int valor, Color cor)
        {
            label.Text = titulo + Environment.NewLine + valor;
            label.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.BackColor = cor;
            label.ForeColor = Color.White;
            label.BorderStyle = BorderStyle.FixedSingle;
        }

        private void Carregar()
        {
            Card(lblProdutos, "Produtos cadastrados", produtoDAO.TotalProdutos(), AppStyle.Primary);
            Card(lblCriticos, "Itens críticos", produtoDAO.TotalCriticos(), AppStyle.Danger);
            Card(lblComprar, "Itens para comprar", produtoDAO.TotalParaComprar(), AppStyle.Warning);
            Card(lblTotalEstoque, "Total em estoque", (int)produtoDAO.TotalQuantidadeEstoque(), AppStyle.Success);
            CentralizarDashboard();
        }
    }
}
