using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SAHL.Products.Categories;


namespace SAHL.Products
{
    public partial class frmProductsMainMenu : Form
    {
        public frmProductsMainMenu()
        {
            InitializeComponent();
            lbltime.Text = DateTime.Now.ToString();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdateProducts();
            frm.ShowDialog();
        }

        private void btnshowProducts_Click(object sender, EventArgs e)
        {
            Form frm = new frmShowProducts();
            frm.ShowDialog();
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            Form frm = new frmSearchEditProduct();
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form frm = new frmShowCategories();
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form frm = new frmlistofitems();
            frm.ShowDialog();
        }
    }
}
