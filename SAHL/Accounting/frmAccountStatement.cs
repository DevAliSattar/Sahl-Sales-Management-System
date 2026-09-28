using System;
using System.Data;
using System.Windows.Forms;
using Business_Logic_Layer;

namespace SAHL.Accounting
{
    public partial class frmAccountStatement : Form
    {
        public frmAccountStatement()
        {
            InitializeComponent();
        }

        private void frmAccountStatement_Load(object sender, EventArgs e)
        {
            //_LoadCustomers();

            cmbCurrency.Items.Clear();
            cmbCurrency.Items.Add("All");
            cmbCurrency.Items.Add("IQD");
            cmbCurrency.Items.Add("USD");
            cmbCurrency.SelectedIndex = 0; // Default to All

            cmbSearchType.Items.Clear();
            cmbSearchType.Items.Add("رقم الفاتورة");
            cmbSearchType.Items.Add("رقم القيد");
            cmbSearchType.SelectedIndex = 0; // Default to Invoice

            // Setup Context Menu
            ContextMenuStrip menu = new ContextMenuStrip();
            ToolStripMenuItem item = new ToolStripMenuItem("عرض التفاصيل");
            item.Click += ShowDetails_Click;
            menu.Items.Add(item);
            dgvStatement.ContextMenuStrip = menu;
        }

        /*
                public class CustomerItem
                {
                    public string Name { get; set; }
                    public int ID { get; set; }
                    public override string ToString()
                    {
                        return Name;
                    }
                }

                private void _LoadCustomers()
                {
                    DataTable dt = clsCustomers.GetAllCustomers();
                    // cmbCustomer.Items.Clear();
                    foreach (DataRow row in dt.Rows)
                    {
                        // cmbCustomer.Items.Add(new CustomerItem { Name = row["FullName"].ToString(), ID = Convert.ToInt32(row["CustomerID"]) });
                    }
                    // AutoComplete works better with ToString() when not data bound
                    // cmbCustomer.AutoCompleteSource = AutoCompleteSource.ListItems;
                    // cmbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                }
        */

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // 0. Search Type
            bool searchByInvoice = (cmbSearchType.SelectedIndex == 0); // 0 = Invoice, 1 = Entry

            string searchIDText = txtSearchID.Text.Trim();
            int searchID = -1;

            if (!string.IsNullOrEmpty(searchIDText) && int.TryParse(searchIDText, out searchID))
            {
                int? ownerCustomerID = null;

                if (searchByInvoice)
                {
                    ownerCustomerID = clsCustomerLedger.GetCustomerIDByInvoiceID(searchID);
                }
                else
                {
                    ownerCustomerID = clsCustomerLedger.GetCustomerIDByEntryNumber(searchID);
                }

                if (ownerCustomerID.HasValue)
                {
                    /*
                    foreach (var item in cmbCustomer.Items)
                    {
                        CustomerItem cItem = item as CustomerItem;
                        if (cItem != null && cItem.ID == ownerCustomerID.Value)
                        {
                            cmbCustomer.SelectedItem = item;
                            break;
                        }
                    }
                    */
                }
            }

            /*
            if (cmbCustomer.SelectedIndex == -1)
            {
                MessageBox.Show("الرجاء اختيار الزبون");
                return;
            }

            int customerID = -1;
            try
            {
                CustomerItem selected = cmbCustomer.SelectedItem as CustomerItem;
                if (selected != null)
                    customerID = selected.ID;
                else return;
            }
            catch { return; }
            */
            // Temporary default for testing if needed, or return
            int customerID = 1; // Default or error


            string selectedCurrency = cmbCurrency.Text;

            // Get Data (All entries for customer)
            DataTable dtLedger = clsCustomerLedger.GetByCustomerID(customerID);

            DataView dv = new DataView(dtLedger);

            string filter = "";

            // Currency Filter
            if (selectedCurrency != "All")
            {
                if (selectedCurrency == "IQD")
                    filter = $"(Currency = 'IQD' OR Currency IS NULL)";
                else
                    filter = $"Currency = '{selectedCurrency}'";
            }

            // ID Filter
            if (searchID != -1)
            {
                string idFilter = "";
                if (searchByInvoice)
                {
                    idFilter = $"InvoiceID = {searchID}";
                }
                else
                {
                    idFilter = $"EntryNumber = {searchID}";
                }

                if (!string.IsNullOrEmpty(filter))
                    filter += $" AND {idFilter}";
                else
                    filter = idFilter;
            }

            dv.RowFilter = filter;
            dv.Sort = "TranDate ASC";

