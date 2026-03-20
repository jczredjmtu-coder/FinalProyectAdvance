using System;
using System.Windows.Forms;

namespace FinalProyect
{
    /// <summary>
    /// Form de login: maneja interacción con el usuario y delega la verificación a LoginManager.
    /// </summary>
    public partial class Login : Form
    {
        private readonly LoginManager _loginManager = new LoginManager();

        /// <summary>
        /// Usuario autenticado tras un inicio de sesión exitoso; null en caso contrario.
        /// </summary>
        public Usuario? AuthenticatedUser { get; private set; }

        public Login()
        {
            InitializeComponent();

            // Permitir disparar login con Enter cuando el foco esté en la contraseña
            if (txtPassword != null)
            {
                txtPassword.KeyDown += TxtPassword_KeyDown;
            }

            // Conectar el botón de login al manejador
            BtnLogin.Click += BtnLogin_Click;
        }


        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            AttemptLogin();
        }

        private void AttemptLogin()
        {
            try
            {
                string username = txtUser?.Text?.Trim() ?? string.Empty;
                string password = txtPassword?.Text ?? string.Empty;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Usuario y contraseña son obligatorios.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SetControlsEnabled(false);

                var result = _loginManager.ValidarLogin(username, password);

                if (result.Success && result.User != null)
                {
                    AuthenticatedUser = result.User;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(result.Message, "Inicio de sesión",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se produjo un error al intentar iniciar sesión. Inténtalo de nuevo.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"Login error: {ex}");
            }
            finally
            {
                try { txtPassword.Clear(); txtPassword.Focus(); } catch { }
                SetControlsEnabled(true);
            }
        }

        private void SetControlsEnabled(bool enabled)
        {
            try
            {
                txtUser.Enabled = enabled;
                txtPassword.Enabled = enabled;
                if (BtnLogin != null) BtnLogin.Enabled = enabled;
            }
            catch { }
        }

        private void TxtPassword_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AttemptLogin();
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            try { txtUser.Focus(); } catch { }
        }

        private void AbrirProductos()
        {
            using (var loginForm = new Login())
            {
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.AuthenticatedUser != null)
                {
                    Usuario usuario = loginForm.AuthenticatedUser;

                    ucProduct control = new ucProduct(usuario);
                    this.Controls.Add(control);
                }
            }
        }

    }

}
