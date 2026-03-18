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
            txtCode = new Krypton.Toolkit.KryptonTextBox();
            lblCode = new Krypton.Toolkit.KryptonLabel();
            lblName = new Krypton.Toolkit.KryptonLabel();
            txtProductName = new Krypton.Toolkit.KryptonTextBox();
            lblCategory = new Krypton.Toolkit.KryptonLabel();
            kryptonComboBoxCategorias = new Krypton.Toolkit.KryptonComboBox();
            kryptonDataGridView1 = new Krypton.Toolkit.KryptonDataGridView();
            ((System.ComponentModel.ISupportInitialize)kryptonComboBoxCategorias).BeginInit();
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtCode
            // 
            txtCode.Location = new Point(1229, 56);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(150, 31);
            txtCode.TabIndex = 0;
            // 
            // lblCode
            // 
            lblCode.Location = new Point(945, 56);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(194, 44);
            lblCode.TabIndex = 1;
            lblCode.Values.Text = "Ingrese el Código";
            // 
            // lblName
            // 
            lblName.Location = new Point(36, 142);
            lblName.Name = "lblName";
            lblName.Size = new Size(194, 44);
            lblName.TabIndex = 2;
            lblName.Values.Text = "Nombre del producto";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(300, 142);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(150, 31);
            txtProductName.TabIndex = 3;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(36, 271);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(194, 44);
            lblCategory.TabIndex = 4;
            lblCategory.Values.Text = "Categoria";
            // 
            // kryptonComboBoxCategorias
            // 
            kryptonComboBoxCategorias.DropDownWidth = 112;
            kryptonComboBoxCategorias.Location = new Point(323, 294);
            kryptonComboBoxCategorias.Name = "kryptonComboBoxCategorias";
            kryptonComboBoxCategorias.Size = new Size(112, 30);
            kryptonComboBoxCategorias.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            kryptonComboBoxCategorias.TabIndex = 5;
            // 
            // kryptonDataGridView1
            // 
            kryptonDataGridView1.BorderStyle = BorderStyle.None;
            kryptonDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            kryptonDataGridView1.Location = new Point(227, 602);
            kryptonDataGridView1.Name = "kryptonDataGridView1";
            kryptonDataGridView1.RowHeadersWidth = 62;
            kryptonDataGridView1.Size = new Size(965, 225);
            kryptonDataGridView1.TabIndex = 6;
            // 
            // ucProduct
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(kryptonDataGridView1);
            Controls.Add(kryptonComboBoxCategorias);
            Controls.Add(lblCategory);
            Controls.Add(txtProductName);
            Controls.Add(lblName);
            Controls.Add(lblCode);
            Controls.Add(txtCode);
            Name = "ucProduct";
            Size = new Size(1516, 1008);
            Load += ucProduct_Load;
            ((System.ComponentModel.ISupportInitialize)kryptonComboBoxCategorias).EndInit();
            ((System.ComponentModel.ISupportInitialize)kryptonDataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonTextBox txtCode;
        private Krypton.Toolkit.KryptonLabel lblCode;
        private Krypton.Toolkit.KryptonLabel lblName;
        private Krypton.Toolkit.KryptonTextBox txtProductName;
        private Krypton.Toolkit.KryptonLabel lblCategory;
        private Krypton.Toolkit.KryptonComboBox kryptonComboBoxCategorias;
        private Krypton.Toolkit.KryptonDataGridView kryptonDataGridView1;
    }
}
