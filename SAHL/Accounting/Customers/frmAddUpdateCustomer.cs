using System;
using System.Windows.Forms;
using Business_Logic_Layer;
using SAHL.Global;

namespace SAHL.Customers
{
    public partial class frmAddUpdateCustomer : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _CustomerID = -1;
        private clsCustomers _Customer;

        public delegate void DataBackEventHandler(object sender, int CustomerID);
        public event DataBackEventHandler DataBack;

        public frmAddUpdateCustomer()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddUpdateCustomer(int CustomerID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _CustomerID = CustomerID;
        }

        private void _LoadData()
        {
            _Customer = clsCustomers.Find(_CustomerID);

            if (_Customer == null)
            {
                MessageBox.Show("لايوجد حساب بهذا المعرف= " + _CustomerID, "لايوجد", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            lblTitle.Text = "تعديل حساب";
            txtFullName.Text = _Customer.FullName;
            txtPhone.Text = _Customer.Phone;
            txtEmail.Text = _Customer.Email;
            txtAddress.Text = _Customer.Address;
        }

        private void frmAddUpdateCustomer_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "إضافة حساب";
                _Customer = new clsCustomers();
                return;
            }

            _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("بعض الحقول غير مملوءة", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _Customer.FullName = txtFullName.Text.Trim();
            _Customer.Phone = txtPhone.Text.Trim();
            _Customer.Email = txtEmail.Text.Trim();
            _Customer.Address = txtAddress.Text.Trim();
            _Customer.RegistrationDate = DateTime.Now; // Or keep existing on update? Using Now for simplicity or DB handles it. Code resets to Now for AddNew in logic layer.

            if (_Customer.Save())
            {
                MessageBox.Show("تم الحفظ بنجاح", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DataBack?.Invoke(this, _Customer.CustomerID);
                this.Close();
            }
            else
            {
                MessageBox.Show("خطا: لم يتم الحفظ", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFullName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "املئ الحقل");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(Temp, null);
            }
        }

        private void txtPhone_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void txtEmail_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                if (clsValidation.ValidateEmail(txtEmail.Text))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(Temp, "املئ الحقل");
                }

            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(Temp, null);
            }
  
        }

        private void txtAddress_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

    }
}
