namespace Evaluacion1CSharp
{
    public partial class FrmLogin : Form
    {
        public event Action<string>? LoginCorrecto;

        public FrmLogin()
        {
            InitializeComponent();
            CargarRecursos();
        }

        private void CargarRecursos()
        {
            string carpetaAssets = Path.Combine(Application.StartupPath, "Assets");
            string rutaLogo = Path.Combine(carpetaAssets, "logo.png");
            string rutaIcono = Path.Combine(carpetaAssets, "logo.ico");

            if (File.Exists(rutaLogo))
            {
                picLogo.Image = Image.FromFile(rutaLogo);
            }

            if (File.Exists(rutaIcono))
            {
                Icon = new Icon(rutaIcono);
            }
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim().ToLower();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Debe ingresar usuario y contraseña.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (usuario == "invitado" && password == "123inv")
            {
                LoginCorrecto?.Invoke("invitado");
            }
            else if (usuario == "administrador" && password == "123adm")
            {
                LoginCorrecto?.Invoke("administrador");
            }
            else
            {
                MessageBox.Show("Autentificación de usuario no válida.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
