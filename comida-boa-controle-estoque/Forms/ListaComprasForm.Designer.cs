namespace RestauranteCompras.Forms
{
    partial class ListaComprasForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.Button btnRegistrarEntrada;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Panel panelTopo;
        private System.Windows.Forms.Panel panelBotoes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.btnRegistrarEntrada = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.panelTopo = new System.Windows.Forms.Panel();
            this.panelBotoes = new System.Windows.Forms.Panel();
            System.Windows.Forms.Label title = new System.Windows.Forms.Label();
            System.Windows.Forms.Label info = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.panelTopo.SuspendLayout();
            this.panelBotoes.SuspendLayout();
            this.SuspendLayout();
            // panelTopo
            this.panelTopo.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.panelTopo.Controls.Add(title);
            this.panelTopo.Controls.Add(info);
            this.panelTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopo.Location = new System.Drawing.Point(0, 0);
            this.panelTopo.Name = "panelTopo";
            this.panelTopo.Size = new System.Drawing.Size(1154, 90);
            // title
            title.AutoSize = true;
            title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            title.Location = new System.Drawing.Point(25, 18);
            title.Text = "Lista de Compras / Entrada de Produtos";
            // info
            info.AutoSize = true;
            info.Location = new System.Drawing.Point(28, 55);
            info.Text = "Marque os itens comprados, altere a quantidade e o preço unitário, depois clique em Registrar Entrada.";
            // panelBotoes
            this.panelBotoes.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.panelBotoes.Controls.Add(this.btnAtualizar);
            this.panelBotoes.Controls.Add(this.btnRegistrarEntrada);
            this.panelBotoes.Controls.Add(this.btnSair);
            this.panelBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotoes.Location = new System.Drawing.Point(0, 621);
            this.panelBotoes.Name = "panelBotoes";
            this.panelBotoes.Size = new System.Drawing.Size(1154, 60);
            // btnAtualizar
            this.btnAtualizar.Location = new System.Drawing.Point(25, 12);
            this.btnAtualizar.Size = new System.Drawing.Size(180, 36);
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);
            // btnRegistrarEntrada
            this.btnRegistrarEntrada.Location = new System.Drawing.Point(220, 12);
            this.btnRegistrarEntrada.Size = new System.Drawing.Size(220, 36);
            this.btnRegistrarEntrada.Text = "Registrar Entrada dos Marcados";
            this.btnRegistrarEntrada.Click += new System.EventHandler(this.RegistrarEntradas);
            // btnSair
            this.btnSair.Location = new System.Drawing.Point(455, 12);
            this.btnSair.Size = new System.Drawing.Size(180, 36);
            this.btnSair.Text = "Sair";
            this.btnSair.Click += new System.EventHandler(this.Sair);
            // grid
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 90);
            this.grid.Name = "grid";
            this.grid.ReadOnly = false;
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.grid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.grid.RowHeadersWidth = 30;
            this.grid.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.ColorirLinhas);
            // form
            this.ClientSize = new System.Drawing.Size(1154, 681);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.panelBotoes);
            this.Controls.Add(this.panelTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ListaComprasForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lista de Compras";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.panelTopo.ResumeLayout(false);
            this.panelTopo.PerformLayout();
            this.panelBotoes.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
