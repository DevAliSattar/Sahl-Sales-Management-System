using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business_Logic_Layer;

namespace SAHL.Products
{
    public partial class frmlistofitems : Form
    {
        private DataTable _dtAllProducts;

        public frmlistofitems()
        {
            InitializeComponent();
        }

        private void _RefreshPeoplList()
        {
            _dtAllProducts = clsProducts.GetAllProduct();
            dgvProducts.DataSource = _dtAllProducts;

            // تطبيق رؤية الأعمدة والتنسيق بعد جلب البيانات
            _UpdateColumnsVisibility();
        }

        private void _UpdateColumnsVisibility()
        {
            // تفعيل الألوان المتناوبة
            dgvProducts.RowsDefaultCellStyle.BackColor = Color.White;
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240); // لون الرمادي الفاتح للأسطر الزوجية

            // تحسين مظهر التحديد (Color Selection)
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.White;

            // تحسين شكل الخطوط والأعمدة (اختياري)
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.GridColor = Color.Gainsboro;
            dgvProducts.EnableHeadersVisualStyles = false;
            if (dgvProducts.Rows.Count > 0 || dgvProducts.Columns.Count > 0)
            {
                // 1. إخفاء جميع الأعمدة أولاً
                foreach (DataGridViewColumn col in dgvProducts.Columns)
                {
                    col.Visible = false;
                }

                // 2. إظهار العمود الأول (التسلسل)
                dgvProducts.Columns[0].Visible = true;
                dgvProducts.Columns[0].HeaderText = "التسلسل";
                dgvProducts.Columns[0].Width = 115;

                // 3. إظهار العمود الثاني (اسم المادة)
                dgvProducts.Columns[1].Visible = true;
                dgvProducts.Columns[1].HeaderText = "اسم المادة";

                // تعديل عرض اسم المادة ديناميكياً ليمكّن الجدول من استغلال المساحة
                dgvProducts.Columns[1].Width = chkShowPrice.Checked ? 350 : 550;

                // 4. التحكم برؤية عمود "سعر البيع" (العمود الخامس Index 4) بناءً على الـ CheckBox
                bool showPrice = chkShowPrice.Checked;

                dgvProducts.Columns[4].Visible = showPrice;
                if (showPrice)
                {
                    dgvProducts.Columns[4].HeaderText = "سعر البيع";
                    dgvProducts.Columns[4].Width = 180;
                    dgvProducts.Columns[4].DefaultCellStyle.Format = "N0";
                }
            }
        }

