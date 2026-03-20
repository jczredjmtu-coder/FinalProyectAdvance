using FinalProyect;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace FinalProyect
{
    public partial class ucProduct : UserControl
    {
        private InventarioManager manager;
        private List<Producto> productos;
        private Usuario usuarioActual;
        private string modoEdicion = "";

        public ucProduct()
        {
            InitializeComponent();
            manager = new InventarioManager();

            // Ajustes de tamaño fijo
            this.AutoSize = false;
            this.Dock = DockStyle.None;
            this.Anchor = AnchorStyles.None;
            this.Size = new Size(800, 600);
        }

        public ucProduct(Usuario usuario)
        {
            InitializeComponent();
            manager = new InventarioManager();
            usuarioActual = usuario; // se define desde el login

            // Ajustes de tamaño fijo
            this.AutoSize = false;
            this.Dock = DockStyle.None;
            this.Anchor = AnchorStyles.None;
            this.Size = new Size(800, 600);
        }

        private void ucProduct_Load(object sender, EventArgs e)
        {
            kryptonContextMenu1.Items.Add(new KryptonContextMenuItem("Agregar Producto", null, AgregarProducto_Click));
            kryptonContextMenu1.Items.Add(new KryptonContextMenuItem("Editar Producto", null, EditarProducto_Click));
            kryptonContextMenu1.Items.Add(new KryptonContextMenuItem("Eliminar Producto", null, EliminarProducto_Click));

            kryptonDataGridView1.KryptonContextMenu = kryptonContextMenu1;

            productos = manager.CargarProductos();

            var categorias = productos
                .Select(p => p.Categoria)
                .Distinct()
                .ToList();

            kryptonComboBoxCategorias.DataSource = categorias;

            var ubicaciones = productos
                .Select(p => p.Ubicacion)
                .Distinct()
                .ToList();

            kryptonComboBoxUbicacion.DataSource = ubicaciones;
            kryptonDataGridView1.DataSource = productos;
        }

        private void AgregarProducto_Click(object sender, EventArgs e)
        {
            if (usuarioActual == null)
            {
                MessageBox.Show("No hay un usuario autenticado. Inicie sesión primero.");
                return;
            }

            if (usuarioActual.Rol != "Admin")
            {
                MessageBox.Show("Solo un Admin puede agregar productos.");
                return;
            }

            txtCode.Text = "";
            txtProductName.Text = "";
            kryptonComboBoxCategorias.SelectedIndex = -1;
            kryptonComboBoxUbicacion.SelectedIndex = -1;
            txtStock.Text = "0";

            modoEdicion = "Agregar";
        }

        private void EditarProducto_Click(object sender, EventArgs e)
        {
            if (usuarioActual == null)
            {
                MessageBox.Show("No hay un usuario autenticado. Inicie sesión primero.");
                return;
            }

            if (usuarioActual.Rol != "Admin")
            {
                MessageBox.Show("Solo un Admin puede editar productos.");
                return;
            }

            if (kryptonDataGridView1.SelectedRows.Count > 0)
            {
                var row = kryptonDataGridView1.SelectedRows[0];
                txtCode.Text = row.Cells["Codigo"].Value.ToString();
                txtProductName.Text = row.Cells["Nombre"].Value.ToString();
                kryptonComboBoxCategorias.Text = row.Cells["Categoria"].Value.ToString();
                kryptonComboBoxUbicacion.Text = row.Cells["Ubicacion"].Value.ToString();
                txtStock.Text = row.Cells["Existencias"].Value.ToString();

                modoEdicion = "Editar";
            }
        }

        private void EliminarProducto_Click(object sender, EventArgs e)
        {
            if (usuarioActual == null || usuarioActual.Rol != "Admin")
            {
                MessageBox.Show("Solo un Admin puede eliminar productos.");
                return;
            }

            if (kryptonDataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar una fila antes de eliminar.");
                return;
            }

            string codigo = kryptonDataGridView1.SelectedRows[0].Cells["Codigo"].Value.ToString();

            var confirm = MessageBox.Show("¿Seguro que deseas eliminar este producto?",
                                          "Confirmar eliminación",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                manager.EliminarProducto(usuarioActual, codigo);
                kryptonDataGridView1.DataSource = manager.CargarProductos();
                MessageBox.Show("Producto eliminado correctamente.");
            }
        }

        private void kryptonComboBoxCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            string categoriaSeleccionada = kryptonComboBoxCategorias.SelectedItem.ToString();

            var filtrados = productos
                .Where(p => p.Categoria == categoriaSeleccionada)
                .ToList();

            kryptonDataGridView1.DataSource = filtrados;
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            if (usuarioActual == null)
            {
                MessageBox.Show("No hay un usuario autenticado. Inicie sesión primero.");
                return;
            }

            if (usuarioActual.Rol != "Admin")
            {
                MessageBox.Show("Solo un Admin puede guardar cambios.");
                return;
            }

            int existencias = 0;
            int.TryParse(txtStock.Text, out existencias);

            var producto = new Producto
            {
                Codigo = txtCode.Text,
                Nombre = txtProductName.Text,
                Categoria = kryptonComboBoxCategorias.Text,
                Ubicacion = kryptonComboBoxUbicacion.Text,
                Existencias = existencias
            };

            try
            {
                if (modoEdicion == "Agregar")
                {
                    manager.AgregarProducto(usuarioActual, producto);
                    MessageBox.Show("Producto agregado correctamente.");
                }
                else if (modoEdicion == "Editar")
                {
                    manager.ActualizarProducto(usuarioActual, producto);
                    MessageBox.Show("Producto editado correctamente.");
                }

                kryptonDataGridView1.DataSource = manager.CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}");
            }
        }
    }
}
