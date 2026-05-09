namespace Evaluacion1CSharp
{
    public partial class Frmovimiento : Form
    {
        private int limiteMovimiento = 0;

        public Frmovimiento()
        {
            InitializeComponent();
            CargarGif();
        }

        private void CargarGif()
        {
            string carpetaAssets = Path.Combine(Application.StartupPath, "Assets");
            string rutaGif = Path.Combine(carpetaAssets, "animacion.gif");

            if (File.Exists(rutaGif))
            {
                picGif.Image = Image.FromFile(rutaGif);
            }
        }

        private bool ObtenerLimite()
        {
            if (!int.TryParse(txtLimite.Text.Trim(), out limiteMovimiento))
            {
                MessageBox.Show("Ingrese un límite válido en números.", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (limiteMovimiento < 0)
            {
                MessageBox.Show("El límite no puede ser negativo.", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnDerecha_Click(object sender, EventArgs e)
        {
            if (!ObtenerLimite())
            {
                return;
            }

            timerAbajo.Stop();
            timerDerecha.Start();
        }

        private void btnAbajo_Click(object sender, EventArgs e)
        {
            if (!ObtenerLimite())
            {
                return;
            }

            timerDerecha.Stop();
            timerAbajo.Start();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            timerDerecha.Stop();
            timerAbajo.Stop();
            picGif.Location = new Point(0, 0);
        }

        private void timerDerecha_Tick(object sender, EventArgs e)
        {
            int nuevaX = picGif.Location.X + 1;
            int limitePantalla = ClientSize.Width - picGif.Width;

            if (nuevaX <= limiteMovimiento && nuevaX <= limitePantalla)
            {
                picGif.Location = new Point(nuevaX, picGif.Location.Y);
            }
            else
            {
                timerDerecha.Stop();
            }
        }

        private void timerAbajo_Tick(object sender, EventArgs e)
        {
            int nuevaY = picGif.Location.Y + 1;
            int limitePantalla = panelBotones.Top - picGif.Height - 5;

            if (nuevaY <= limiteMovimiento && nuevaY <= limitePantalla)
            {
                picGif.Location = new Point(picGif.Location.X, nuevaY);
            }
            else
            {
                timerAbajo.Stop();
            }
        }
    }
}