        private void frmlistofitems_Load(object sender, EventArgs e)
        {
            _RefreshPeoplList();
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void PrintItemsListPage(object sender, PrintPageEventArgs e)
        {
            // 1. إعدادات الرسم والصفحة
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            float marginX = 40;
            float marginY = 40;
            float pageWidth = e.PageBounds.Width;
            float contentWidth = pageWidth - (2 * marginX);
            float y = marginY;

            // 2. الخطوط (Fonts)
            Font fontTitle = new Font("Segoe UI", 16, FontStyle.Bold);
            Font fontSubTitle = new Font("Segoe UI", 11, FontStyle.Bold);
            Font fontHeader = new Font("Segoe UI", 10, FontStyle.Bold);
            Font fontRows = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // 3. الألوان والأقلام
            Brush headerBrush = new SolidBrush(Color.OrangeRed);
            Brush textBlack = Brushes.Black;
            Brush textDarkBlue = new SolidBrush(Color.FromArgb(21, 67, 96));
            Pen borderPen = new Pen(Color.LightGray, 1);
            Pen thickPen = new Pen(Color.OrangeRed, 2);

            // 4. تنسيقات النصوص (RTL)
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

            // 5. جلب وتحديد العنوان
            string storeName = SAHL.Global.clsGlobal.CurrentUser?.StoreName;
            if (string.IsNullOrEmpty(storeName))
                storeName = "قائمة المواد";

            // 6. رسم رأس الصفحة (Header Banner)
            RectangleF headerRect = new RectangleF(marginX, y, contentWidth, 65);
            g.FillRectangle(headerBrush, headerRect);

            g.DrawString(storeName, fontTitle, Brushes.White, new RectangleF(marginX, y + 8, contentWidth, 30), centerFormat);
            g.DrawString("قائمة المواد - Products List", fontSubTitle, Brushes.White, new RectangleF(marginX, y + 38, contentWidth, 22), centerFormat);

            y += 80;

            // 7. التحقق من حالة الـ CheckBox وتحديد أبعاد الأعمدة ديناميكياً
            bool showPrice = chkShowPrice.Checked; // اسم الـ CheckBox الخاص بك

            float colSeqWidth, colNameWidth, colPriceWidth = 0;
            float xSeq, xName, xPrice = 0;

            if (showPrice)
            {
                // 3 أعمدة (التسلسل، اسم المادة، السعر)
                colSeqWidth = contentWidth * 0.15f;  // التسلسل (15%)
                colNameWidth = contentWidth * 0.55f; // اسم المادة (55%)
                colPriceWidth = contentWidth * 0.30f; // السعر (30%)

                xSeq = marginX + contentWidth - colSeqWidth;
                xName = xSeq - colNameWidth;
                xPrice = marginX;
            }
            else
            {
                // عمودين فقط (التسلسل، اسم المادة)
                colSeqWidth = contentWidth * 0.25f;  // التسلسل (25%)
                colNameWidth = contentWidth * 0.75f; // اسم المادة (75%)

                xSeq = marginX + contentWidth - colSeqWidth;
                xName = marginX;
            }

            // 8. رسم هيدر الجدول
            float tableHeaderHeight = 32;
            g.FillRectangle(Brushes.WhiteSmoke, marginX, y, contentWidth, tableHeaderHeight);
            g.DrawRectangle(borderPen, marginX, y, contentWidth, tableHeaderHeight);

            // كتابة العناوين ورسم خطوط الفواصل في الهيدر
            g.DrawString("التسلسل", fontHeader, textDarkBlue, new RectangleF(xSeq, y, colSeqWidth, tableHeaderHeight), centerFormat);
            g.DrawString("اسم المادة", fontHeader, textDarkBlue, new RectangleF(xName - 10, y, colNameWidth, tableHeaderHeight), rightFormat);

            if (showPrice)
            {
                g.DrawLine(borderPen, xSeq, y, xSeq, y + tableHeaderHeight);
                g.DrawLine(borderPen, xName, y, xName, y + tableHeaderHeight);
                g.DrawString("سعر البيع", fontHeader, textDarkBlue, new RectangleF(xPrice, y, colPriceWidth, tableHeaderHeight), centerFormat);
            }
            else
            {
                g.DrawLine(borderPen, xSeq, y, xSeq, y + tableHeaderHeight);
            }

            y += tableHeaderHeight;

            // 9. طباعة صفوف المواد
            float rowHeight = 28;
            int seqCounter = 1;

            if (_dtAllProducts != null && _dtAllProducts.Rows.Count > 0)
            {
                foreach (DataRow row in _dtAllProducts.Rows)
                {
                    string seq = seqCounter.ToString();
                    string prodName = row[1] != null ? row[1].ToString() : ""; // اسم المادة

                    // خلفية الصف والإطار
                    g.FillRectangle(Brushes.White, marginX, y, contentWidth, rowHeight);
                    g.DrawRectangle(borderPen, marginX, y, contentWidth, rowHeight);

                    // كتابة التسلسل واسم المادة
                    g.DrawString(seq, fontRows, textBlack, new RectangleF(xSeq, y, colSeqWidth, rowHeight), centerFormat);
                    g.DrawString(prodName, fontRows, textBlack, new RectangleF(xName - 10, y, colNameWidth - 10, rowHeight), rightFormat);
                    g.DrawLine(borderPen, xSeq, y, xSeq, y + rowHeight);

                    // إظهار وتنسيق السعر إذا كان الـ CheckBox مفعلاً
                    if (showPrice)
                    {
                        g.DrawLine(borderPen, xName, y, xName, y + rowHeight);

                        decimal price = 0;
                        if (row[4] != DBNull.Value && row[4] != null)
                        {
                            price = Convert.ToDecimal(row[4]); // العمود الخامس لسعر البيع
                        }

                        g.DrawString(price.ToString("N0"), fontRows, textBlack, new RectangleF(xPrice, y, colPriceWidth, rowHeight), centerFormat);
                    }

                    y += rowHeight;
                    seqCounter++;

                    // الانتقال لصفحة جديدة عند الامتلاء
                    if (y > e.PageBounds.Height - 60)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                }
            }

            y += 10;
            g.DrawLine(thickPen, marginX, y, marginX + contentWidth, y);
        }
        
        private void btnprint_Click(object sender, EventArgs e)
        {
            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += new PrintPageEventHandler(PrintItemsListPage);

            PrintPreviewDialog previewDialog = new PrintPreviewDialog();
            previewDialog.Document = printDoc;
            previewDialog.ShowDialog();
        }

        private void chkShowPrice_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateColumnsVisibility();
        }
    }
}