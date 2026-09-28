using System;
using System.Data;
using System.Windows.Forms;
using Business_Logic_Layer;
using System.Drawing;
using System.Drawing.Printing;

namespace SAHL.Accounting
{
    public partial class frmJournalEntry : Form
    {
        private enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode = enMode.AddNew;
        private int _LedgerID = -1;
        private clsCustomerLedger _Ledger;

        public frmJournalEntry(int LedgerID = -1)
        {
            InitializeComponent();
            _LedgerID = LedgerID;
            _Mode = (LedgerID == -1) ? enMode.AddNew : enMode.Update;
        }

        private void frmJournalEntry_Load(object sender, EventArgs e)
        {
            _UpdateBalance(sender, e);
            _LoadCustomers();
            cmbCurrency.SelectedIndex = 1; // IQD Default

            // Disable Entry Number Editing
            numEntryNumber.Enabled = false;

            if (_Mode == enMode.Update)
            {
                lblLedgerIDValue.Text = _LedgerID.ToString();
                _LoadLedgerData();
            }
            else
            {
                lblLedgerIDValue.Text = "جديد";
                numEntryNumber.Value = clsCustomerLedger.GetNextEntryNumber();
            }
            btnPrintEntry.Click += btnPrint_Click;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintEntryPage);
            PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.WindowState = FormWindowState.Maximized;
            printPreviewDialog.ShowDialog();
        }

        private void PrintEntryPage(object sender, PrintPageEventArgs e)
        {
            // Graphics setup
            Graphics g = e.Graphics;
            int margin = 50;
            int pageWidth = e.PageBounds.Width;
            int currentY = margin;

            // Fonts
            Font titleFont = new Font("Janna LT", 20, FontStyle.Bold);
            Font headerFont = new Font("Janna LT", 14, FontStyle.Bold);
            Font contentFont = new Font("Janna LT", 12, FontStyle.Regular);

            // Title
            string storeName = SAHL.Global.clsGlobal.CurrentUser?.UserName ?? "سند قيد";
            if (string.IsNullOrEmpty(storeName)) storeName = "سند قيد";

            SizeF titleSize = g.MeasureString(storeName, titleFont);
            g.DrawString(storeName, titleFont, Brushes.Black, (pageWidth - titleSize.Width) / 2, currentY);
            currentY += 40;

            string subTitle = "سند قيد - Journal Entry";
            SizeF subTitleSize = g.MeasureString(subTitle, headerFont);
            g.DrawString(subTitle, headerFont, Brushes.Gray, (pageWidth - subTitleSize.Width) / 2, currentY);
            currentY += 60;

            // Box for details
            int boxWidth = pageWidth - (2 * margin);
            int boxHeight = 400; // Approximate
            // g.DrawRectangle(Pens.Black, margin, currentY, boxWidth, boxHeight);

            // Data Preparation
            string entryID = lblLedgerIDValue.Text;
            string entryNumber = numEntryNumber.Value.ToString();
            string customerName = cmbCustomer.Text;
            string date = dtpDate.Value.ToString("yyyy/MM/dd");
            string amount = numAmount.Value.ToString("N2");
            string currency = cmbCurrency.Text;
            string type = rbDebit.Checked ? "مدين (صرف)" : "دائن (قبض)";
            string notes = txtNotes.Text;

            // Right-to-Left Layout setup
            StringFormat rtlFormat = new StringFormat();
            rtlFormat.Alignment = StringAlignment.Far; // Right aligned

            int labelX = pageWidth - margin - 200; // X position for labels
            int valueX = pageWidth - margin - 220; // X position for values starts (going left)

            // Helper to draw rows
            void DrawRow(string label, string value, ref int y)
            {
                g.DrawString(label, headerFont, Brushes.Black, new RectangleF(margin, y, pageWidth - 2 * margin, 30), rtlFormat);
                g.DrawString(value, contentFont, Brushes.DarkBlue, new RectangleF(margin, y, pageWidth - 2 * margin - 150, 30), rtlFormat);
                y += 40;
            }

            DrawRow(": رقم السند", entryID, ref currentY);
            DrawRow(": رقم القيد", entryNumber, ref currentY);
            DrawRow(": الحساب", customerName, ref currentY);
            DrawRow(": التاريخ", date, ref currentY);
            DrawRow(": نوع العملية", type, ref currentY);

            currentY += 10;
            g.DrawLine(Pens.Gray, margin, currentY, pageWidth - margin, currentY);
            currentY += 20;

            DrawRow(": المبلغ", $"{amount} {currency}", ref currentY);

            currentY += 10;
            g.DrawLine(Pens.Gray, margin, currentY, pageWidth - margin, currentY);
            currentY += 20;

            // Notes might be multiline
            g.DrawString(": ملاحظات", headerFont, Brushes.Black, new RectangleF(margin, currentY, pageWidth - 2 * margin, 30), rtlFormat);
            currentY += 30;

            RectangleF notesRect = new RectangleF(margin, currentY, pageWidth - 2 * margin, 100);
            g.DrawString(notes, contentFont, Brushes.Black, notesRect, rtlFormat);

            // Footer
            currentY = e.PageBounds.Height - 100;
            g.DrawLine(Pens.Black, margin, currentY, pageWidth - margin, currentY);
            currentY += 10;
            string footer = "توقيع المحاسب: __________________";
            g.DrawString(footer, headerFont, Brushes.Black, margin, currentY);

        }

