using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using BCrypt.Net;

namespace FinalProyect
{
    /// <summary>
    /// Maneja la carga, persistencia y operaciones básicas de usuarios.
    /// Devuelve resultados (LoginResult) en lugar de mostrar UI directamente.
    /// </summary>
    public class LoginManager
    {
        private readonly string ArchivoUsuarios = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "usuarios.json");
        private List<Usuario> usuarios = new List<Usuario>();

        private const int MaxFailedAttempts = 5;
        private readonly TimeSpan LockDuration = TimeSpan.FromMinutes(15);

        public LoginManager()
        {
            CargarUsuarios();
        }

        /// <summary>
        /// Resultado de una operación de login.
        /// </summary>
        public record LoginResult(bool Success, string Message, Usuario? User = null);

        /// <summary>
        /// Carga usuarios desde el JSON. Si no existe, crea usuarios por defecto.
        /// </summary>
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

        /// <summary>
        /// Persiste la lista de usuarios en JSON.
        /// </summary>
        private void GuardarUsuarios()
        {
            try
            {
                string json = JsonConvert.SerializeObject(usuarios, Formatting.Indented);
                File.WriteAllText(ArchivoUsuarios, json);
            }
            catch
            {
                // Logging opcional: evitar excepción no controlada
            }
        }

        /// <summary>
        /// Valida credenciales y aplica políticas de bloqueo por intentos.
        /// Devuelve LoginResult para que la UI muestre mensajes apropiados.
        /// </summary>
        public LoginResult ValidarLogin(string username, string password)
        {
            var usuario = usuarios.FirstOrDefault(u => u.UserName == username);
            if (usuario == null)
                return new LoginResult(false, "Usuario no encontrado.");

            // Verificar bloqueo temporal
            if (usuario.IsLocked)
            {
                if (usuario.LockUntil.HasValue && usuario.LockUntil.Value > DateTime.UtcNow)
                    return new LoginResult(false, $"Usuario bloqueado hasta {usuario.LockUntil.Value.ToLocalTime()}.");
                // desbloquear si expiró
                usuario.IsLocked = false;
                usuario.FailedAttempts = 0;
                usuario.LockUntil = null;
                GuardarUsuarios();
            }

            // Verificar contraseña
            if (BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash))
            {
                usuario.FailedAttempts = 0;
                GuardarUsuarios();
                return new LoginResult(true, "Login correcto.", usuario);
            }
            else
            {
                // incrementar intentos y chequear bloqueo
                usuario.FailedAttempts++;
                if (usuario.FailedAttempts >= MaxFailedAttempts)
                {
                    usuario.IsLocked = true;
                    usuario.LockUntil = DateTime.UtcNow.Add(LockDuration);
                    GuardarUsuarios();
                    return new LoginResult(false, $"Usuario bloqueado por {LockDuration.TotalMinutes} minutos.");
                }
                GuardarUsuarios();
                return new LoginResult(false, $"Credenciales inválidas. Intentos: {usuario.FailedAttempts}/{MaxFailedAttempts}.");
            }
        }

        /// <summary>
        /// Registra un nuevo usuario; devuelve true si creado.
        /// </summary>
        public bool RegistrarUsuario(string username, string password, string rol = "User")
        {
            if (usuarios.Any(u => u.UserName == username))
                return false;

            usuarios.Add(new Usuario
            {
                UserName = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Rol = rol
            });
            GuardarUsuarios();
            return true;
        }

        /// <summary>
        /// Restablece la contraseña de un usuario (Admin o flujo de recuperación).
        /// </summary>
        public bool ResetPassword(string username, string newPassword)
        {
            var usuario = usuarios.FirstOrDefault(u => u.UserName == username);
            if (usuario == null) return false;
            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            usuario.FailedAttempts = 0;
            usuario.IsLocked = false;
            usuario.LockUntil = null;
            GuardarUsuarios();
            return true;
        }

        /// <summary>
        /// Devuelve todos los usuarios en memoria.
        /// </summary>
        public List<Usuario> ObtenerUsuarios() => usuarios;
    }
}
