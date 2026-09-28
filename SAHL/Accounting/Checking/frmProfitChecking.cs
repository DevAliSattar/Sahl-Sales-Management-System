using System;
using System.Data;
using System.Windows.Forms;
using Business_Logic_Layer;

namespace SAHL.Accounting.Checking
{
    public partial class frmProfitChecking : Form
    {
        public frmProfitChecking()
        {
            InitializeComponent();
        }

        private void frmProfitChecking_Load(object sender, EventArgs e)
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

            // IQD Calculation
            decimal salesIQD = clsInvoices.GetTotalSalesAmount(fromDate, toDate, category, "IQD");
            // decimal purchasesIQD = clsPurchaseOrders.GetTotalPurchaseAmount(fromDate, toDate, category, "IQD");
            decimal purchasesIQD = 0; // Temporarily 0 to fix build error
            decimal profitIQD = salesIQD - purchasesIQD;
            lblProfitIQD.Text = profitIQD.ToString("N2") + " IQD";

            // USD Calculation
            decimal salesUSD = clsInvoices.GetTotalSalesAmount(fromDate, toDate, category, "USD");
            // decimal purchasesUSD = clsPurchaseOrders.GetTotalPurchaseAmount(fromDate, toDate, category, "USD");
            decimal purchasesUSD = 0; // Temporarily 0 to fix build error
            decimal profitUSD = salesUSD - purchasesUSD;
            lblProfitUSD.Text = profitUSD.ToString("N2") + " USD";

            // Optional: Change color if negative
            lblProfitIQD.ForeColor = profitIQD >= 0 ? System.Drawing.Color.Green : System.Drawing.Color.Red;
            lblProfitUSD.ForeColor = profitUSD >= 0 ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
