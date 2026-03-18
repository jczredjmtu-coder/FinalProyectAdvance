namespace FinalProyect
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtUser = new Krypton.Toolkit.KryptonTextBox();
            txtPassword = new Krypton.Toolkit.KryptonTextBox();
            kryptonPanelLogin = new Krypton.Toolkit.KryptonPanel();
            BtnLogin = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)kryptonPanelLogin).BeginInit();
            kryptonPanelLogin.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(149, 130);
            label1.Name = "label1";
            label1.Size = new Size(164, 51);
            label1.TabIndex = 0;
            label1.Text = "USER";
            // 
            // label2
            // 
            label2.Location = new Point(151, 206);
            label2.Name = "label2";
            label2.Size = new Size(164, 51);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(337, 130);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(164, 31);
            txtUser.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(337, 214);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(164, 31);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // kryptonPanelLogin
            // 
            kryptonPanelLogin.Controls.Add(BtnLogin);
            kryptonPanelLogin.Controls.Add(txtUser);
            kryptonPanelLogin.Controls.Add(txtPassword);
            kryptonPanelLogin.Controls.Add(label1);
            kryptonPanelLogin.Controls.Add(label2);
            kryptonPanelLogin.Location = new Point(506, 335);
            kryptonPanelLogin.Name = "kryptonPanelLogin";
            kryptonPanelLogin.Size = new Size(636, 406);
            kryptonPanelLogin.StateCommon.Color1 = Color.FromArgb(25, 0, 0, 192);
            kryptonPanelLogin.StateCommon.ColorAngle = 1F;
            kryptonPanelLogin.TabIndex = 4;
            // 
            // BtnLogin
            // 
            BtnLogin.Location = new Point(249, 286);
            BtnLogin.Name = "BtnLogin";
            BtnLogin.Size = new Size(135, 38);
            BtnLogin.StateCommon.Border.Rounding = 20F;
            BtnLogin.TabIndex = 4;
            BtnLogin.Values.DropDownArrowColor = Color.Empty;
            BtnLogin.Values.Text = "Log In";
            BtnLogin.Click += BtnLogin_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Peru;
            BackgroundImage = Properties.Resources.Copilot_20260316_125434;
            ClientSize = new Size(1545, 1025);
            Controls.Add(kryptonPanelLogin);
            Name = "Login";
            Text = "Login";
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)kryptonPanelLogin).EndInit();
            kryptonPanelLogin.ResumeLayout(false);
            kryptonPanelLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Krypton.Toolkit.KryptonTextBox txtUser;
        private Krypton.Toolkit.KryptonTextBox txtPassword;
        private Krypton.Toolkit.KryptonPanel kryptonPanelLogin;
        private Krypton.Toolkit.KryptonButton BtnLogin;
    }
}