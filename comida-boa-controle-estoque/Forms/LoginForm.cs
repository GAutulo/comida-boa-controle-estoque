using System;
using System.Windows.Forms;
using RestauranteCompras.DAO;

namespace RestauranteCompras.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Entrar(object sender, EventArgs e)
        {
            if (new UsuarioDAO().ValidarLogin(txtLogin.Text.Trim(), txtSenha.Text.Trim()))
            {
                Hide();
                new MainForm().ShowDialog();
                Close();
            }
            else
            {
                MessageBox.Show("Login ou senha inválidos.", "Acesso negado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
