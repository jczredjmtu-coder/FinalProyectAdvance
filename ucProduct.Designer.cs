namespace FinalProyect
{
    partial class ucProduct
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
            kryptonContextMenu1 = new Krypton.Toolkit.KryptonContextMenu();
            kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            kryptonButton1 = new Krypton.Toolkit.KryptonButton();
            txtStock = new Krypton.Toolkit.KryptonTextBox();
            kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            kryptonComboBoxUbicacion = new Krypton.Toolkit.KryptonComboBox();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            kryptonDataGridView1 = new Krypton.Toolkit.KryptonDataGridView();
            kryptonComboBoxCategorias = new Krypton.Toolkit.KryptonComboBox();
            lblCategory = new Krypton.Toolkit.KryptonLabel();
            txtProductName = new Krypton.Toolkit.KryptonTextBox();
            lblName = new Krypton.Toolkit.KryptonLabel();
            lblCode = new Krypton.Toolkit.KryptonLabel();
            txtCode = new Krypton.Toolkit.KryptonTextBox();
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).BeginInit();
            kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonComboBoxUbicacion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonComboBoxCategorias).BeginInit();
            SuspendLayout();
            // 
            // kryptonPanel1
            // 
            kryptonPanel1.Controls.Add(kryptonButton1);
            kryptonPanel1.Controls.Add(txtStock);
            kryptonPanel1.Controls.Add(kryptonLabel2);
            kryptonPanel1.Controls.Add(kryptonComboBoxUbicacion);
            kryptonPanel1.Controls.Add(kryptonLabel1);
            kryptonPanel1.Controls.Add(kryptonDataGridView1);
            kryptonPanel1.Controls.Add(kryptonComboBoxCategorias);
            kryptonPanel1.Controls.Add(lblCategory);
            kryptonPanel1.Controls.Add(txtProductName);
            kryptonPanel1.Controls.Add(lblName);
            kryptonPanel1.Controls.Add(lblCode);
            kryptonPanel1.Controls.Add(txtCode);
            kryptonPanel1.Dock = DockStyle.Fill;
            kryptonPanel1.Location = new Point(0, 0);
            kryptonPanel1.Name = "kryptonPanel1";
            kryptonPanel1.Size = new Size(1516, 1008);
            kryptonPanel1.TabIndex = 0;
            // 
            // kryptonButton1
            // 
            kryptonButton1.Location = new Point(392, 460);
            kryptonButton1.Name = "kryptonButton1";
            kryptonButton1.Size = new Size(192, 38);
            kryptonButton1.TabIndex = 23;
            kryptonButton1.Values.DropDownArrowColor = Color.Empty;
            kryptonButton1.Values.Text = "Guardar cambios";
            // 
            // txtStock
            // 
            txtStock.Location = new Point(828, 356);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(192, 31);
            txtStock.TabIndex = 22;
            // 
            // kryptonLabel2
            // 
            kryptonLabel2.Location = new Point(630, 349);
            kryptonLabel2.Name = "kryptonLabel2";
            kryptonLabel2.Size = new Size(192, 38);
            kryptonLabel2.TabIndex = 21;
            kryptonLabel2.Values.Text = "Existencias";
            // 
            // kryptonComboBoxUbicacion
            // 
            kryptonComboBoxUbicacion.DropDownWidth = 112;
            kryptonComboBoxUbicacion.Location = new Point(828, 220);
            kryptonComboBoxUbicacion.Name = "kryptonComboBoxUbicacion";
            kryptonComboBoxUbicacion.Size = new Size(192, 30);
            kryptonComboBoxUbicacion.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            kryptonComboBoxUbicacion.TabIndex = 20;
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.Location = new Point(630, 212);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new Size(192, 38);
            kryptonLabel1.TabIndex = 19;
            kryptonLabel1.Values.Text = "Ubicación";
            // 
            // kryptonDataGridView1
            // 
            kryptonDataGridView1.BorderStyle = BorderStyle.None;
            kryptonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            kryptonDataGridView1.Location = new Point(376, 680);
            kryptonDataGridView1.Name = "kryptonDataGridView1";
            kryptonDataGridView1.RowHeadersWidth = 62;
            kryptonDataGridView1.Size = new Size(965, 225);
            kryptonDataGridView1.TabIndex = 18;
            // 
            // kryptonComboBoxCategorias
            // 
            kryptonComboBoxCategorias.DropDownWidth = 112;
            kryptonComboBoxCategorias.Location = new Point(376, 349);
            kryptonComboBoxCategorias.Name = "kryptonComboBoxCategorias";
            kryptonComboBoxCategorias.Size = new Size(192, 30);
            kryptonComboBoxCategorias.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            kryptonComboBoxCategorias.TabIndex = 17;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(185, 349);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(192, 38);
            lblCategory.TabIndex = 16;
            lblCategory.Values.Text = "Categoria";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(376, 227);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(192, 31);
            txtProductName.TabIndex = 15;
            // 
            // lblName
            // 
            lblName.Location = new Point(185, 220);
            lblName.Name = "lblName";
            lblName.Size = new Size(192, 38);
            lblName.TabIndex = 14;
            lblName.Values.Text = "Nombre del producto";
            // 
            // lblCode
            // 
            lblCode.Location = new Point(175, 104);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(192, 38);
            lblCode.TabIndex = 13;
            lblCode.Values.Text = "Ingrese el Código";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(376, 117);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(192, 31);
            txtCode.TabIndex = 12;
            // 
            // ucProduct
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(kryptonPanel1);
            Name = "ucProduct";
            Size = new Size(1516, 1008);
            Load += ucProduct_Load;
            ((System.ComponentModel.ISupportInitialize)kryptonPanel1).EndInit();
            kryptonPanel1.ResumeLayout(false);
            kryptonPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)kryptonComboBoxUbicacion).EndInit();
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)kryptonComboBoxCategorias).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Krypton.Toolkit.KryptonContextMenu kryptonContextMenu1;
        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonButton kryptonButton1;
        private Krypton.Toolkit.KryptonTextBox txtStock;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonComboBox kryptonComboBoxUbicacion;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonDataGridView kryptonDataGridView1;
        private Krypton.Toolkit.KryptonComboBox kryptonComboBoxCategorias;
        private Krypton.Toolkit.KryptonLabel lblCategory;
        private Krypton.Toolkit.KryptonTextBox txtProductName;
        private Krypton.Toolkit.KryptonLabel lblName;
        private Krypton.Toolkit.KryptonLabel lblCode;
        private Krypton.Toolkit.KryptonTextBox txtCode;
    }
}
