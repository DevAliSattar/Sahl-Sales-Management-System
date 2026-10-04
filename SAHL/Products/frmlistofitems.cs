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
        }

        private void frmlistofitems_Load(object sender, EventArgs e)
        {
            _RefreshPeoplList();

            if (dgvProducts.Rows.Count > 0 || dgvProducts.Columns.Count > 0)
            {
                // 1. إخفاء جميع الأعمدة أولاً
                foreach (DataGridViewColumn col in dgvProducts.Columns)
                {
                    col.Visible = false;
                }

                // 2. إظهار وتنسيق العمود الأول (التسلسل)
                dgvProducts.Columns[0].Visible = true;
                dgvProducts.Columns[0].HeaderText = "التسلسل";
                dgvProducts.Columns[0].Width = 115;

                // 3. إظهار وتنسيق العمود الثاني (اسم المادة)
                dgvProducts.Columns[1].Visible = true;
                dgvProducts.Columns[1].HeaderText = "اسم المادة";
                dgvProducts.Columns[1].Width = 400;
              
            }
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

            // 7. أبعاد جدول المواد (التسلسل، اسم المادة)
            float colSeqWidth = contentWidth * 0.25f;  // التسلسل
            float colNameWidth = contentWidth * 0.75f; // اسم المادة

            float xSeq = marginX + contentWidth - colSeqWidth; // مكان عمود التسلسل (يمين)
            float xName = marginX;                            // مكان عمود اسم المادة (يسار)

            // رسم هيدر الجدول
            float tableHeaderHeight = 32;
            g.FillRectangle(Brushes.WhiteSmoke, marginX, y, contentWidth, tableHeaderHeight);
            g.DrawRectangle(borderPen, marginX, y, contentWidth, tableHeaderHeight);

            g.DrawString("التسلسل", fontHeader, textDarkBlue, new RectangleF(xSeq, y, colSeqWidth, tableHeaderHeight), centerFormat);
            g.DrawString("اسم المادة", fontHeader, textDarkBlue, new RectangleF(xName - 10, y, colNameWidth, tableHeaderHeight), rightFormat);

            y += tableHeaderHeight;

            // 8. طباعة صفوف المواد من _dtAllProducts أو DataGridView
            float rowHeight = 28;
            int seqCounter = 1;

            if (_dtAllProducts != null && _dtAllProducts.Rows.Count > 0)
            {
                foreach (DataRow row in _dtAllProducts.Rows)
                {
                    string seq = seqCounter.ToString();
                    string prodName = row[1] != null ? row[1].ToString() : ""; // استخدام العمود الثاني لاسم المادة

                    // خلفية الصف والإطار
                    g.FillRectangle(Brushes.White, marginX, y, contentWidth, rowHeight);
                    g.DrawRectangle(borderPen, marginX, y, contentWidth, rowHeight);

                    // خط فاصل بين العمودين
                    g.DrawLine(borderPen, xSeq, y, xSeq, y + rowHeight);

                    // كتابة البيانات
                    g.DrawString(seq, fontRows, textBlack, new RectangleF(xSeq, y, colSeqWidth, rowHeight), centerFormat);
                    g.DrawString(prodName, fontRows, textBlack, new RectangleF(xName - 10, y, colNameWidth - 10, rowHeight), rightFormat);

                    y += rowHeight;
                    seqCounter++;

                    // حماية من تجاوز نهاية الصفحة عند كثرة المواد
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
    }
}