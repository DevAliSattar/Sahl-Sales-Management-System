using System;
using System.Data;
using System.Windows.Forms;
using Business_Logic_Layer;
using System.Drawing;
using System.Drawing.Printing;

namespace SAHL.Accounting
{
    // 1. تعريف الكلاس المساعد لربط الاسم بالـ ID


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

            _UpdateBalance(sender, e);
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
            // 1. إعدادات الرسم والصفحة
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int margin = 40;
            int pageWidth = e.PageBounds.Width;
            int contentWidth = pageWidth - (2 * margin);
            int currentY = margin;

            // 2. الخطوط (Fonts)
            Font titleFont = new Font("Segoe UI", 18, FontStyle.Bold);
            Font subTitleFont = new Font("Segoe UI", 12, FontStyle.Bold);
            Font headerFont = new Font("Segoe UI", 11, FontStyle.Bold);
            Font contentFont = new Font("Segoe UI", 10.5f, FontStyle.Regular);
            Font boldContentFont = new Font("Segoe UI", 11f, FontStyle.Bold);

            // 3. الألوان والأقلام (تغيير لون الهيدر والشريط إلى OrangeRed)
            Brush headerBrush = new SolidBrush(Color.OrangeRed); // تم التغيير إلى OrangeRed
            Brush textBlack = Brushes.Black;
            Brush textDarkBlue = new SolidBrush(Color.FromArgb(21, 67, 96));
            Brush brushGreen = new SolidBrush(Color.FromArgb(39, 174, 96));
            Brush brushRed = new SolidBrush(Color.FromArgb(192, 57, 43));
            Pen borderPen = new Pen(Color.LightGray, 1);
            Pen thickPen = new Pen(Color.OrangeRed, 2); // تم التغيير ليطابق الهيدر

