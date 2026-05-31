namespace RestauranteCompras.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem menuInicio;
        private System.Windows.Forms.ToolStripMenuItem menuProdutos;
        private System.Windows.Forms.ToolStripMenuItem menuEstoqueAtual;
        private System.Windows.Forms.ToolStripMenuItem menuEstoque;
        private System.Windows.Forms.ToolStripMenuItem menuCompras;
        private System.Windows.Forms.ToolStripMenuItem menuAtualizar;
        private System.Windows.Forms.ToolStripMenuItem menuSobre;
        private System.Windows.Forms.ToolStripMenuItem menuSair;
        private System.Windows.Forms.Panel panelTopo;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Label lblIconeRestaurante;
        private System.Windows.Forms.Label lblNomeRestaurante;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label lblProdutos;
        private System.Windows.Forms.Label lblCriticos;
        private System.Windows.Forms.Label lblComprar;
        private System.Windows.Forms.Label lblTotalEstoque;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuPrincipal = new System.Windows.Forms.MenuStrip();
            this.menuInicio = new System.Windows.Forms.ToolStripMenuItem();
            this.menuProdutos = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEstoqueAtual = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEstoque = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCompras = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAtualizar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSobre = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSair = new System.Windows.Forms.ToolStripMenuItem();
            this.panelTopo = new System.Windows.Forms.Panel();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblIconeRestaurante = new System.Windows.Forms.Label();
            this.lblNomeRestaurante = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.title = new System.Windows.Forms.Label();
            this.lblProdutos = new System.Windows.Forms.Label();
            this.lblCriticos = new System.Windows.Forms.Label();
            this.lblComprar = new System.Windows.Forms.Label();
            this.lblTotalEstoque = new System.Windows.Forms.Label();
            this.menuPrincipal.SuspendLayout();
            this.panelTopo.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuPrincipal
            // 
            this.menuPrincipal.BackColor = System.Drawing.Color.FromArgb(38, 38, 38);
            this.menuPrincipal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.menuPrincipal.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuInicio,
            this.menuProdutos,
            this.menuEstoqueAtual,
            this.menuEstoque,
            this.menuCompras,
            this.menuAtualizar,
            this.menuSobre,
            this.menuSair});
            this.menuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.menuPrincipal.Name = "menuPrincipal";
            this.menuPrincipal.Padding = new System.Windows.Forms.Padding(10, 3, 0, 3);
            this.menuPrincipal.Size = new System.Drawing.Size(1100, 29);
            this.menuPrincipal.TabIndex = 0;
            // 
            // menuInicio
            // 
            this.menuInicio.ForeColor = System.Drawing.Color.White;
            this.menuInicio.Name = "menuInicio";
            this.menuInicio.Size = new System.Drawing.Size(59, 23);
            this.menuInicio.Text = "Início";
            this.menuInicio.Click += new System.EventHandler(this.menuInicio_Click);
            // 
            // menuProdutos
            // 
            this.menuProdutos.ForeColor = System.Drawing.Color.White;
            this.menuProdutos.Name = "menuProdutos";
            this.menuProdutos.Size = new System.Drawing.Size(134, 23);
            this.menuProdutos.Text = "Cadastro de Itens";
            this.menuProdutos.Click += new System.EventHandler(this.menuProdutos_Click);
            // 
            // menuEstoqueAtual
            // 
            this.menuEstoqueAtual.ForeColor = System.Drawing.Color.White;
            this.menuEstoqueAtual.Name = "menuEstoqueAtual";
            this.menuEstoqueAtual.Size = new System.Drawing.Size(110, 23);
            this.menuEstoqueAtual.Text = "Estoque Atual";
            this.menuEstoqueAtual.Click += new System.EventHandler(this.menuEstoqueAtual_Click);
            // 
            // menuEstoque
            // 
            this.menuEstoque.ForeColor = System.Drawing.Color.White;
            this.menuEstoque.Name = "menuEstoque";
            this.menuEstoque.Size = new System.Drawing.Size(140, 23);
            this.menuEstoque.Text = "Saída de Ingredientes";
            this.menuEstoque.Click += new System.EventHandler(this.menuEstoque_Click);
            // 
            // menuCompras
            // 
            this.menuCompras.ForeColor = System.Drawing.Color.White;
            this.menuCompras.Name = "menuCompras";
            this.menuCompras.Size = new System.Drawing.Size(127, 23);
            this.menuCompras.Text = "Lista de Compras / Entrada";
            this.menuCompras.Click += new System.EventHandler(this.menuCompras_Click);
            // 
            // menuAtualizar
            // 
            this.menuAtualizar.ForeColor = System.Drawing.Color.White;
            this.menuAtualizar.Name = "menuAtualizar";
            this.menuAtualizar.Size = new System.Drawing.Size(84, 23);
            this.menuAtualizar.Text = "Atualizar";
            this.menuAtualizar.Click += new System.EventHandler(this.menuAtualizar_Click);
            // 
            // menuSobre
            // 
            this.menuSobre.ForeColor = System.Drawing.Color.White;
            this.menuSobre.Name = "menuSobre";
            this.menuSobre.Size = new System.Drawing.Size(57, 23);
            this.menuSobre.Text = "Sobre";
            this.menuSobre.Click += new System.EventHandler(this.menuSobre_Click);
            // 
            // menuSair
            // 
            this.menuSair.ForeColor = System.Drawing.Color.White;
            this.menuSair.Name = "menuSair";
            this.menuSair.Size = new System.Drawing.Size(47, 23);
            this.menuSair.Text = "Sair";
            this.menuSair.Click += new System.EventHandler(this.menuSair_Click);
            // 
            // panelTopo
            // 
            this.panelTopo.BackColor = System.Drawing.Color.FromArgb(245, 238, 225);
            this.panelTopo.Controls.Add(this.panelLogo);
            this.panelTopo.Controls.Add(this.lblNomeRestaurante);
            this.panelTopo.Controls.Add(this.lblSubtitulo);
            this.panelTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopo.Location = new System.Drawing.Point(0, 29);
            this.panelTopo.Name = "panelTopo";
            this.panelTopo.Size = new System.Drawing.Size(1100, 150);
            this.panelTopo.TabIndex = 1;
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.panelLogo.Controls.Add(this.lblIconeRestaurante);
            this.panelLogo.Location = new System.Drawing.Point(35, 25);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(100, 100);
            this.panelLogo.TabIndex = 0;
            // 
            // lblIconeRestaurante
            // 
            this.lblIconeRestaurante.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIconeRestaurante.Font = new System.Drawing.Font("Segoe UI Emoji", 34F, System.Drawing.FontStyle.Bold);
            this.lblIconeRestaurante.ForeColor = System.Drawing.Color.White;
            this.lblIconeRestaurante.Location = new System.Drawing.Point(0, 0);
            this.lblIconeRestaurante.Name = "lblIconeRestaurante";
            this.lblIconeRestaurante.Size = new System.Drawing.Size(100, 100);
            this.lblIconeRestaurante.TabIndex = 0;
            this.lblIconeRestaurante.Text = "🍽";
            this.lblIconeRestaurante.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNomeRestaurante
            // 
            this.lblNomeRestaurante.AutoSize = true;
            this.lblNomeRestaurante.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblNomeRestaurante.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblNomeRestaurante.Location = new System.Drawing.Point(160, 33);
            this.lblNomeRestaurante.Name = "lblNomeRestaurante";
            this.lblNomeRestaurante.Size = new System.Drawing.Size(246, 51);
            this.lblNomeRestaurante.TabIndex = 1;
            this.lblNomeRestaurante.Text = "Comida Boa";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblSubtitulo.Location = new System.Drawing.Point(165, 91);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(381, 21);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Sistema de controle de estoque e lista de compras";
            // 
            // title
            // 
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.title.Location = new System.Drawing.Point(35, 210);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(239, 30);
            this.title.TabIndex = 2;
            this.title.Text = "Dashboard do Estoque";
            // 
            // lblProdutos
            // 
            this.lblProdutos.Location = new System.Drawing.Point(40, 270);
            this.lblProdutos.Name = "lblProdutos";
            this.lblProdutos.Size = new System.Drawing.Size(240, 95);
            this.lblProdutos.TabIndex = 3;
            // 
            // lblCriticos
            // 
            this.lblCriticos.Location = new System.Drawing.Point(305, 270);
            this.lblCriticos.Name = "lblCriticos";
            this.lblCriticos.Size = new System.Drawing.Size(240, 95);
            this.lblCriticos.TabIndex = 4;
            // 
            // lblComprar
            // 
            this.lblComprar.Location = new System.Drawing.Point(570, 270);
            this.lblComprar.Name = "lblComprar";
            this.lblComprar.Size = new System.Drawing.Size(240, 95);
            this.lblComprar.TabIndex = 5;
            // 
            // lblTotalEstoque
            // 
            this.lblTotalEstoque.Location = new System.Drawing.Point(835, 270);
            this.lblTotalEstoque.Name = "lblTotalEstoque";
            this.lblTotalEstoque.Size = new System.Drawing.Size(240, 95);
            this.lblTotalEstoque.TabIndex = 6;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 620);
            this.Controls.Add(this.lblTotalEstoque);
            this.Controls.Add(this.lblComprar);
            this.Controls.Add(this.lblCriticos);
            this.Controls.Add(this.lblProdutos);
            this.Controls.Add(this.title);
            this.Controls.Add(this.panelTopo);
            this.Controls.Add(this.menuPrincipal);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuPrincipal;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Comida Boa - Controle de Compras e Estoque";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuPrincipal.ResumeLayout(false);
            this.menuPrincipal.PerformLayout();
            this.panelTopo.ResumeLayout(false);
            this.panelTopo.PerformLayout();
            this.panelLogo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
