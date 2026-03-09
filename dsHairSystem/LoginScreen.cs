using dsHairSystem.Database;
using System.Drawing.Drawing2D;
namespace dsHairSystem
{
    public partial class LoginScreen : Form
    {
        public LoginScreen()
        {
            InitializeComponent();
            ArredondarControle(panelLogin, 20);
            ArredondarControle(buttonLogin, 15);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonLogin_Click_1(object sender, EventArgs e)
        {
            //string email = emailLogin.Text;
            //string senha = senhaLogin.Text;
            string email = "teste@teste.com";
            string senha = "teste123";

            DatabaseConnection.TestarConexao();

            if (DatabaseConnection.ValidarLogin(email, senha))
            {

                MainScreen telaInicial = new MainScreen();
                telaInicial.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Email ou senha inválidos", "Erro");
            }
        }

        private void LoginScreen_Load(object sender, EventArgs e)
        {
            DatabaseConnection.localBanco();
        }

        private void ArredondarControle(Control controle, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.StartFigure();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(controle.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(controle.Width - radius, controle.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, controle.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();

            controle.Region = new Region(path);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(58, 123, 213),
Color.FromArgb(58, 96, 115),    // Cor final
                45F))                          // Ângulo do gradiente
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void senhaLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonLogin.PerformClick();
            }
        }

        private void panelLogin_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
