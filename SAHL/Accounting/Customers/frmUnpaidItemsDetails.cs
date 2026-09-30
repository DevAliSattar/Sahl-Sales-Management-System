using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Business_Logic_Layer;

namespace SAHL.Accounting.Customers
{
    public partial class frmUnpaidItemsDetails : Form
    {
        private readonly int _customerID;
        private readonly string _customerName;

        public frmUnpaidItemsDetails(int customerID, string customerName)
        {
            InitializeComponent();

            _customerID = customerID;
            _customerName = customerName;

            lblCustomerInfo.Text = $"الزبون: {_customerName}";

            this.Load += FrmUnpaidItemsDetails_Load;
            this.btnClose.Click += BtnClose_Click;
            this.btnPrint.Click += BtnPrint_Click;
        }

        private void FrmUnpaidItemsDetails_Load(object sender, EventArgs e)
        {
            _LoadUnpaidDetails();
        }

        private void _LoadUnpaidDetails()
        {
            try
            {
                DataTable dtItems = clsCustomerLedger.GetUnpaidItemsByCustomerID(_customerID);
                dgvUnpaidItems.DataSource = dtItems;

                FormatDataGridViewColumns();
                CalculateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل تفاصيل المواد غير المدفوعة: " + ex.Message,
                                "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridViewColumns()
        {
            dgvUnpaidItems.RightToLeft = RightToLeft.Yes;
            dgvUnpaidItems.Font = new Font("Segoe UI", 12F, FontStyle.Regular);

            // 1. تكبير وتبريز خط عمود "اسم المادة"
            if (dgvUnpaidItems.Columns.Contains("اسم المادة"))
            {
                dgvUnpaidItems.Columns["اسم المادة"].DefaultCellStyle.Font = new Font("Segoe UI", 12F);
                dgvUnpaidItems.Columns["اسم المادة"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dgvUnpaidItems.Columns["اسم المادة"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            // 2. ضبط وتنسيق عمود "السعر"
            if (dgvUnpaidItems.Columns.Contains("السعر"))
            {
                dgvUnpaidItems.Columns["السعر"].DefaultCellStyle.Format = "N2";
                dgvUnpaidItems.Columns["السعر"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // 3. ضبط وتنسيق عمود "المجموع"
            if (dgvUnpaidItems.Columns.Contains("المجموع"))
            {
                dgvUnpaidItems.Columns["المجموع"].DefaultCellStyle.Format = "N2";
                dgvUnpaidItems.Columns["المجموع"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // 4. ضبط باقي الأعمدة الرقمية
            foreach (string colName in new[] { "الكمية", "رقم الفاتورة", "اجمالي الفاتورة", "المسدد", "المتبقي" })
            {
                if (dgvUnpaidItems.Columns.Contains(colName))
                {
                    dgvUnpaidItems.Columns[colName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    if (colName != "الكمية" && colName != "رقم الفاتورة")
                    {
                        dgvUnpaidItems.Columns[colName].DefaultCellStyle.Format = "N2";
                    }
                }
            }

            // 5. تحسين شكل وتنسيق رؤوس الأعمدة (Header)
            dgvUnpaidItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvUnpaidItems.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvUnpaidItems.EnableHeadersVisualStyles = false;
        }

        private void CalculateTotals()
        {
            DataTable dt = dgvUnpaidItems.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                lblTotalInvoices.Text = "مجموع الفواتير: 0.00";
                lblTotalPaid.Text = "المسدد: 0.00";
                lblRemaining.Text = "المتبقي: 0.00";
                return;
            }

            decimal totalInvoicesSum = 0;
            decimal totalPaidSum = 0;

            HashSet<int> processedInvoices = new HashSet<int>();

            foreach (DataRow row in dt.Rows)
            {
                int invoiceID = 0;
                if (dt.Columns.Contains("رقم الفاتورة") && row["رقم الفاتورة"] != DBNull.Value)
                    invoiceID = Convert.ToInt32(row["رقم الفاتورة"]);
                else if (dt.Columns.Contains("InvoiceID") && row["InvoiceID"] != DBNull.Value)
                    invoiceID = Convert.ToInt32(row["InvoiceID"]);

                if (invoiceID > 0 && !processedInvoices.Contains(invoiceID))
                {
                    if (dt.Columns.Contains("اجمالي الفاتورة") && row["اجمالي الفاتورة"] != DBNull.Value)
                        totalInvoicesSum += Convert.ToDecimal(row["اجمالي الفاتورة"]);
                    else if (dt.Columns.Contains("إجمالي الفاتورة") && row["إجمالي الفاتورة"] != DBNull.Value)
                        totalInvoicesSum += Convert.ToDecimal(row["إجمالي الفاتورة"]);
                    else if (dt.Columns.Contains("TotalAmount") && row["TotalAmount"] != DBNull.Value)
                        totalInvoicesSum += Convert.ToDecimal(row["TotalAmount"]);

                    if (dt.Columns.Contains("المسدد") && row["المسدد"] != DBNull.Value)
                        totalPaidSum += Convert.ToDecimal(row["المسدد"]);
                    else if (dt.Columns.Contains("PaidAmount") && row["PaidAmount"] != DBNull.Value)
                        totalPaidSum += Convert.ToDecimal(row["PaidAmount"]);

                    processedInvoices.Add(invoiceID);
                }
            }

            decimal remainingSum = totalInvoicesSum - totalPaidSum;

            lblTotalInvoices.Text = $"مجموع الفواتير: {totalInvoicesSum:N2}";
            lblTotalPaid.Text = $"المسدد: {totalPaidSum:N2}";
            lblRemaining.Text = $"المتبقي: {remainingSum:N2}";
        }

        private void PrintInvoicePage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            Font fontTitle = new Font("Segoe UI", 15, FontStyle.Bold);
            Font fontSubTitle = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            Font fontHeader = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            Font fontRows = new Font("Segoe UI", 9f, FontStyle.Regular);
            Font fontFooter = new Font("Segoe UI", 10f, FontStyle.Bold);

            Brush brushBlack = Brushes.Black;
            Brush brushRed = new SolidBrush(Color.FromArgb(231, 76, 60));
            Brush brushGreen = new SolidBrush(Color.FromArgb(39, 174, 96));
            Pen pen = new Pen(Color.Gray, 1);

            float marginY = 40;
            float pageWidth = e.PageBounds.Width;
            float y = marginY;

            // --- تعديل تنسيقات النصوص لدعم العربية بشكل صحيح ---
            StringFormat centerFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.DirectionRightToLeft // ضبط الاتجاه للغة العربية
            };

            StringFormat rightFormat = new StringFormat
            {
                Alignment = StringAlignment.Near, // مع DirectionRightToLeft يصبح Near هو جهة اليمين
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };

            // توسيع عرض عمود "اسم المادة" قليلاً وتعديل باقي الأحجام لمنع الاقتطاع
            float colWidth1 = 60;  // رقم المادة
            float colWidth2 = 200; // اسم المادة (تم زيادة المساحة)
            float colWidth3 = 50;  // الكمية
            float colWidth4 = 75;  // السعر
            float colWidth5 = 85;  // المجموع
            float colWidth6 = 75;  // رقم الفاتورة
            float colWidth7 = 150; // تاريخ الفاتورة

            float totalTableWidth = colWidth1 + colWidth2 + colWidth3 + colWidth4 + colWidth5 + colWidth6 + colWidth7;
            float startX = (pageWidth - totalTableWidth) / 2;

            // رسم الهيدر العلوي
            RectangleF headerRect = new RectangleF(startX, y, totalTableWidth, 60);
            g.FillRectangle(brushRed, headerRect);

            g.DrawString("كشف المواد غير المدفوعة", fontTitle, Brushes.White, new RectangleF(startX, y + 5, totalTableWidth, 25), centerFormat);
            g.DrawString($"الزبون: {_customerName} ", fontSubTitle, Brushes.White, new RectangleF(startX, y + 32, totalTableWidth, 22), centerFormat);

            y += 70;

            // حساب إحداثيات بداية كل عمود من اليمين إلى اليسار
            float x1 = startX + totalTableWidth - colWidth1;
            float x2 = x1 - colWidth2;
            float x3 = x2 - colWidth3;
            float x4 = x3 - colWidth4;
            float x5 = x4 - colWidth5;
            float x6 = x5 - colWidth6;
            float x7 = x6 - colWidth7;

            g.DrawLine(pen, startX, y, startX + totalTableWidth, y);

            float headerHeight = 28;
            g.DrawString("رقم المادة", fontHeader, brushBlack, new RectangleF(x1, y, colWidth1, headerHeight), centerFormat);

            // استخدام rightFormat مع هامش بسيط لاسم المادة لطباعة الاسم كاملاً وواضحاً
            g.DrawString("اسم المادة", fontHeader, brushBlack, new RectangleF(x2, y, colWidth2, headerHeight), centerFormat);

            g.DrawString("الكمية", fontHeader, brushBlack, new RectangleF(x3, y, colWidth3, headerHeight), centerFormat);
            g.DrawString("السعر", fontHeader, brushBlack, new RectangleF(x4, y, colWidth4, headerHeight), centerFormat);
            g.DrawString("المجموع", fontHeader, brushBlack, new RectangleF(x5, y, colWidth5, headerHeight), centerFormat);
            g.DrawString("رقم الفاتورة", fontHeader, brushBlack, new RectangleF(x6, y, colWidth6, headerHeight), centerFormat);
            g.DrawString("تاريخ الفاتورة", fontHeader, brushBlack, new RectangleF(x7, y, colWidth7, headerHeight), centerFormat);

            y += headerHeight;
            g.DrawLine(pen, startX, y, startX + totalTableWidth, y);
            y += 4;

            decimal totalInvoicesSum = 0;
            decimal totalPaidSum = 0;
            HashSet<int> processedInvoices = new HashSet<int>();

            DataTable dtItems = dgvUnpaidItems.DataSource as DataTable;

            if (dtItems != null)
            {
                float rowHeight = 24;

                foreach (DataRow row in dtItems.Rows)
                {
                    string productID = dtItems.Columns.Contains("رقم المادة") ? row["رقم المادة"].ToString() : row["ProductID"].ToString();
                    string productName = dtItems.Columns.Contains("اسم المادة") ? row["اسم المادة"].ToString() : row["ProductName"].ToString();
                    decimal quantity = Convert.ToDecimal(dtItems.Columns.Contains("الكمية") ? row["الكمية"] : row["Quantity"]);

                    decimal price = 0;
                    if (dtItems.Columns.Contains("السعر")) price = Convert.ToDecimal(row["السعر"]);
                    else if (dtItems.Columns.Contains("UnitPrice")) price = Convert.ToDecimal(row["UnitPrice"]);

                    decimal rowSubTotal = dtItems.Columns.Contains("المجموع") ? Convert.ToDecimal(row["المجموع"]) : (quantity * price);

                    int invoiceID = Convert.ToInt32(dtItems.Columns.Contains("رقم الفاتورة") ? row["رقم الفاتورة"] : row["InvoiceID"]);

                    string invoiceDate = "";
                    if (dtItems.Columns.Contains("تاريخ الفاتورة") && row["تاريخ الفاتورة"] != DBNull.Value)
                        invoiceDate = Convert.ToDateTime(row["تاريخ الفاتورة"]).ToString("yyyy/MM/dd hh:mm tt");
                    else if (dtItems.Columns.Contains("InvoiceDate") && row["InvoiceDate"] != DBNull.Value)
                        invoiceDate = Convert.ToDateTime(row["InvoiceDate"]).ToString("yyyy/MM/dd hh:mm tt");

                    if (!processedInvoices.Contains(invoiceID))
                    {
                        if (dtItems.Columns.Contains("اجمالي الفاتورة") && row["اجمالي الفاتورة"] != DBNull.Value)
                            totalInvoicesSum += Convert.ToDecimal(row["اجمالي الفاتورة"]);
                        else if (dtItems.Columns.Contains("إجمالي الفاتورة") && row["إجمالي الفاتورة"] != DBNull.Value)
                            totalInvoicesSum += Convert.ToDecimal(row["إجمالي الفاتورة"]);
                        else if (dtItems.Columns.Contains("TotalAmount") && row["TotalAmount"] != DBNull.Value)
                            totalInvoicesSum += Convert.ToDecimal(row["TotalAmount"]);

                        if (dtItems.Columns.Contains("المسدد") && row["المسدد"] != DBNull.Value)
                            totalPaidSum += Convert.ToDecimal(row["المسدد"]);
                        else if (dtItems.Columns.Contains("PaidAmount") && row["PaidAmount"] != DBNull.Value)
                            totalPaidSum += Convert.ToDecimal(row["PaidAmount"]);

                        processedInvoices.Add(invoiceID);
                    }

                    // طباعة بيانات الصف
                    g.DrawString(productID, fontRows, brushBlack, new RectangleF(x1, y, colWidth1, rowHeight), centerFormat);

                    // استخدام rightFormat لاسم المادة لطباعته جهة اليمين داخل خليته بشكل صحيح ومقروء
                    g.DrawString(productName, fontRows, brushBlack, new RectangleF(x2, y, colWidth2 - 5, rowHeight), rightFormat);

                    g.DrawString(quantity.ToString("N0"), fontRows, brushBlack, new RectangleF(x3, y, colWidth3, rowHeight), centerFormat);
                    g.DrawString(price.ToString("N2"), fontRows, brushBlack, new RectangleF(x4, y, colWidth4, rowHeight), centerFormat);
                    g.DrawString(rowSubTotal.ToString("N2"), fontRows, brushBlack, new RectangleF(x5, y, colWidth5, rowHeight), centerFormat);
                    g.DrawString(invoiceID.ToString(), fontRows, brushBlack, new RectangleF(x6, y, colWidth6, rowHeight), centerFormat);
                    g.DrawString(invoiceDate, fontRows, brushBlack, new RectangleF(x7, y, colWidth7, rowHeight), centerFormat);

                    y += rowHeight;
                    g.DrawLine(Pens.LightGray, startX, y, startX + totalTableWidth, y);
                    y += 2;
                }
            }

            decimal remainingSum = totalInvoicesSum - totalPaidSum;

            y += 12;
            g.DrawLine(pen, startX, y, startX + totalTableWidth, y);
            y += 8;

            float footerColWidth = totalTableWidth / 3;

            string strTotal = $"مجموع الفواتير: {totalInvoicesSum:N2}";
            g.DrawString(strTotal, fontFooter, brushBlack, new RectangleF(startX + (footerColWidth * 2), y, footerColWidth, 25), rightFormat);

            string strPaid = $"المسدد: {totalPaidSum:N2}";
            g.DrawString(strPaid, fontFooter, brushGreen, new RectangleF(startX + footerColWidth, y, footerColWidth, 25), rightFormat);

            string strRemaining = $"المتبقي: {remainingSum:N2}";
            g.DrawString(strRemaining, fontFooter, brushRed, new RectangleF(startX, y, footerColWidth, 25), rightFormat);
        }


        private void BtnPrint_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(PrintInvoicePage);
            PrintPreviewDialog ppd = new PrintPreviewDialog();
            ppd.Document = pd;
            ppd.WindowState = FormWindowState.Maximized;
            ppd.ShowDialog();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}