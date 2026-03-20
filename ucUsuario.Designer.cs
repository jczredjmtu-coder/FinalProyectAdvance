namespace FinalProyect
{
    partial class ucUsuario
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            dataGridView1 = new DataGridView();
            maskedTextBox1 = new MaskedTextBox();
            label3 = new Label();
            kryptonTextBox1 = new Krypton.Toolkit.KryptonTextBox();
            lblEmail = new Label();
            label2 = new Label();
            txtPassword = new Krypton.Toolkit.KryptonTextBox();
            label1 = new Label();
            txtName = new Krypton.Toolkit.KryptonTextBox();
            lblName = new Label();
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).BeginInit();
            kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // kryptonPanel1
            // 
            kryptonPanel1.Controls.Add(comboBox1);
            kryptonPanel1.Controls.Add(dataGridView1);
            kryptonPanel1.Controls.Add(maskedTextBox1);
            kryptonPanel1.Controls.Add(label3);
            kryptonPanel1.Controls.Add(kryptonTextBox1);
            kryptonPanel1.Controls.Add(lblEmail);
            kryptonPanel1.Controls.Add(label2);
            kryptonPanel1.Controls.Add(txtPassword);
            kryptonPanel1.Controls.Add(label1);
            kryptonPanel1.Controls.Add(txtName);
            kryptonPanel1.Controls.Add(lblName);
            kryptonPanel1.Location = new Point(51, 28);
            kryptonPanel1.Name = "kryptonPanel1";
            kryptonPanel1.Size = new Size(1113, 667);
            kryptonPanel1.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(22, 365);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1069, 225);
            dataGridView1.TabIndex = 12;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(681, 165);
            maskedTextBox1.Mask = "0000-0000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(150, 31);
            maskedTextBox1.TabIndex = 11;
            // 
            // label3
            // 
            label3.BackColor = SystemColors.ControlLight;
            label3.Font = new Font("Showcard Gothic", 10F, FontStyle.Bold | FontStyle.Italic);
            label3.Location = new Point(495, 169);
            label3.Name = "label3";
            label3.Size = new Size(149, 31);
            label3.TabIndex = 10;
            label3.Text = "TelePhone";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // kryptonTextBox1
            // 
            kryptonTextBox1.Location = new Point(671, 75);
            kryptonTextBox1.Multiline = true;
            kryptonTextBox1.Name = "kryptonTextBox1";
            kryptonTextBox1.Size = new Size(344, 46);
            kryptonTextBox1.TabIndex = 9;
            // 
            // lblEmail
            // 
            lblEmail.BackColor = SystemColors.ControlLight;
            lblEmail.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(504, 75);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(149, 43);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = SystemColors.ControlLight;
            label2.Font = new Font("Showcard Gothic", 10F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(22, 256);
            label2.Name = "label2";
            label2.Size = new Size(149, 43);
            label2.TabIndex = 6;
            label2.Text = "Rol";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(223, 158);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(149, 43);
            txtPassword.TabIndex = 5;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.ControlLight;
            label1.Font = new Font("Showcard Gothic", 10F, FontStyle.Bold | FontStyle.Italic);
            label1.Location = new Point(22, 158);
            label1.Name = "label1";
            label1.Size = new Size(149, 43);
            label1.TabIndex = 4;
            label1.Text = "Password";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtName
            // 
            txtName.Location = new Point(223, 75);
            txtName.Multiline = true;
            txtName.Name = "txtName";
            txtName.Size = new Size(149, 43);
            txtName.TabIndex = 3;
            // 
            // lblName
            // 
            lblName.BackColor = SystemColors.ControlLight;
            lblName.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblName.Location = new Point(22, 75);
            lblName.Name = "lblName";
            lblName.Size = new Size(149, 43);
            lblName.TabIndex = 2;
            lblName.Text = "Name";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Admin", "User", "Client" });
            comboBox1.Location = new Point(223, 256);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 33);
            comboBox1.TabIndex = 13;
            // 
            // ucUsuario
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(kryptonPanel1);
            Name = "ucUsuario";
            Size = new Size(1214, 722);
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).EndInit();
            kryptonPanel1.ResumeLayout(false);
            kryptonPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private DataGridView dataGridView1;
        private MaskedTextBox maskedTextBox1;
        private Label label3;
        private Krypton.Toolkit.KryptonTextBox kryptonTextBox1;
        private Label lblEmail;
        private Label label2;
        private Krypton.Toolkit.KryptonTextBox txtPassword;
        private Label label1;
        private Krypton.Toolkit.KryptonTextBox txtName;
        private Label lblName;
        private ComboBox comboBox1;
    }
}
