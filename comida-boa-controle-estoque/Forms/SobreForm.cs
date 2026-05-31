using System;
using System.Reflection;
using System.Windows.Forms;

namespace RestauranteCompras.Forms
{
    public partial class SobreForm : Form
    {
        public SobreForm()
        {
            InitializeComponent();
            lblVersao.Text = "Versão " + Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
