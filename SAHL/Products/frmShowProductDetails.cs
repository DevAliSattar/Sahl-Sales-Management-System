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
    public partial class frmShowProductDetails : Form
    {
        public frmShowProductDetails(int PersonID)
        {
            InitializeComponent();
            ctrlProductsInfo1.LoadProductInfo(PersonID);
        }
        public frmShowProductDetails(string ProductName)
        {
            InitializeComponent();
            ctrlProductsInfo1.LoadProductInfo(ProductName);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
