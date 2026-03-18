using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProyect
{
    public class Usuario
    {
        /// <summary>
        /// Nombre de usuario único.
        /// </summary>
        public required string UserName { get; set; }

        /// <summary>
        /// Hash de la contraseña (BCrypt).
        /// </summary>
        public required string PasswordHash { get; set; }

        /// <summary>
        /// Rol del usuario: "Admin" o "User".
        /// </summary>
        public string Rol { get; set; } = "User";

        /// <summary>
        /// Indica si la cuenta está bloqueada por intentos fallidos o decisión administrativa.
        /// </summary>
        public bool IsLocked { get; set; } = false;

        /// <summary>
        /// Número de intentos fallidos de inicio de sesión.
        /// Se incrementa cada vez que el usuario ingresa una contraseña incorrecta.
        /// </summary>
        public int FailedAttempts { get; set; } = 0;

        /// <summary>
        /// Fecha y hora UTC hasta la cual el usuario permanece bloqueado (si aplica).
        /// </summary>
        public DateTime? LockUntil { get; set; } = null;

        /// <summary>
        /// Correo electrónico del usuario (opcional). Útil para recuperación.
        /// </summary>
        public string? Email { get; set; } = null;
    }
}



