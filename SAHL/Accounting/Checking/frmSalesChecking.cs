using System;
using System.Data;
using System.Windows.Forms;
using Business_Logic_Layer;

namespace SAHL.Accounting.Checking
{
    public partial class frmSalesChecking : Form
    {
        public frmSalesChecking()
        {
            InitializeComponent();
        }

        private void frmSalesChecking_Load(object sender, EventArgs e)
        {
            _FillCategories();
        }

        private void _FillCategories()
        {
            DataTable dt = clsCategories.GetAllCategories();

            cbCategory.Items.Clear();
            cbCategory.Items.Add("All");

            foreach (DataRow row in dt.Rows)
            {
                cbCategory.Items.Add(row["CategoryName"].ToString());
            }
            cbCategory.SelectedIndex = 0; // Select All
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date;
            toDate = new DateTime(toDate.Year, toDate.Month, toDate.Day, 23, 59, 59);

            string category = cbCategory.Text;
            if (category == "All") category = null;

            decimal totalIQD = clsInvoices.GetTotalSalesAmount(fromDate, toDate, category, "IQD");
            lblTotal.Text = totalIQD.ToString("N2") + " IQD";

            decimal totalUSD = clsInvoices.GetTotalSalesAmount(fromDate, toDate, category, "USD");
            lblTotalUSD.Text = totalUSD.ToString("N2") + " USD";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
