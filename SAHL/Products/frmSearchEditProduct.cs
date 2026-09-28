using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SAHL.Products
{
    public partial class frmSearchEditProduct : Form
    {
       private int _ProductID;
        public frmSearchEditProduct()
        {
            InitializeComponent();
        }

        private void ctrlProductsInfoWithFilter1_OnProductSelected(int obj)
        {
            _ProductID = obj;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdateProducts(ctrlProductsInfoWithFilter1.ProductID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