            // 4. تنسيق النصوص للغة العربية (RTL)
            StringFormat centerFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };

            StringFormat rightFormat = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };

            // 5. جلب البيانات من عناصر الشاشة
            string storeName = SAHL.Global.clsGlobal.CurrentUser?.StoreName;
            if (string.IsNullOrEmpty(storeName)) storeName = "سند قيد / محاسبة";

            string entryID = lblLedgerIDValue.Text;
            string entryNumber = numEntryNumber.Value.ToString();
            string customerName = cmbCustomer.Text;
            string date = dtpDate.Value.ToString("yyyy/MM/dd hh:mm tt");
            decimal entryAmount = numAmount.Value;
            string currency = cmbCurrency.Text;
            bool isDebit = rbDebit.Checked;
            string type = isDebit ? "مدين (صرف / عليه)" : "دائن (قبض / له)";
            string notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? "لا يوجد" : txtNotes.Text;

            // --- 1. استخراج CustomerID بواسطة CustomerItem بنفس طريقة كشف الحساب ---
            int customerID = -1;
            if (cmbCustomer.SelectedItem is CustomerItem selectedCustomer)
            {
                customerID = selectedCustomer.ID;
            }

            // --- 2. حساب الرصيد التراكمي للزبون بحسب العملة المحددة ---
            decimal currentBalance = 0;
            if (customerID > 0)
            {
                DataTable dtLedger = clsCustomerLedger.GetByCustomerID(customerID);
                if (dtLedger != null)
                {
                    foreach (DataRow row in dtLedger.Rows)
                    {
                        decimal debit = row["Debit"] != DBNull.Value ? Convert.ToDecimal(row["Debit"]) : 0;
                        decimal credit = row["Credit"] != DBNull.Value ? Convert.ToDecimal(row["Credit"]) : 0;
                        string rowCurrency = row["Currency"] != DBNull.Value ? row["Currency"].ToString() : "IQD";

                        if (string.Equals(rowCurrency, currency, StringComparison.OrdinalIgnoreCase) ||
                           (currency == "IQD" && string.IsNullOrEmpty(rowCurrency)))
                        {
                            currentBalance += (debit - credit);
                        }
                    }
                }
            }

            // --- 3. حساب الرصيد السابق والمتبقي ---
            decimal previousBalance = isDebit ? (currentBalance - entryAmount) : (currentBalance + entryAmount);
            decimal remainingBalance = currentBalance;

            // 6. رسم رأس الصفحة (Header Banner)
            RectangleF headerRect = new RectangleF(margin, currentY, contentWidth, 65);
            g.FillRectangle(headerBrush, headerRect);

            g.DrawString(storeName, titleFont, Brushes.White, new RectangleF(margin, currentY + 8, contentWidth, 30), centerFormat);
            g.DrawString("سند قيد محاسبي - Journal Entry", subTitleFont, Brushes.White, new RectangleF(margin, currentY + 38, contentWidth, 22), centerFormat);

            currentY += 75;

            // 7. رسم جدول تفاصيل السند
            float rowHeight = 32;
            float col1Width = contentWidth * 0.30f;
            float col2Width = contentWidth * 0.70f;

            float col1X = margin + col2Width;
            float col2X = margin;

            void DrawDataRow(string label, string value, Brush valueBrush = null, bool isBold = false)
            {
                if (valueBrush == null) valueBrush = textBlack;
                Font fontToUse = isBold ? boldContentFont : contentFont;

                g.FillRectangle(Brushes.WhiteSmoke, margin, currentY, contentWidth, rowHeight);
                g.DrawRectangle(borderPen, margin, currentY, contentWidth, rowHeight);
                g.DrawLine(borderPen, col1X, currentY, col1X, currentY + rowHeight);

                RectangleF rectLabel = new RectangleF(col1X, currentY, col1Width - 10, rowHeight);
                RectangleF rectValue = new RectangleF(col2X + 10, currentY, col2Width - 20, rowHeight);

                g.DrawString(label, headerFont, textDarkBlue, rectLabel, rightFormat);
                g.DrawString(value, fontToUse, valueBrush, rectValue, rightFormat);

                currentY += (int)rowHeight + 3;
            }

            // عرض بيانات السند الأساسية
            DrawDataRow("رقم السند المرجعي:", entryID);
            DrawDataRow("رقم القيد:", entryNumber);
            DrawDataRow("تاريخ العملية:", date);
            DrawDataRow("اسم الحساب / الزبون:", customerName, textBlack, true);
            DrawDataRow("نوع العملية:", type, isDebit ? brushRed : brushGreen, true);

            currentY += 5;
            g.DrawLine(thickPen, margin, currentY, margin + contentWidth, currentY);
            currentY += 10;

            // عرض المبالغ والحسابات
            DrawDataRow("المبلغ المسجل:", $"{entryAmount:N2} {currency}", textDarkBlue, true);
            DrawDataRow("الرصيد السابق:", $"{previousBalance:N2} {currency}");
            DrawDataRow("الرصيد المتبقي الحالي:", $"{remainingBalance:N2} {currency}", remainingBalance > 0 ? brushRed : brushGreen, true);

            currentY += 10;

            // 8. قسم الملاحظات
            g.DrawString("الملاحظات / البيان:", headerFont, textDarkBlue, new RectangleF(margin, currentY, contentWidth, 25), rightFormat);
            currentY += 28;

            RectangleF notesRect = new RectangleF(margin, currentY, contentWidth, 60);
            g.FillRectangle(Brushes.WhiteSmoke, notesRect);
            g.DrawRectangle(borderPen, margin, currentY, contentWidth, 60);

            RectangleF notesTextRect = new RectangleF(margin + 10, currentY + 5, contentWidth - 20, 50);
            g.DrawString(notes, contentFont, textBlack, notesTextRect, rightFormat);

            currentY += 75;

            // 9. التواقيع والتذييل
            int footerY = e.PageBounds.Height - 100;
            g.DrawLine(borderPen, margin, footerY, margin + contentWidth, footerY);
            footerY += 15;

            float sigWidth = contentWidth / 2;

            g.DrawString("توقيع المحاسب / الأمين:", headerFont, textBlack, new RectangleF(margin + sigWidth, footerY, sigWidth, 25), rightFormat);
            g.DrawString("...................................", contentFont, Brushes.Gray, new RectangleF(margin + sigWidth, footerY + 25, sigWidth, 25), rightFormat);

            g.DrawString("توقيع المستلم / العميل:", headerFont, textBlack, new RectangleF(margin, footerY, sigWidth, 25), rightFormat);
            g.DrawString("...................................", contentFont, Brushes.Gray, new RectangleF(margin, footerY + 25, sigWidth, 25), rightFormat);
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

            // البحث عن الزبون المحدد باستخدام CustomerItem
            foreach (var item in cmbCustomer.Items)
            {
                if (item is CustomerItem cust && cust.ID == _Ledger.CustomerID)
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
            cmbCustomer.Items.Clear();

            // تعبئة ComboBox باستخدام CustomerItem
            DataTable dt = clsCustomers.GetAllCustomers();
            foreach (DataRow row in dt.Rows)
            {
                cmbCustomer.Items.Add(new CustomerItem
                {
                    Name = row["FullName"].ToString(),
                    ID = Convert.ToInt32(row["CustomerID"])
                });
            }

            cmbCustomer.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            cmbCustomer.SelectedIndexChanged += _UpdateBalance;
            cmbCurrency.SelectedIndexChanged += _UpdateBalance;
        }

        private void _UpdateBalance(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedItem is CustomerItem selectedCustomer && cmbCurrency.SelectedIndex != -1)
            {
                int customerID = selectedCustomer.ID;
                string currency = cmbCurrency.Text;

                decimal balance = clsCustomerLedger.GetBalance(customerID, currency);
                lblCurrentBalance.Text = $"الرصيد الحالي: {balance:N2} {currency}";
            }
            else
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
            if (!(cmbCustomer.SelectedItem is CustomerItem selectedCustomer))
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

            int customerID = selectedCustomer.ID;
            decimal amount = numAmount.Value;
            string currency = cmbCurrency.Text;
            int? entryNumber = numEntryNumber.Value > 0 ? (int?)numEntryNumber.Value : null;
            bool isDebit = rbDebit.Checked;

            decimal newDebit = isDebit ? amount : 0;
            decimal newCredit = isDebit ? 0 : amount;
            decimal newBalanceChange = isDebit ? amount : -amount;

            if (_Mode == enMode.AddNew)
            {
                _Ledger = new clsCustomerLedger();
            }
            else
            {
                decimal oldBalanceChange = (_Ledger.Debit > 0) ? _Ledger.Debit : -_Ledger.Credit;
                clsCustomers.UpdateBalance(_Ledger.CustomerID, -oldBalanceChange, _Ledger.Currency);
            }

            _Ledger.CustomerID = customerID;
            _Ledger.TranDate = dtpDate.Value;
            _Ledger.EntryNumber = entryNumber;
            _Ledger.Debit = newDebit;
            _Ledger.Credit = newCredit;
            _Ledger.Notes = txtNotes.Text;
            _Ledger.SourceType = "Journal";
            _Ledger.Currency = currency;

            if (_Ledger.Save())
            {
                clsCustomers.UpdateBalance(customerID, newBalanceChange, currency);

                MessageBox.Show("تم حفظ القيد بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (_Mode == enMode.AddNew)
                {
                    numAmount.Value = 0;
                    txtNotes.Clear();
                    numEntryNumber.Value = clsCustomerLedger.GetNextEntryNumber();
                }
                else
                {
                    this.Close();
                }

                _UpdateBalance(sender, e);
            }
            else
            {
                MessageBox.Show("فشل حفظ القيد في قاعدة البيانات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public class CustomerItem
        {
            public string Name { get; set; }
            public int ID { get; set; }
            public override string ToString() { return Name; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew || _LedgerID <= 0)
            {
                MessageBox.Show("لا يمكن حذف قيد جديد لم يتم حفظه بعد.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. إظهار رسالة تأكيد للمستخدم قبل الحذف
            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من رغبتك في حذف هذا القيد؟ سيتم إلغاء تأثيره المالي وتعديل رصيد العميل تلقائياً.",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 3. استدعاء دالة الحذف من كلاس Business Layer
                if (clsCustomerLedger.DeleteCustomerLedger(_LedgerID))
                {
                    MessageBox.Show("تم حذف القيد وتعديل الرصيد بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // أغلق الفرم بعد الحذف للرجوع للشاشة السابقة
                    this.Close();
                }
                else
                {
                    MessageBox.Show("حدث خطأ أثناء محاولة حذف القيد من قاعدة البيانات.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}