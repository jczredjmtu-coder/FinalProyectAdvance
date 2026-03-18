using System;

namespace FinalProyect
{
    /// <summary>
    /// Representa un producto del inventario.
    /// </summary>
    public class Producto
    {
        /// <summary>Código único del producto.</summary>
        public string Codigo { get; set; } = "";

        /// <summary>Nombre del producto.</summary>
        public string Nombre { get; set; } = "";

        /// <summary>Categoría del producto.</summary>
        public string Categoria { get; set; } = "";

        /// <summary>Ubicación física del producto.</summary>
        public string Ubicacion { get; set; } = "";

        /// <summary>Cantidad disponible en inventario.</summary>
        public int Existencias { get; set; } = 0;
    }
}
