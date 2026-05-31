using System.Drawing;
using System.Windows.Forms;

namespace RestauranteCompras.Utils
{
    public static class AppStyle
    {
        public static readonly Color Primary = Color.FromArgb(35, 58, 74);
        public static readonly Color Accent = Color.FromArgb(46, 139, 87);
        public static readonly Color Danger = Color.FromArgb(192, 57, 43);
        public static readonly Color Warning = Color.FromArgb(243, 156, 18);
        public static readonly Color Success = Color.FromArgb(39, 174, 96);
        public static readonly Font TitleFont = new Font("Segoe UI", 16, FontStyle.Bold);
        public static readonly Font NormalFont = new Font("Segoe UI", 10);

        public static void Apply(Form form)
        {
            form.Font = NormalFont;
            form.BackColor = Color.WhiteSmoke;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        public static Button Button(string text)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Height = 36;
            btn.BackColor = Accent;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            return btn;
        }
    }
}