        private void _LoadLedgerData()
        {
            _Ledger = clsCustomerLedger.Find(_LedgerID);
            if (_Ledger == null)
            {
                MessageBox.Show("لايوجد قيد بهذا المعرف");
                this.Close();
                return;
            }

            // Populate Fields
            // Use SelectedValue for Customer
            foreach (var item in cmbCustomer.Items)
            {
                // Using dynamic to access anonymous type properties
                dynamic obj = item;
                if (obj.Value == _Ledger.CustomerID)
                {
                    cmbCustomer.SelectedItem = item;
                    break;
                }
            }

            cmbCurrency.SelectedItem = _Ledger.Currency;
            dtpDate.Value = _Ledger.TranDate;
            numEntryNumber.Value = _Ledger.EntryNumber ?? 0;
            txtNotes.Text = _Ledger.Notes;

            if (_Ledger.Debit > 0)
            {
                rbDebit.Checked = true;
                numAmount.Value = _Ledger.Debit;
            }
            else
            {
                rbCredit.Checked = true;
                numAmount.Value = _Ledger.Credit;
            }
        }

        private void _LoadCustomers()
        {
            DataTable dt = clsCustomers.GetAllCustomers();
            foreach (DataRow row in dt.Rows)
            {
                cmbCustomer.Items.Add(new { Text = row["FullName"].ToString(), Value = row["CustomerID"] });
            }

            cmbCustomer.DisplayMember = "Text";
            cmbCustomer.ValueMember = "Value";
            cmbCustomer.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            cmbCustomer.SelectedIndexChanged += _UpdateBalance;
            cmbCurrency.SelectedIndexChanged += _UpdateBalance;
        }

        private void _UpdateBalance(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedIndex == -1 || cmbCurrency.SelectedIndex == -1)
            {
                lblCurrentBalance.Text = "";
                return;
            }

            try
            {
                dynamic item = cmbCustomer.SelectedItem;
                int customerID = item.Value;
                string currency = cmbCurrency.Text;

                // Use Calculated Balance from Ledger (Live) instead of Static Column
                decimal balance = clsCustomerLedger.GetBalance(customerID, currency);
                lblCurrentBalance.Text = $"الرصيد الحالي: {balance:N2} {currency}";
            }
            catch
            {
                lblCurrentBalance.Text = "";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedIndex == -1)
            {
                MessageBox.Show("الرجاء اختيار الحساب", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numAmount.Value <= 0)
            {
                MessageBox.Show("الرجاء إدخال مبلغ صالح أكبر من صفر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCurrency.SelectedIndex == -1)
            {
                MessageBox.Show("الرجاء اختيار العملة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerID = -1;
            try
            {
                dynamic item = cmbCustomer.SelectedItem;
                customerID = item.Value;
            }
            catch
            {
                MessageBox.Show("خطأ في تحديد الزبون", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal amount = numAmount.Value;
            string currency = cmbCurrency.Text;
            int? entryNumber = numEntryNumber.Value > 0 ? (int?)numEntryNumber.Value : null;
            bool isDebit = rbDebit.Checked;

            // حساب المدين والدائن والتغير في الرصيد الجديد
            decimal newDebit = isDebit ? amount : 0;
            decimal newCredit = isDebit ? 0 : amount;
            decimal newBalanceChange = isDebit ? amount : -amount;

            // 2. معالجة الحفظ حسب الوضع (إضافة جديد أو تعديل)
            if (_Mode == enMode.AddNew)
            {
                _Ledger = new clsCustomerLedger();
            }
            else // Mode == Update
            {
                // إلغاء أثر القيد القديم قبل تطبيق التعديل الجديد
                decimal oldBalanceChange = (_Ledger.Debit > 0) ? _Ledger.Debit : -_Ledger.Credit;
                clsCustomers.UpdateBalance(_Ledger.CustomerID, -oldBalanceChange, _Ledger.Currency);
            }

            // 3. تعبئة بيانات القيد
            _Ledger.CustomerID = customerID;
            _Ledger.TranDate = dtpDate.Value;
            _Ledger.EntryNumber = entryNumber;
            _Ledger.Debit = newDebit;
            _Ledger.Credit = newCredit;
            _Ledger.Notes = txtNotes.Text;
            _Ledger.SourceType = "Journal";
            _Ledger.Currency = currency;

            // 4. تنفيذ الحفظ وتحديث الرصيد
            if (_Ledger.Save())
            {
                // تطبيق التغير الجديد على رصيد الزبون
                clsCustomers.UpdateBalance(customerID, newBalanceChange, currency);

                MessageBox.Show("تم حفظ القيد بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (_Mode == enMode.AddNew)
                {
                    // إعادة ضبط الشاشة لإضافة قيد جديد
                    numAmount.Value = 0;
                    txtNotes.Clear();
                    numEntryNumber.Value = clsCustomerLedger.GetNextEntryNumber();
                }
                else
                {
                    this.Close();
                }

                // تحديث الرصيد الظاهر في الشاشة فوراً
                _UpdateBalance(sender, e);
            }
            else
            {
                MessageBox.Show("فشل حفظ القيد في قاعدة البيانات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
