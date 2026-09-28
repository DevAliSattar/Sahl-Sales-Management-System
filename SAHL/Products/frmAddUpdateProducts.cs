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
using SAHL.Global;

namespace SAHL.Products
{
    public partial class frmAddUpdateProducts : Form
    {
        public delegate void DataBackEventHandler(object sender, int ProductID);
        public event DataBackEventHandler DataBack;
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        public int _ProductID = -1;
        public clsProducts _Products;


        public frmAddUpdateProducts()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
            _Products = new clsProducts();
        }

        public frmAddUpdateProducts(int ProductID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _ProductID = ProductID;
        }


        private void _FillCategories()
        {
            DataTable dtCategories = clsCategories.GetAllCategories();
            cbCategory.Items.Clear();
            foreach (DataRow row in dtCategories.Rows)
            {
                cbCategory.Items.Add(row["CategoryName"]);
            }
            if (cbCategory.Items.Count > 0)
                cbCategory.SelectedIndex = 0;
        }

        private void _ResetDefualtValues()
        {
            _FillCategories();
            if (_Mode == enMode.AddNew)
            {
                lbltitle.Text = "اضافة مادة";
            }
            else
            {
                lbltitle.Text = "تعديل مادة";
            }
            txtProductName.Text = "";
            txtDescription.Text = "";
            txtSalePrice.Text = "";
            txtPurchasePrice.Text = "";
            txtQuantityInStock.Text = "";
        }
        private void _LoadData()
        {
            _Products = clsProducts.Find(_ProductID);
            if (_Products == null)
            {
                MessageBox.Show("المادة غير موجودة", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }
            txtProductName.Text = _Products.ProductName?.Trim() ?? "";
            cbCategory.SelectedItem = _Products.Category?.Trim() ?? "";
            txtQuantityInStock.Text = _Products.QuantityInStock?.ToString().Trim() ?? "";
            txtDescription.Text = _Products.Description?.Trim() ?? "";
            txtPurchasePrice.Text = _Products.PurchasePrice?.ToString().Trim() ?? "";
            txtSalePrice.Text = _Products.SalePrice?.ToString().Trim() ?? "";
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddUpdateProducts_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("بعض الحقول غير مملوءة", "خطا", MessageBoxButtons.OK);
                return;
            }
            _Products.ProductName = txtProductName.Text.Trim();
            _Products.Category = cbCategory.Text.Trim();
            _Products.Description = txtDescription.Text.Trim();

            _Products.QuantityInStock = string.IsNullOrEmpty(txtQuantityInStock.Text.Trim()) ? (int?)null : Convert.ToInt32(txtQuantityInStock.Text.Trim());
            _Products.PurchasePrice = string.IsNullOrEmpty(txtPurchasePrice.Text.Trim()) ? (decimal?)null : Convert.ToDecimal(txtPurchasePrice.Text.Trim());
            _Products.SalePrice = string.IsNullOrEmpty(txtSalePrice.Text.Trim()) ? (decimal?)null : Convert.ToDecimal(txtSalePrice.Text.Trim());
            _Products.ExpiryDate = DateTime.Now;
            if (_Products.Save())
            {
                _Mode = enMode.Update;
                lbltitle.Text = "تعديل مادة";

                MessageBox.Show("تم الحفظ بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Trigger the event to send data back to the caller form.
                DataBack?.Invoke(this, _Products.ProductID);
            }
            else
                MessageBox.Show("لم يتم الحفظ", "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {

            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "املا الحقل");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(Temp, null);
            }

        }

        private void txtProductName_Validating(object sender, CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "املا الحقل");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(Temp, null);
            }
        }



        private void txtPurchasePrice_Validating(object sender, CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);
            if (!string.IsNullOrEmpty(Temp.Text.Trim()) && !decimal.TryParse(Temp.Text.Trim(), out _))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "ادخل رقم فقط");
            }
            else
            {
                errorProvider1.SetError(Temp, null);
            }

        }

        private void txtSalePrice_Validating(object sender, CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);
            if (!string.IsNullOrEmpty(Temp.Text.Trim()) && !decimal.TryParse(Temp.Text.Trim(), out _))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "ادخل رقم فقط");
            }
            else
            {
                errorProvider1.SetError(Temp, null);
            }

        }

        private void txtQuantityInStock_Validating(object sender, CancelEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            if (!string.IsNullOrEmpty(tb.Text.Trim()) && !int.TryParse(tb.Text, out _))
            {
                errorProvider1.SetError(tb, "ادخل رقم فقط");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tb, ""); // Clear the error if valid
            }

        }
    }
}
