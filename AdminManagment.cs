using System;
using System.Windows.Forms;

namespace FinalProyect
{
    public partial class AdminManagment : Form
    {
        private Usuario usuarioActual;

        public AdminManagment(Usuario usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;

            // Configuración del form
            this.Size = new Size(1000, 700);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Opcional: cambiar cursor del label para que se vea interactivo
            lblManagment.Cursor = Cursors.Hand;
        }

        private void kryptonLabel2_Click(object sender, EventArgs e)
        {
            // Aquí podrías cargar otro módulo (ej. gestión de usuarios)
        }

        private void lblManagment_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bienvenido al panel de administración, aquí podrás gestionar los productos, usuarios y pedidos de tu tienda...");

            // Crear el UserControl con el usuario actual
            ucProduct ucProduct = new ucProduct(usuarioActual);
            ucProduct.Dock = DockStyle.Fill;

            // Limpiar el panel y cargar el control
            kryptonPanel1.Controls.Clear();
            kryptonPanel1.Controls.Add(ucProduct);
        }
    }
}
