using System;
using System.Data;
using System.Drawing;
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
            DateTime toDate = dtpToDate.Value.Date.AddDays(1).AddTicks(-1);

            string category = cbCategory.Text == "All" ? null : cbCategory.Text;

            // IQD Calculations
            decimal profitIQD = clsInvoices.GetNetProfit(fromDate, toDate, category, "IQD");
            lblProfitIQD.Text = profitIQD.ToString("N2") + " IQD";
            lblProfitIQD.ForeColor = profitIQD >= 0 ? Color.Green : Color.Red;

            // USD Calculations
            decimal profitUSD = clsInvoices.GetNetProfit(fromDate, toDate, category, "USD");
            lblProfitUSD.Text = profitUSD.ToString("N2") + " USD";
            lblProfitUSD.ForeColor = profitUSD >= 0 ? Color.Green : Color.Red;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
