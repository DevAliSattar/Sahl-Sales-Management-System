using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Business_Logic_Layer;

namespace SAHL.Accounting
{
    public partial class frmAccountDetails : Form
    {
        public frmAccountDetails()
        {
            InitializeComponent();

            // Wire up events manually if not done in designer
            this.Load += FrmAccountDetails_Load;
            this.button1.Click += Button1_Click;
            this.عرضالفاتورةToolStripMenuItem.Click += ShowInvoice_Click;
            this.dgvInvoices.CellDoubleClick += dgvInvoices_CellDoubleClick;
            dgvInvoices.CellFormatting -= dgvInvoices_CellFormatting; // إلغاء الاشتراك لتجنب التكرار
            dgvInvoices.CellFormatting += dgvInvoices_CellFormatting;
            // Attach Context Menu to Grid
            dgvInvoices.ContextMenuStrip = contextMenuStrip1;
        }

        private void FrmAccountDetails_Load(object sender, EventArgs e)
        {
            _LoadCustomers();
            txtSearchNotes.Visible = false;
            label6.Visible = false;
            cbCurrency.Items.Clear();
            cbCurrency.Items.Add("All");
            cbCurrency.Items.Add("IQD");
            cbCurrency.Items.Add("USD");
            cbCurrency.SelectedIndex = 0; // Default to All
        }

        // Helper class to avoid ComboBox binding issues
        public class CustomerItem
        {
            public string Name { get; set; }
            public int ID { get; set; }
            public override string ToString() { return Name; }
        }

        private void _LoadCustomers()
        {
            try
            {
                DataTable dt = clsCustomers.GetAllCustomers();
                cbCustomers.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    cbCustomers.Items.Add(new CustomerItem
                    {
                        Name = row["FullName"].ToString(),
                        ID = Convert.ToInt32(row["CustomerID"])
                    });
                }
                cbCustomers.AutoCompleteSource = AutoCompleteSource.ListItems;
                cbCustomers.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (cbCustomers.SelectedIndex == -1)
            {
                MessageBox.Show("الرجاء اختيار الحساب");
                return;
            }

            int customerID = -1;
            try
            {
                CustomerItem selected = cbCustomers.SelectedItem as CustomerItem;
                if (selected != null)
                    customerID = selected.ID;
                else return;
            }
            catch { return; }

            string selectedCurrency = cbCurrency.Text;
            txtSearchNotes.Visible = true;
            label6.Visible = true;

            // Get Data (All entries for customer)
            DataTable dtLedger = clsCustomerLedger.GetByCustomerID(customerID);

            DataView dv = new DataView(dtLedger);

            string filter = "";

            // Currency Filter
            if (selectedCurrency != "All")
            {
                if (selectedCurrency == "IQD")
                    filter = "(Currency = 'IQD' OR Currency IS NULL)";
                else
                    filter = $"Currency = '{selectedCurrency}'";
            }

            dv.RowFilter = filter;
            dv.Sort = "TranDate ASC";

            DataTable dtResult = new DataTable();
            dtResult.Columns.Add("InvoiceID", typeof(int)); // Hidden ID
            dtResult.Columns.Add("LedgerID", typeof(int));  // Hidden ID
            dtResult.Columns.Add("رقم القائمة/القيد", typeof(string));
            dtResult.Columns.Add("التاريخ", typeof(DateTime));
            dtResult.Columns.Add("النوع", typeof(string));
            dtResult.Columns.Add("البيان", typeof(string));
            dtResult.Columns.Add("المجموع الكلي", typeof(decimal));
            dtResult.Columns.Add("الواصل", typeof(decimal));
            dtResult.Columns.Add("الرصيد", typeof(decimal));
            dtResult.Columns.Add("العملة", typeof(string));

            decimal runningBalanceIQD = 0;
            decimal runningBalanceUSD = 0;

            foreach (DataRowView row in dv)
            {
                decimal debit = row["Debit"] != DBNull.Value ? Convert.ToDecimal(row["Debit"]) : 0;
                decimal credit = row["Credit"] != DBNull.Value ? Convert.ToDecimal(row["Credit"]) : 0;
                string currency = row["Currency"] != DBNull.Value ? row["Currency"].ToString() : "IQD";

                decimal currentBalance = 0;

                // حساب الرصيد التراكمي الصحيح (المدين - الدائن)
                if (currency == "USD")
                {
                    runningBalanceUSD += (debit - credit);
                    currentBalance = runningBalanceUSD;
                }
                else // IQD
                {
                    runningBalanceIQD += (debit - credit);
                    currentBalance = runningBalanceIQD;
                }

                string sourceType = row["SourceType"] != DBNull.Value ? row["SourceType"].ToString() : "";
                string displayNotes = row["Notes"] != DBNull.Value ? row["Notes"].ToString() : "";
                string numStr = "";

                // المرونة في التحقق من نوع المصدر (سواء كان نصاً أو رقماً)
                if (sourceType.Equals("Invoice", StringComparison.OrdinalIgnoreCase) || sourceType == "0" || sourceType == "1")
                {
                    sourceType = debit > 0 ? "فاتورة مبيعات" : "فاتورة مشتريات";
                    numStr = row["InvoiceID"] != DBNull.Value ? row["InvoiceID"].ToString() : "";
                }
                else if (sourceType.Equals("Journal", StringComparison.OrdinalIgnoreCase) || sourceType == "2")
                {
                    sourceType = debit > 0 ? "قيد مدين (صرف)" : "قيد دائن (قبض)";
                    numStr = row["EntryNumber"] != DBNull.Value ? row["EntryNumber"].ToString() : "";
                }

                dtResult.Rows.Add(
                    row["InvoiceID"],
                    row["LedgerID"],
                    numStr,
                    Convert.ToDateTime(row["TranDate"]),
                    sourceType,
                    displayNotes,
                    debit,
                    credit,
                    currentBalance,
                    currency
                );
            }

            // Apply Search Filter
            if (!string.IsNullOrWhiteSpace(txtSearchNotes.Text))
            {
                string searchValue = txtSearchNotes.Text.Replace("'", "''");
                dtResult.DefaultView.RowFilter = string.Format("البيان LIKE '%{0}%' OR [رقم القائمة/القيد] LIKE '%{0}%'", searchValue);
            }

            dtResult.DefaultView.Sort = "التاريخ DESC";
            dgvInvoices.DataSource = dtResult.DefaultView;
            dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // تفعيل الألوان المتناوبة
            dgvInvoices.RowsDefaultCellStyle.BackColor = Color.White;
            dgvInvoices.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240); // لون الرمادي الفاتح للأسطر الزوجية

