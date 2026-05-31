namespace RestauranteCompras.Forms
{
    partial class ProdutosForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.TextBox txtUnidade;
        private System.Windows.Forms.NumericUpDown numAtual;
        private System.Windows.Forms.NumericUpDown numMinimo;
        private System.Windows.Forms.NumericUpDown numCritica;
        private System.Windows.Forms.NumericUpDown numPrecoMedio;
        private System.Windows.Forms.TextBox txtBusca;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Panel panelFormulario;
        private System.Windows.Forms.Panel panelLista;
        private System.Windows.Forms.Panel panelBusca;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.cboCategoria = new System.Windows.Forms.ComboBox();
            this.txtUnidade = new System.Windows.Forms.TextBox();
            this.numAtual = new System.Windows.Forms.NumericUpDown();
            this.numMinimo = new System.Windows.Forms.NumericUpDown();
            this.numCritica = new System.Windows.Forms.NumericUpDown();
            this.numPrecoMedio = new System.Windows.Forms.NumericUpDown();
            this.txtBusca = new System.Windows.Forms.TextBox();
            this.btnNovo = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.panelFormulario = new System.Windows.Forms.Panel();
            this.panelLista = new System.Windows.Forms.Panel();
            this.panelBusca = new System.Windows.Forms.Panel();
            System.Windows.Forms.Label title = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblNome = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblCategoria = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblUnidade = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblAtual = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblMinimo = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblCritica = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblPrecoMedio = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblPesquisa = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAtual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinimo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCritica)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecoMedio)).BeginInit();
            this.panelFormulario.SuspendLayout();
            this.panelLista.SuspendLayout();
            this.panelBusca.SuspendLayout();
            this.SuspendLayout();
            // title
            title.AutoSize = true;
            title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            title.Location = new System.Drawing.Point(25, 20);
            title.Text = "Cadastro de Itens";
            // panelFormulario
            this.panelFormulario.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.panelFormulario.Controls.Add(title);
            this.panelFormulario.Controls.Add(lblNome);
            this.panelFormulario.Controls.Add(this.txtNome);
            this.panelFormulario.Controls.Add(lblCategoria);
            this.panelFormulario.Controls.Add(this.cboCategoria);
            this.panelFormulario.Controls.Add(lblUnidade);
            this.panelFormulario.Controls.Add(this.txtUnidade);
            this.panelFormulario.Controls.Add(lblAtual);
            this.panelFormulario.Controls.Add(this.numAtual);
            this.panelFormulario.Controls.Add(lblMinimo);
            this.panelFormulario.Controls.Add(this.numMinimo);
            this.panelFormulario.Controls.Add(lblCritica);
            this.panelFormulario.Controls.Add(this.numCritica);
            this.panelFormulario.Controls.Add(lblPrecoMedio);
            this.panelFormulario.Controls.Add(this.numPrecoMedio);
            this.panelFormulario.Controls.Add(this.btnNovo);
            this.panelFormulario.Controls.Add(this.btnSalvar);
            this.panelFormulario.Controls.Add(this.btnExcluir);
            this.panelFormulario.Controls.Add(this.btnSair);
            this.panelFormulario.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelFormulario.Location = new System.Drawing.Point(0, 0);
            this.panelFormulario.Name = "panelFormulario";
            this.panelFormulario.Padding = new System.Windows.Forms.Padding(20);
            this.panelFormulario.Size = new System.Drawing.Size(430, 681);
            // labels and inputs
            lblNome.Location = new System.Drawing.Point(25, 80); lblNome.Size = new System.Drawing.Size(120, 23); lblNome.Text = "Nome";
            this.txtNome.Location = new System.Drawing.Point(150, 75); this.txtNome.Size = new System.Drawing.Size(250, 23);
            lblCategoria.Location = new System.Drawing.Point(25, 125); lblCategoria.Size = new System.Drawing.Size(120, 23); lblCategoria.Text = "Categoria";
            this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboCategoria.Location = new System.Drawing.Point(150, 120); this.cboCategoria.Size = new System.Drawing.Size(250, 23);
            lblUnidade.Location = new System.Drawing.Point(25, 170); lblUnidade.Size = new System.Drawing.Size(120, 23); lblUnidade.Text = "Unidade";
            this.txtUnidade.Location = new System.Drawing.Point(150, 165); this.txtUnidade.Size = new System.Drawing.Size(250, 23); this.txtUnidade.Text = "kg";
            lblAtual.Location = new System.Drawing.Point(25, 215); lblAtual.Size = new System.Drawing.Size(120, 23); lblAtual.Text = "Qtd. Atual";
            this.numAtual.DecimalPlaces = 2; this.numAtual.Maximum = 99999; this.numAtual.Location = new System.Drawing.Point(150, 210); this.numAtual.Size = new System.Drawing.Size(250, 23);
            lblMinimo.Location = new System.Drawing.Point(25, 260); lblMinimo.Size = new System.Drawing.Size(120, 23); lblMinimo.Text = "Estoque Mínimo";
            this.numMinimo.DecimalPlaces = 2; this.numMinimo.Maximum = 99999; this.numMinimo.Location = new System.Drawing.Point(150, 255); this.numMinimo.Size = new System.Drawing.Size(250, 23);
            lblCritica.Location = new System.Drawing.Point(25, 305); lblCritica.Size = new System.Drawing.Size(120, 23); lblCritica.Text = "Qtd. Crítica";
            this.numCritica.DecimalPlaces = 2; this.numCritica.Maximum = 99999; this.numCritica.Location = new System.Drawing.Point(150, 300); this.numCritica.Size = new System.Drawing.Size(250, 23);
            lblPrecoMedio.Location = new System.Drawing.Point(25, 350); lblPrecoMedio.Size = new System.Drawing.Size(120, 23); lblPrecoMedio.Text = "Preço Médio";
            this.numPrecoMedio.DecimalPlaces = 2; this.numPrecoMedio.Maximum = 999999; this.numPrecoMedio.Location = new System.Drawing.Point(150, 345); this.numPrecoMedio.Size = new System.Drawing.Size(250, 23);
            this.numPrecoMedio.ThousandsSeparator = true;
            this.btnNovo.Location = new System.Drawing.Point(25, 405); this.btnNovo.Size = new System.Drawing.Size(115, 38); this.btnNovo.Text = "Novo"; this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            this.btnSalvar.Location = new System.Drawing.Point(150, 405); this.btnSalvar.Size = new System.Drawing.Size(115, 38); this.btnSalvar.Text = "Salvar"; this.btnSalvar.Click += new System.EventHandler(this.Salvar);
            this.btnExcluir.Location = new System.Drawing.Point(275, 405); this.btnExcluir.Size = new System.Drawing.Size(125, 38); this.btnExcluir.Text = "Excluir"; this.btnExcluir.Click += new System.EventHandler(this.Excluir);
            this.btnSair.Location = new System.Drawing.Point(25, 455); this.btnSair.Size = new System.Drawing.Size(375, 38); this.btnSair.Text = "Sair"; this.btnSair.Click += new System.EventHandler(this.Sair);
            // panelLista
            this.panelLista.Controls.Add(this.grid);
            this.panelLista.Controls.Add(this.panelBusca);
            this.panelLista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLista.Location = new System.Drawing.Point(430, 0);
            this.panelLista.Name = "panelLista";
            this.panelLista.Padding = new System.Windows.Forms.Padding(20);
            this.panelLista.Size = new System.Drawing.Size(724, 681);
            // panelBusca
            this.panelBusca.Controls.Add(lblPesquisa);
            this.panelBusca.Controls.Add(this.txtBusca);
            this.panelBusca.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBusca.Location = new System.Drawing.Point(20, 20);
            this.panelBusca.Name = "panelBusca";
            this.panelBusca.Size = new System.Drawing.Size(684, 55);
            lblPesquisa.AutoSize = true; lblPesquisa.Location = new System.Drawing.Point(0, 8); lblPesquisa.Text = "Pesquisar";
            this.txtBusca.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBusca.Location = new System.Drawing.Point(85, 5); this.txtBusca.Size = new System.Drawing.Size(590, 23); this.txtBusca.TextChanged += new System.EventHandler(this.txtBusca_TextChanged);
            // grid
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(20, 75);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.RowHeadersWidth = 30;
            this.grid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.SelecionarProduto);
            // form
            this.ClientSize = new System.Drawing.Size(1154, 681);
            this.Controls.Add(this.panelLista);
            this.Controls.Add(this.panelFormulario);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ProdutosForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Itens";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAtual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinimo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCritica)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecoMedio)).EndInit();
            this.panelFormulario.ResumeLayout(false);
            this.panelFormulario.PerformLayout();
            this.panelLista.ResumeLayout(false);
            this.panelBusca.ResumeLayout(false);
            this.panelBusca.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
