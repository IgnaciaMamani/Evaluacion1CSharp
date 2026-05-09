namespace Evaluacion1CSharp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new AppSessionContext());
        }
    }

    public class AppSessionContext : ApplicationContext
    {
        private FrmLogin? login;

        public AppSessionContext()
        {
            login = new FrmLogin();
            MainForm = login;
            login.LoginCorrecto += AbrirFormularioSegunRol;
            login.FormClosed += Login_FormClosed;
            login.Show();
        }

        private void Login_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (MainForm == login)
            {
                ExitThread();
            }
        }

        private void AbrirFormularioSegunRol(string rol)
        {
            Form formularioDestino;

            if (rol == "invitado")
            {
                formularioDestino = new Frmovimiento();
            }
            else
            {
                formularioDestino = new FrCalculo();
            }

            formularioDestino.FormClosed += (s, e) => ExitThread();
            MainForm = formularioDestino;
            formularioDestino.Show();

            if (login != null)
            {
                login.LoginCorrecto -= AbrirFormularioSegunRol;
                login.FormClosed -= Login_FormClosed;
                login.Close();
                login = null;
            }
        }
    }
}
