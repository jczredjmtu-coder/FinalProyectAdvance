using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace FinalProyect
{
    /// <summary>
    /// Gestiona usuarios; las operaciones que modifican requieren Usuario con Rol = "Admin".
    /// </summary>
    public class UsuarioManager
    {
        private List<Usuario> usuarios = new List<Usuario>();
        private readonly string ArchivoUsuarios = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "..\\..\\usuarios.json"
        );

        public List<Usuario> CargarUsuarios()
        {
            try
            {
                if (!File.Exists(ArchivoUsuarios))
                {
                    usuarios = new List<Usuario>
                    {
                        new Usuario { UserName = "admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin"), Rol = "Admin" },
                        new Usuario { UserName = "user", PasswordHash = BCrypt.Net.BCrypt.HashPassword("user"), Rol = "User" }
                    };
                    GuardarUsuarios();
                }
                else
                {
                    string json = File.ReadAllText(ArchivoUsuarios);
                    usuarios = JsonConvert.DeserializeObject<List<Usuario>>(json) ?? new List<Usuario>();
                }
            }
            catch
            {
                usuarios = new List<Usuario>();
            }
            return usuarios;
        }

        private void GuardarUsuarios(Usuario usuario)
        {
            EnsureAdmin(usuario);
            File.WriteAllText(ArchivoUsuarios, JsonConvert.SerializeObject(usuarios, Formatting.Indented));
        }

        public void AgregarUsuario(Usuario admin, Usuario nuevoUsuario)
        {
            EnsureAdmin(admin);
            if (usuarios.Any(u => u.UserName == nuevoUsuario.UserName))
                throw new InvalidOperationException("Usuario ya existe.");
            usuarios.Add(nuevoUsuario);
            GuardarUsuarios(admin);
        }

        public void EliminarUsuario(Usuario admin, string username)
        {
            EnsureAdmin(admin);
            var u = usuarios.FirstOrDefault(x => x.UserName == username);
            if (u != null)
            {
                usuarios.Remove(u);
                GuardarUsuarios(admin);
            }
        }

        public void ActualizarUsuario(Usuario admin, Usuario usuarioActualizado)
        {
            EnsureAdmin(admin);

            var existente = usuarios.FirstOrDefault(u => u.UserName == usuarioActualizado.UserName);
            if (existente == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            existente.PasswordHash = usuarioActualizado.PasswordHash;
            existente.Rol = usuarioActualizado.Rol;

            GuardarUsuarios(admin);
        }

        private void EnsureAdmin(Usuario usuario)
        {
            if (usuario == null || !string.Equals(usuario.Rol, "Admin", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Se requiere rol Admin.");
        }
    }
}
