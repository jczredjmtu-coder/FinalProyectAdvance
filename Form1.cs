namespace FinalProyect
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InventarioManager manager = new InventarioManager();
            var lista = manager.CargarProductos();
            MessageBox.Show($"Se cargaron {lista.Count} productos. Revisa productos.json en la carpeta del proyecto.");

            LoginManager manager2 = new LoginManager();
            var lista2 = manager2.ObtenerUsuarios();
            MessageBox.Show($"Se cargaron {lista2.Count} usuarios. Revisa usuarios.json en la carpeta del proyecto.");

        }

    }
}

