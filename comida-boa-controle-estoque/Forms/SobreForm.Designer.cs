namespace RestauranteCompras.Forms
{
    partial class SobreForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Label lblIconeRestaurante;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblVersao;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.Button btnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblIconeRestaurante = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblVersao = new System.Windows.Forms.Label();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.btnFechar = new System.Windows.Forms.Button();
            this.panelLogo.SuspendLayout();
            this.SuspendLayout();
            // panelLogo
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.panelLogo.Controls.Add(this.lblIconeRestaurante);
            this.panelLogo.Location = new System.Drawing.Point(30, 28);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(90, 90);
            // lblIconeRestaurante
            this.lblIconeRestaurante.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIconeRestaurante.Font = new System.Drawing.Font("Segoe UI Emoji", 30F, System.Drawing.FontStyle.Bold);
            this.lblIconeRestaurante.ForeColor = System.Drawing.Color.White;
            this.lblIconeRestaurante.Text = "🍽";
            this.lblIconeRestaurante.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblNome
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblNome.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblNome.Location = new System.Drawing.Point(140, 32);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(195, 41);
            this.lblNome.Text = "Comida Boa";
            // lblVersao
            this.lblVersao.AutoSize = true;
            this.lblVersao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblVersao.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblVersao.Location = new System.Drawing.Point(145, 78);
            this.lblVersao.Name = "lblVersao";
            this.lblVersao.Size = new System.Drawing.Size(84, 19);
            this.lblVersao.Text = "Versão 1.0";
            // lblDescricao
            this.lblDescricao.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescricao.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.lblDescricao.Location = new System.Drawing.Point(30, 145);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(520, 115);
            this.lblDescricao.Text = "O Comida Boa é um sistema de controle de estoque e lista de compras para restaurantes. Ele permite cadastrar itens, acompanhar o estoque atual, registrar entradas e saídas, identificar produtos críticos e gerar uma lista automática de compras quando o estoque fica abaixo do mínimo necessário.";
            // btnFechar
            this.btnFechar.Location = new System.Drawing.Point(440, 275);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(110, 35);
            this.btnFechar.Text = "Fechar";
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // SobreForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 331);
            this.Controls.Add(this.panelLogo);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblVersao);
            this.Controls.Add(this.lblDescricao);
            this.Controls.Add(this.btnFechar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SobreForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sobre o Sistema";
            this.panelLogo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
