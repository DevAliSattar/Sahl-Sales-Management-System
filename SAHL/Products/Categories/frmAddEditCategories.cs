using System;
using System.Windows.Forms;
using Business_Logic_Layer;

namespace SAHL.Products.Categories
{
    public partial class frmAddEditCategories : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _CategoryID = -1;
        private clsCategories _Category;

        public frmAddEditCategories()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddEditCategories(int CategoryID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _CategoryID = CategoryID;
        }

        private void _LoadData()
        {
            _Category = clsCategories.Find(_CategoryID);

            if (_Category == null)
            {
                MessageBox.Show("No Category with ID = " + _CategoryID, "Category Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            lblTitle.Text = "تعديل صنف";
            txtCategoryName.Text = _Category.CategoryName;
        }

        private void frmAddEditCategories_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "اضافة صنف";
                _Category = new clsCategories();
                return;
            }

            _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("بعض الحقول غير مملوءة", "خطا", MessageBoxButtons.OK);
                return;
            }

            _Category.CategoryName = txtCategoryName.Text.Trim();
            // _Category.DateAdded = DateTime.Now; // Usually set on creation, handled by BLL or DB Default

            if (_Category.Save())
            {
                _Mode = enMode.Update;
                lblTitle.Text = "تعديل صنف";
                MessageBox.Show("تم الحفظ", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error: لم يتم الحفظ", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCategoryName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCategoryName, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(txtCategoryName, null);
            }
        }
    }
}