            DataTable dtResult = new DataTable();
            dtResult.Columns.Add("InvoiceID", typeof(int)); // Hidden ID
            dtResult.Columns.Add("LedgerID", typeof(int));  // Hidden ID
            dtResult.Columns.Add("التاريخ", typeof(DateTime));
            dtResult.Columns.Add("النوع", typeof(string));
            dtResult.Columns.Add("الملاحظات", typeof(string));
            dtResult.Columns.Add("مدين", typeof(decimal));
            dtResult.Columns.Add("دائن", typeof(decimal));
            dtResult.Columns.Add("الرصيد", typeof(decimal));
            dtResult.Columns.Add("العملة", typeof(string)); // Added Currency Column
            dtResult.Columns.Add("رقم القيد", typeof(string)); // Added Entry Number Column

            decimal runningBalanceIQD = 0;
            decimal runningBalanceUSD = 0;

            foreach (DataRowView row in dv)
            {
                decimal debit = Convert.ToDecimal(row["Debit"]);
                decimal credit = Convert.ToDecimal(row["Credit"]);
                string currency = row["Currency"] != DBNull.Value ? row["Currency"].ToString() : "IQD";

                decimal currentBalance = 0;

                if (currency == "USD")
                {
                    runningBalanceUSD += (debit - credit);
                    currentBalance = runningBalanceUSD;
                }
                else // IQD (or null treated as IQD)
                {
                    runningBalanceIQD += (debit - credit);
                    currentBalance = runningBalanceIQD;
                }

                string sourceType = row["SourceType"] != DBNull.Value ? row["SourceType"].ToString() : "";
                if (sourceType == "Invoice") sourceType = "فاتورة";
                else if (sourceType == "Journal") sourceType = "قيد";

                dtResult.Rows.Add(
                    row["InvoiceID"],
                    row["LedgerID"],
                    Convert.ToDateTime(row["TranDate"]),
                    sourceType,
                    row["Notes"],
                    debit,
                    credit,
                    currentBalance,
                    currency,
                    row["EntryNumber"] != DBNull.Value ? row["EntryNumber"].ToString() : ""
                );
            }

            dtResult.DefaultView.Sort = "التاريخ DESC";
            dgvStatement.DataSource = dtResult;
            dgvStatement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStatement.Columns["InvoiceID"].Visible = false; // Hide ID
            dgvStatement.Columns["LedgerID"].Visible = false;  // Hide ID

            // Adjust Weights
            dgvStatement.Columns["التاريخ"].FillWeight = 15;
            dgvStatement.Columns["النوع"].FillWeight = 15;
            dgvStatement.Columns["الملاحظات"].FillWeight = 40; // More space for notes
            dgvStatement.Columns["مدين"].FillWeight = 15;
            dgvStatement.Columns["دائن"].FillWeight = 15;
            dgvStatement.Columns["الرصيد"].FillWeight = 15;
            dgvStatement.Columns["العملة"].FillWeight = 10;
            dgvStatement.Columns["رقم القيد"].FillWeight = 10;

            // Apply Currency Formatting
            string format = (selectedCurrency == "IQD") ? "N0" : "N2";
            dgvStatement.Columns["مدين"].DefaultCellStyle.Format = format;
            dgvStatement.Columns["دائن"].DefaultCellStyle.Format = format;
            dgvStatement.Columns["الرصيد"].DefaultCellStyle.Format = format;

            if (selectedCurrency == "All")
            {
                lblFinalBalance.Text = $"{runningBalanceIQD:N0} IQD | {runningBalanceUSD:N2} USD";
            }
            else
            {
                decimal final = (selectedCurrency == "USD") ? runningBalanceUSD : runningBalanceIQD;
                lblFinalBalance.Text = final.ToString("N2") + " " + selectedCurrency;
            }
        }

        private void ShowDetails_Click(object sender, EventArgs e)
        {
            if (dgvStatement.CurrentRow != null)
            {
                // Logic to open details...
                int invoiceID = 0;
                var invVal = dgvStatement.CurrentRow.Cells["InvoiceID"].Value;
                if (invVal != null && int.TryParse(invVal.ToString(), out invoiceID) && invoiceID > 0)
                {
                    SAHL.Invoices.frmAddUpdateInvoice frm = new SAHL.Invoices.frmAddUpdateInvoice(invoiceID);
                    frm.ShowDialog();
                    return;
                }

                int ledgerID = 0;
                var ledCheck = dgvStatement.CurrentRow.Cells["LedgerID"].Value;
                if (ledCheck != null && int.TryParse(ledCheck.ToString(), out ledgerID) && ledgerID > 0)
                {
                    frmJournalEntry frm = new frmJournalEntry(ledgerID);
                    frm.ShowDialog();
                }
            }
        }

        private void txtSearchID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
