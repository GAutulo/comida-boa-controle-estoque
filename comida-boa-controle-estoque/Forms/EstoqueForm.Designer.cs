namespace RestauranteCompras.Forms
{
    partial class EstoqueForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cboProduto;
        private System.Windows.Forms.NumericUpDown numQuantidade;
        private System.Windows.Forms.TextBox txtObs;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnSair;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cboProduto = new System.Windows.Forms.ComboBox();
            this.numQuantidade = new System.Windows.Forms.NumericUpDown();
            this.txtObs = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            System.Windows.Forms.Label title = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblProduto = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblQuantidade = new System.Windows.Forms.Label();
            System.Windows.Forms.Label lblObs = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantidade)).BeginInit();
            this.SuspendLayout();
            // title
            title.AutoSize = true;
            title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            title.Location = new System.Drawing.Point(35, 25);
            title.Text = "Saída de Ingredientes";
            // lblProduto
            lblProduto.Location = new System.Drawing.Point(35, 90);
            lblProduto.Size = new System.Drawing.Size(110, 23);
            lblProduto.Text = "Produto";
            // cboProduto
            this.cboProduto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProduto.Location = new System.Drawing.Point(175, 85);
            this.cboProduto.Size = new System.Drawing.Size(330, 23);
            // lblQuantidade
            lblQuantidade.Location = new System.Drawing.Point(35, 135);
            lblQuantidade.Size = new System.Drawing.Size(110, 23);
            lblQuantidade.Text = "Quantidade";
            // numQuantidade
            this.numQuantidade.DecimalPlaces = 2;
            this.numQuantidade.Maximum = 99999;
            this.numQuantidade.Minimum = 1;
            this.numQuantidade.Value = 1;
            this.numQuantidade.Location = new System.Drawing.Point(175, 130);
            this.numQuantidade.Size = new System.Drawing.Size(330, 22);
            // lblObs
            lblObs.Location = new System.Drawing.Point(35, 180);
            lblObs.Size = new System.Drawing.Size(110, 23);
            lblObs.Text = "Observação";
            // txtObs
            this.txtObs.Location = new System.Drawing.Point(175, 175);
            this.txtObs.Size = new System.Drawing.Size(330, 22);
            // btnRegistrar
            this.btnRegistrar.Location = new System.Drawing.Point(175, 235);
            this.btnRegistrar.Size = new System.Drawing.Size(330, 40);
            this.btnRegistrar.Text = "Registrar Saída";
            this.btnRegistrar.Click += new System.EventHandler(this.Registrar);
            // btnSair
            this.btnSair.Location = new System.Drawing.Point(175, 285);
            this.btnSair.Size = new System.Drawing.Size(330, 38);
            this.btnSair.Text = "Sair";
            this.btnSair.Click += new System.EventHandler(this.Sair);
            // form
            this.ClientSize = new System.Drawing.Size(560, 390);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { title, lblProduto, this.cboProduto, lblQuantidade, this.numQuantidade, lblObs, this.txtObs, this.btnRegistrar, this.btnSair });
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "EstoqueForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Text = "Saída de Ingredientes";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantidade)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
