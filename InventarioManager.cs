using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace FinalProyect
{
    /// <summary>
    /// Gestiona inventario; las operaciones que modifican requieren Usuario con Rol = "Admin".
    /// </summary>
    public class InventarioManager
    {
        private List<Producto> productos = new List<Producto>();

        //Ajuste: subimos dos niveles desde bin/Debug/netX.X para llegar a la raíz del proyecto
        private readonly string ArchivoProductos = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "..\\..\\productos.json"
        );

        public List<Producto> CargarProductos()
        {
            try
            {
                if (!File.Exists(ArchivoProductos))
                {
                    productos = GenerarProductosIniciales();
                    File.WriteAllText(ArchivoProductos, JsonConvert.SerializeObject(productos, Formatting.Indented));
                }
                else
                {
                    productos = JsonConvert.DeserializeObject<List<Producto>>(File.ReadAllText(ArchivoProductos)) ?? new List<Producto>();
                }
                return productos;
            }
            catch (Exception)
            {
                return new List<Producto>();
            }
        }

        private void GuardarProductos(Usuario usuario)
        {
            EnsureAdmin(usuario);
            File.WriteAllText(ArchivoProductos, JsonConvert.SerializeObject(productos, Formatting.Indented));
        }

        public void AgregarProducto(Usuario usuario, Producto producto)
        {
            EnsureAdmin(usuario);
            if (productos.Any(p => p.Codigo == producto.Codigo))
                throw new InvalidOperationException("Producto ya existe.");
            productos.Add(producto);
            GuardarProductos(usuario);
        }

        public void EliminarProducto(Usuario usuario, string codigo)
        {
            EnsureAdmin(usuario);
            var p = productos.FirstOrDefault(x => x.Codigo == codigo);
            if (p != null)
            {
                productos.Remove(p);
                GuardarProductos(usuario);
            }
        }

        public Producto? ObtenerProductoPorCodigo(string codigo)
        {
            return productos.FirstOrDefault(p => p.Codigo == codigo);
        }

        public List<Producto> ObtenerProductosPorUbicacion(string ubicacion)
        {
            return productos.Where(p => p.Ubicacion == ubicacion).ToList();
        }

        private void EnsureAdmin(Usuario usuario)
        {
            if (usuario == null || !string.Equals(usuario.Rol, "Admin", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Se requiere rol Admin.");
        }

        private List<Producto> GenerarProductosIniciales() => new List<Producto>
        {
            new Producto { Codigo="V001", Nombre="Tomate", Categoria="Verduras", Ubicacion="Estante Verduras 1", Existencias=120 },
            new Producto { Codigo="V002", Nombre="Papa", Categoria="Verduras", Ubicacion="Estante Verduras 1", Existencias=100 },
            new Producto { Codigo="V003", Nombre="Zanahoria", Categoria="Verduras", Ubicacion="Estante Verduras 2", Existencias=90 },
            new Producto { Codigo="L001", Nombre="Leche Entera", Categoria="Lácteos", Ubicacion="Refrigerador Lácteos", Existencias=80 },
            new Producto { Codigo="L002", Nombre="Queso Fresco", Categoria="Lácteos", Ubicacion="Refrigerador Lácteos", Existencias=50 },
            new Producto { Codigo="F001", Nombre="Pollo Congelado", Categoria="Congelados", Ubicacion="Refrigerador Congelados", Existencias=60 },
            new Producto { Codigo="C001", Nombre="Detergente Líquido", Categoria="Limpieza", Ubicacion="Estante Limpieza 1", Existencias=40 },
            new Producto { Codigo="B001", Nombre="Arroz", Categoria="Básicos", Ubicacion="Estante General", Existencias=200 },
        };

        public void ActualizarProducto(Usuario usuario, Producto productoActualizado)
        {
            EnsureAdmin(usuario);

            var existente = productos.FirstOrDefault(p => p.Codigo == productoActualizado.Codigo);
            if (existente == null)
                throw new InvalidOperationException("Producto no encontrado.");

            existente.Nombre = productoActualizado.Nombre;
            existente.Categoria = productoActualizado.Categoria;
            existente.Ubicacion = productoActualizado.Ubicacion;
            existente.Existencias = productoActualizado.Existencias;

            GuardarProductos(usuario);
        }
    }
}
