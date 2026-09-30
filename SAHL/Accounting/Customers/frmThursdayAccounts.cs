using System;
using System.Data;
using System.Windows.Forms;
using Business_Logic_Layer;
using SAHL.Accounting.Customers;

namespace SAHL.Accounting
{
    public partial class frmThursdayAccounts : Form
    {
        public frmThursdayAccounts()
        {
            InitializeComponent();
        }

        private void frmThursdayAccounts_Load_1(object sender, EventArgs e)
        {
            _LoadThursdayData();
        }

        private void _LoadThursdayData()
        {
            try
            {
                // 1. جلب البيانات التجميعية لحسابات يوم الخميس عبر الـ BLL
                DataTable dtLedger = clsCustomerLedger.GetThursdayAccountsSummary();

                // 2. بناء جدول النتائج للعرّض بنفس نمط كشف الحساب
                DataTable dtResult = new DataTable();
                dtResult.Columns.Add("CustomerID", typeof(int)); // المخفي
                dtResult.Columns.Add("اسم الزبون", typeof(string));
                dtResult.Columns.Add("المبلغ المعطى", typeof(decimal));
                dtResult.Columns.Add("المبلغ المسدد", typeof(decimal));
                dtResult.Columns.Add("المبلغ المتبقي", typeof(decimal));
                dtResult.Columns.Add("نسبة الواصل %", typeof(string));
                dtResult.Columns.Add("العملة", typeof(string));

                decimal totalGivenIQD = 0;
                decimal totalPaidIQD = 0;
                decimal totalRemainingIQD = 0;

                foreach (DataRow row in dtLedger.Rows)
                {
                    int customerID = Convert.ToInt32(row["CustomerID"]);
                    string customerName = row["FullName"] != DBNull.Value ? row["FullName"].ToString() : "";
                    decimal given = row["TotalGiven"] != DBNull.Value ? Convert.ToDecimal(row["TotalGiven"]) : 0;
                    decimal paid = row["TotalPaid"] != DBNull.Value ? Convert.ToDecimal(row["TotalPaid"]) : 0;
                    string currency = row["Currency"] != DBNull.Value ? row["Currency"].ToString() : "IQD";

                    decimal remaining = given - paid;

                    // عرض المطلوبين فقط (الذين لديهم متبقي أكبر من صفر)
                    if (remaining <= 0) continue;

                    double percentage = given > 0 ? (double)(paid / given) * 100 : 0;
                    string percentageStr = $"{percentage:F1}%";

                    totalGivenIQD += given;
                    totalPaidIQD += paid;
                    totalRemainingIQD += remaining;

                    dtResult.Rows.Add(
                        customerID,
                        customerName,
                        given,
                        paid,
                        remaining,
                        percentageStr,
                        currency
                    );
                }

                DataView dv = new DataView(dtResult);

                // تطبيق الفلترة عبر مربع البحث
                if (!string.IsNullOrWhiteSpace(txtSearchCustomer.Text))
                {
                    string searchValue = txtSearchCustomer.Text.Replace("'", "''");
                    dv.RowFilter = string.Format("[اسم الزبون] LIKE '%{0}%'", searchValue);
                }

                dv.Sort = "المبلغ المتبقي DESC";
                dgvThursday.DataSource = dv;
                dgvThursday.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // إخفاء عمود الـ ID
                if (dgvThursday.Columns.Contains("CustomerID"))
                    dgvThursday.Columns["CustomerID"].Visible = false;

                // تحديث المجاميع في اللوحات العلوية/السفلية
                if (lblTotalGiven != null) lblTotalGiven.Text = $"إجمالي المعطى: {totalGivenIQD:N0}";
                if (lblTotalPaid != null) lblTotalPaid.Text = $"إجمالي المسدد: {totalPaidIQD:N0}";
                if (lblTotalRemaining != null) lblTotalRemaining.Text = $"إجمالي المتبقي: {totalRemainingIQD:N0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل حسابات الخميس: " + ex.Message,
                                "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _OpenUnpaidItemsReport()
        {
            if (dgvThursday.CurrentRow != null)
            {
                int customerID = 0;
                var valID = dgvThursday.CurrentRow.Cells["CustomerID"].Value;

                // استخدام int.TryParse لنفس طريقة كشف الحساب لمنع الأخطاء
                if (valID != null && int.TryParse(valID.ToString(), out customerID) && customerID > 0)
                {
                    string customerName = dgvThursday.CurrentRow.Cells["اسم الزبون"].Value != null
                        ? dgvThursday.CurrentRow.Cells["اسم الزبون"].Value.ToString()
                        : "";

                    // فتح فورم الكشف الفرعي وتمرير البيانات عبر الـ Constructor
                    frmUnpaidItemsDetails frm = new frmUnpaidItemsDetails(customerID, customerName);
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("عفواً، لم يتم العثور على معرّف الزبون بشكل صحيح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("الرجاء تحديد زبون من القائمة أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnUnpaidReport_Click(object sender, EventArgs e)
        {
            _OpenUnpaidItemsReport();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _LoadThursdayData();
        }

        private void dgvThursday_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _OpenUnpaidItemsReport();
            }
        }

        private void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {
            _LoadThursdayData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}