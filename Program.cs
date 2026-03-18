namespace FinalProyect
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var login = new Login())
            {
                var dr = login.ShowDialog();
                if (dr == DialogResult.OK && login.AuthenticatedUser != null)
                {
                    var usuario = login.AuthenticatedUser;

                    if (usuario.Rol == "Admin")
                    {
                        Application.Run(new AdminManagment());
                    }
                    else
                    {
                        Application.Run(new Form1()); // o cualquier formulario para usuarios normales
                    }
                }
                else
                {
                    return;
                }
            }
        }
    }
}