            // تحسين مظهر التحديد (Color Selection)
            dgvInvoices.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dgvInvoices.DefaultCellStyle.SelectionForeColor = Color.White;

            // تحسين شكل الخطوط والأعمدة (اختياري)
            dgvInvoices.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvInvoices.GridColor = Color.Gainsboro;
            dgvInvoices.EnableHeadersVisualStyles = false;



            // Hide IDs
            if (dgvInvoices.Columns.Contains("InvoiceID")) dgvInvoices.Columns["InvoiceID"].Visible = false;
            if (dgvInvoices.Columns.Contains("LedgerID")) dgvInvoices.Columns["LedgerID"].Visible = false;

            // Formatting
            dgvInvoices.Columns["رقم القائمة/القيد"].FillWeight = 15;
            dgvInvoices.Columns["التاريخ"].FillWeight = 20;
            dgvInvoices.Columns["النوع"].FillWeight = 15;
            dgvInvoices.Columns["البيان"].FillWeight = 25;
            dgvInvoices.Columns["المجموع الكلي"].FillWeight = 15;
            dgvInvoices.Columns["الواصل"].FillWeight = 15;
            dgvInvoices.Columns["الرصيد"].FillWeight = 15;
            dgvInvoices.Columns["العملة"].FillWeight = 10;

            // Update Totals
            label5.Text = $"المجموع الكلي IQD : {runningBalanceIQD:N0}";
            label4.Text = $"المجموع الكلي $ : {runningBalanceUSD:N2}";
        }

        private void ShowInvoice_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.CurrentRow != null)
            {
                // Try Invoice First
                int invoiceID = 0;
                var invVal = dgvInvoices.CurrentRow.Cells["InvoiceID"].Value;
                if (invVal != null && int.TryParse(invVal.ToString(), out invoiceID) && invoiceID > 0)
                {
                    SAHL.Invoices.frmAddUpdateInvoice frm = new SAHL.Invoices.frmAddUpdateInvoice(invoiceID);
                    frm.ShowDialog();
                    return;
                }

                // Try Journal Entry
                int ledgerID = 0;
                var ledVal = dgvInvoices.CurrentRow.Cells["LedgerID"].Value;
                if (ledVal != null && int.TryParse(ledVal.ToString(), out ledgerID) && ledgerID > 0)
                {
                    frmJournalEntry frm = new frmJournalEntry(ledgerID);
                    frm.ShowDialog();
                    return;
                }

                MessageBox.Show("لم يتم العثور على تفاصيل لهذا السطر");
            }
        }

        // Deprecated: Validated by ShowInvoice_Click now handling both
        private void ShowEntry_Click(object sender, EventArgs e)
        {
            ShowInvoice_Click(sender, e);
        }

        private void dgvInvoices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ShowInvoice_Click(sender, e);
            }
        }

        private void btnJournalEntry_Click(object sender, EventArgs e)
        {
            Form frm = new frmJournalEntry();
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvInvoices_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvInvoices.Columns[e.ColumnIndex].Name == "النوع" && e.Value != null)
            {
                string typeValue = e.Value.ToString();
                Color rowColor = Color.White; // اللون الافتراضي

                switch (typeValue)
                {
                    case "فاتورة مبيعات":
                        rowColor = Color.LightGreen; // أخضر
                        break;

                    case "فاتورة مشتريات":
                        rowColor = Color.Khaki; // أصفر
                        break;

                    case "قيد دائن (قبض)":
                        rowColor = Color.LightSkyBlue; // أزرق فاتح مائل للأخضر/القبض
                        break;

                    case "قيد مدين (صرف)":
                        rowColor = Color.Moccasin; // أصفر دافئ/بيج فاتح
                        break;
                }

                // تطبيق اللون على الصف كاملاً
                dgvInvoices.Rows[e.RowIndex].DefaultCellStyle.BackColor = rowColor;
            }
        }
    }
}
