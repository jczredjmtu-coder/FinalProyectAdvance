namespace FinalProyect
{
    partial class AdminManagment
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
            kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            lblManagment = new Krypton.Toolkit.KryptonLabel();
            lblUserManagment = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).BeginInit();
            kryptonPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // kryptonPanel1
            // 
            kryptonPanel1.Controls.Add(lblManagment);
            kryptonPanel1.Controls.Add(lblUserManagment);
            kryptonPanel1.Dock = DockStyle.Fill;
            kryptonPanel1.Location = new Point(0, 0);
            kryptonPanel1.Name = "kryptonPanel1";
            kryptonPanel1.Size = new Size(1516, 1008);
            kryptonPanel1.StateCommon.Image = Properties.Resources.Copilot_20260318_113513;
            kryptonPanel1.StateCommon.ImageStyle = Krypton.Toolkit.PaletteImageStyle.CenterLeft;
            kryptonPanel1.TabIndex = 0;
            // 
            // lblManagment
            // 
            lblManagment.Location = new Point(816, 297);
            lblManagment.Name = "lblManagment";
            lblManagment.Size = new Size(485, 378);
            lblManagment.StateCommon.ShortText.Color1 = Color.White;
            lblManagment.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManagment.TabIndex = 3;
            lblManagment.Values.Text = "";
            lblManagment.Click += lblManagment_Click;
            // 
            // lblUserManagment
            // 
            lblUserManagment.Location = new Point(238, 297);
            lblUserManagment.Name = "lblUserManagment";
            lblUserManagment.Size = new Size(476, 378);
            lblUserManagment.StateCommon.ShortText.Color1 = Color.White;
            lblUserManagment.StateCommon.ShortText.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserManagment.TabIndex = 2;
            lblUserManagment.Values.Text = "";
            // 
            // AdminManagment
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1516, 1008);
            Controls.Add(kryptonPanel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminManagment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).EndInit();
            kryptonPanel1.ResumeLayout(false);
            kryptonPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonLabel lblManagment;
        private Krypton.Toolkit.KryptonLabel lblUserManagment;
    }
}