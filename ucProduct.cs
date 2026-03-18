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

        public ucProduct()
        {
            InitializeComponent();
            manager = new InventarioManager();
        }

        private void ucProduct_Load(object sender, EventArgs e)
        {
            // Cargar productos desde el JSON
            productos = manager.CargarProductos();

            // Obtener categorías únicas
            var categorias = productos
                .Select(p => p.Categoria)
                .Distinct()
                .ToList();

            // Llenar el KryptonComboBox
            kryptonComboBoxCategorias.DataSource = categorias;

            // Mostrar todos los productos en el DataGridView al inicio
            kryptonDataGridView1.DataSource = productos;
        }

        private void kryptonComboBoxCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            string categoriaSeleccionada = kryptonComboBoxCategorias.SelectedItem.ToString();

            var filtrados = productos
                .Where(p => p.Categoria == categoriaSeleccionada)
                .ToList();

            kryptonDataGridView1.DataSource = filtrados;
        }
    }
}
