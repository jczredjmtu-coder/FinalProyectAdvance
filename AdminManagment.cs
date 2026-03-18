using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalProyect
{
    public partial class AdminManagment : Form
    {
        public AdminManagment()
        {
            InitializeComponent();
        }

        private void kryptonLabel2_Click(object sender, EventArgs e)
        {

        }

        private void lblManagment_Click(object sender, EventArgs e)
        {
            ucProduct ucProduct = new ucProduct();
            ucProduct.Dock = DockStyle.Fill;
            kryptonPanel1.Controls.Clear();
            kryptonPanel1.Controls.Add(ucProduct);
        }
    }
}
