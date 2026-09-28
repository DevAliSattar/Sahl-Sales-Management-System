using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business_Logic_Layer;
using SAHL.Properties;

namespace SAHL.Products
{
    public partial class ctrlProductsInfo : UserControl
    {
        private clsProducts _Products;

        private int _ProductsID = -1;

        public clsProducts SelectedProduct
        {
            get { return _Products; }
        }

        public int ProductID
        { 
        get { return _ProductsID; }
        }
        public ctrlProductsInfo()
        {
            InitializeComponent();
        }
        public void LoadProductInfo(int ProductID)
        {
            _Products = clsProducts.Find(ProductID);
            if (_Products == null)
            {
                ResetPersonInfo();
                MessageBox.Show("لا يوجد منتج بهذا الاسم ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();
        }
        public void LoadProductInfo(string ProductName)
        {
            _Products = clsProducts.Find(ProductName);
            if (_Products == null)
            {
                ResetPersonInfo();
                MessageBox.Show("لا يوجد منتج بهذا الاسم ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();
        }
        public void ResetPersonInfo()
        {
            _ProductsID = -1;
            lblName.Text = "[????]";
            lblProductDescription.Text = "[????]";
            lblProductQuantity.Text = "[????]";
            lblPurchasePrice.Text = "[????]";
            lblSalePrice.Text = "[????]";
            lblProductCategory.Text = "[????]";
        }
        public void _FillPersonInfo()
        {
            _ProductsID = _Products.ProductID;
            lblName.Text = _Products.ProductName;
            lblProductDescription.Text = _Products.Description;
            lblProductQuantity.Text = _Products.QuantityInStock.ToString();
            lblPurchasePrice.Text = _Products.PurchasePrice.ToString();
            lblSalePrice.Text = _Products.SalePrice.ToString();
            lblProductCategory.Text = _Products.Category;
        }
    }
}
