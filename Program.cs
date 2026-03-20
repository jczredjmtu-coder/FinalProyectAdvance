using System;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace FinalProyect
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var loginForm = new Login())
            {
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.AuthenticatedUser != null)
                {
                    Usuario usuario = loginForm.AuthenticatedUser;

                    // Abrir Form2 como formulario principal
                    Application.Run(new AdminManagment(usuario));
                }
                else
                {
                    MessageBox.Show("Debe iniciar sesión para continuar.");
                }
            }
        }
    }
}
