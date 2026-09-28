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

namespace SAHL.Products
{
    public partial class ctrlProductsInfoWithFilter : UserControl
    {

        public event Action<int> OnProductSelected;
        protected virtual void PersonSelected(int ProductID)
        {
            Action<int> handler = OnProductSelected;
            if (handler != null)
            {
                handler(ProductID); 
            }
        }

        public ctrlProductsInfoWithFilter()
        {
            InitializeComponent();
        }
        public int ProductID
        {
            get { return ctrlProductsInfo1.ProductID; }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!this.DesignMode)
            {
                txtFilter.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtFilter.AutoCompleteSource = AutoCompleteSource.CustomSource;
                AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
                DataTable dt = clsProducts.GetAllProduct();
                foreach (DataRow row in dt.Rows)
                {
                    coll.Add(row["ProductName"].ToString());
                }
                txtFilter.AutoCompleteCustomSource = coll;
            }
        }

        public clsProducts SelectedProductInfo
        {
            get { return ctrlProductsInfo1.SelectedProduct; }
        }


        public void LoadPersonInfo(int ProductID)
        {

            txtFilter.Text = ProductID.ToString();
            FindNow();

        }
        public void LoadPersonInfo(string ProductName)
        {

            txtFilter.Text = ProductName.ToString();
            FindNow();

        }
        public void FindNow()
        {
            ctrlProductsInfo1.LoadProductInfo(txtFilter.Text);
            if (OnProductSelected!=null )
            {
                OnProductSelected(ctrlProductsInfo1.ProductID);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("بعض الحقول غير مملوءة", "خطا في الادخال ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            FindNow();
        }

        private void txtFilter_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilter.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilter, "يرجى ملى الحقل");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(txtFilter, null);
            }
        }
    }
}
