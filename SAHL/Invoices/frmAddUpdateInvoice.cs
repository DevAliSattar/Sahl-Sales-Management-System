using System;
using System.Data;
using System.Windows.Forms;
using Business_Logic_Layer;
using System.Drawing;
using System.Drawing.Printing;

namespace SAHL.Invoices
{
    public partial class frmAddUpdateInvoice : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _InvoiceID = -1;
        private clsInvoices _Invoice;
        private clsInvoices.enInvoiceType _InvoiceType = clsInvoices.enInvoiceType.Sales;

        // Temporary table to hold items before saving
        private DataTable _dtInvoiceDetails;
        private DataTable _dtProducts; // جدول المنتجات المحلي للبحث

        public frmAddUpdateInvoice()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
            _InvoiceType = clsInvoices.enInvoiceType.Sales;
        }

        public frmAddUpdateInvoice(clsInvoices.enInvoiceType invoiceType)
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
            _InvoiceType = invoiceType;
        }

        public frmAddUpdateInvoice(int InvoiceID, clsInvoices.enInvoiceType invoiceType = clsInvoices.enInvoiceType.Sales)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _InvoiceID = InvoiceID;
            _InvoiceType = invoiceType;
        }

        private void frmAddUpdateInvoice_Load(object sender, EventArgs e)
        {
            _InitDetailsTable();
            _LoadCustomers();
            _LoadProducts();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = (_InvoiceType == clsInvoices.enInvoiceType.Sales) ? "اضافة فاتورة مبيعات" : "اضافة فاتورة مشتريات";
                _Invoice = new clsInvoices();
                _Invoice.InvoiceType = _InvoiceType;
                cmbStatus.SelectedIndex = 0; // Paid ?
                cmbCurrency.SelectedIndex = 0; // IQD Default

                // Show Next Invoice ID
                lblInvoiceID.Text = clsInvoices.GetNewInvoiceID().ToString();
                return;
            }

            _LoadInvoiceData();
            // Show Current Invoice ID
            lblInvoiceID.Text = _InvoiceID.ToString();

            // Wire Events for Balance
            this.cmbCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbCustomer_SelectedIndexChanged);
            this.cmbCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbCurrency_SelectedIndexChanged);

            btnPrint.Click += new EventHandler(btnPrint_Click);

            _UpdateBalance();
        }

        private void _InitDetailsTable()
        {
            _dtInvoiceDetails = new DataTable();
            _dtInvoiceDetails.Columns.Add("ProductID", typeof(int));
            _dtInvoiceDetails.Columns.Add("اسم المادة", typeof(string));
            _dtInvoiceDetails.Columns.Add("الكمية", typeof(int));
            _dtInvoiceDetails.Columns.Add("السعر", typeof(decimal));
            _dtInvoiceDetails.Columns.Add("الاجمالي", typeof(decimal));

            dgvItems.DataSource = _dtInvoiceDetails;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.Columns[0].Visible = false; // Hide ID

            // Weights
            dgvItems.Columns[1].FillWeight = 40; // Product Name
            dgvItems.Columns[2].FillWeight = 15; // Qty
            dgvItems.Columns[3].FillWeight = 15; // Price
            dgvItems.Columns[4].FillWeight = 15; // Total

            // Make Line Total ReadOnly
            dgvItems.Columns["الاجمالي"].ReadOnly = true;
            dgvItems.Columns["اسم المادة"].ReadOnly = true;
            dgvItems.Columns["السعر"].ReadOnly = true;

            // Add Delete Button Column
            DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
            btnDelete.HeaderText = "";
            btnDelete.Text = "حذف"; // Text on the button
            btnDelete.Name = "btnDelete";
            btnDelete.UseColumnTextForButtonValue = true;
            btnDelete.FillWeight = 10; // Small
            dgvItems.Columns.Add(btnDelete);

            // Wire Event
            dgvItems.CellContentClick += dgvItems_CellContentClick;

            // Wire Auto Calculation Event
            dgvItems.CellEndEdit += dgvItems_CellEndEdit;
        }

        private void dgvItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if Delete button was clicked
            if (e.RowIndex >= 0 && dgvItems.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                if (!dgvItems.Rows[e.RowIndex].IsNewRow)
                {
                    dgvItems.Rows.RemoveAt(e.RowIndex);
                    _CalculateTotal();
                }
            }
        }

        private void dgvItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Auto Calculate Line Total when Quantity or Price changes
            string colName = dgvItems.Columns[e.ColumnIndex].Name;

            if (colName == "الكمية" || colName == "السعر")
            {
                DataRow row = ((DataRowView)dgvItems.Rows[e.RowIndex].DataBoundItem).Row;
                int qty = 0;
                decimal price = 0;

                int.TryParse(row["الكمية"].ToString(), out qty);
                decimal.TryParse(row["السعر"].ToString(), out price);

                row["الاجمالي"] = qty * price;
                _CalculateTotal();
            }
        }

        private void _LoadCustomers()
        {
            // Use DataSource binding for robust ValueMember handling
            DataTable dt = clsCustomers.GetAllCustomers();
            cmbCustomer.DataSource = dt;
            cmbCustomer.DisplayMember = "FullName";
            cmbCustomer.ValueMember = "CustomerID";
            cmbCustomer.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbCustomer.SelectedIndex = -1;
        }

        private void _LoadProducts()
        {
            _dtProducts = clsProducts.GetAllProduct();

            cmbProduct.DataSource = _dtProducts;
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";
            cmbProduct.SelectedIndex = -1;

            // ربط حدث التصفية الديناميكية
            cmbProduct.TextUpdate -= cmbProduct_TextUpdate;
            cmbProduct.TextUpdate += cmbProduct_TextUpdate;
        }

        private void cmbProduct_TextUpdate(object sender, EventArgs e)
        {
            if (_dtProducts == null) return;

            // حفظ النص المكتوب ومكان الماوس
            string filterText = cmbProduct.Text;
            int selectionStart = cmbProduct.SelectionStart;

            // تعطيل الحدث مؤقتاً لمنع حدوث الـ Loop أو الاستثناء الداخلي
            cmbProduct.SelectedIndexChanged -= cmbProduct_SelectedIndexChanged;

            try
            {
                if (string.IsNullOrWhiteSpace(filterText))
                {
                    _dtProducts.DefaultView.RowFilter = string.Empty;
                }
                else
                {
                    // Escape للمحارف الخاصة في SQL لمنع أخطاء التنسيق
                    string safeText = filterText.Replace("'", "''")
                                               .Replace("[", "[[]")
                                               .Replace("%", "[%]")
                                               .Replace("*", "[*]");

                    _dtProducts.DefaultView.RowFilter = string.Format("ProductName LIKE '%{0}%'", safeText);
                }

                // استرجاع النص المكتوب لأن تغيير ה-DataView يمسح النص في بعض الأحيان
                cmbProduct.Text = filterText;
                cmbProduct.SelectionStart = selectionStart;
                cmbProduct.SelectionLength = 0;

                // إظهار القائمة فقط إذا كانت هناك نتائج
                if (_dtProducts.DefaultView.Count > 0)
                {
                    cmbProduct.DroppedDown = true;
                }
                else
                {
                    cmbProduct.DroppedDown = false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Filter Error: " + ex.Message);
            }
            finally
            {
                // إعادة تفعيل الحدث
                cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
                Cursor.Current = Cursors.Default;
            }
        }
        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex != -1 && cmbProduct.SelectedValue != null)
            {
                try
                {
                    if (cmbProduct.SelectedItem is DataRowView drv)
                    {
                        if (drv.Row.Table.Columns.Contains("SalePrice") && drv["SalePrice"] != DBNull.Value)
                        {
                            txtPrice.Text = drv["SalePrice"].ToString();
                        }
                    }
                }
                catch { }
            }
            else
            {
                txtPrice.Clear();
            }
        }

        private void _UpdateBalance()
        {
            try
            {
                int customerID = -1;
                if (cmbCustomer.SelectedValue != null)
                {
                    int.TryParse(cmbCustomer.SelectedValue.ToString(), out customerID);
                }

                string currency = cmbCurrency.Text;

                decimal balance = clsCustomers.GetBalance(customerID, currency);
            }
            catch
            {
                // Hello Enemy
            }
        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            _UpdateBalance();
        }

        private void _UpdateGridFormat()
        {
            string format = (cmbCurrency.Text == "IQD" || string.IsNullOrEmpty(cmbCurrency.Text)) ? "N0" : "N2";
            if (dgvItems.Columns.Contains("السعر"))
                dgvItems.Columns["السعر"].DefaultCellStyle.Format = format;
            if (dgvItems.Columns.Contains("الاجمالي"))
                dgvItems.Columns["الاجمالي"].DefaultCellStyle.Format = format;
        }

        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            _UpdateBalance();
            _UpdateGridFormat();
            _CalculateTotal(); // Re-display total with new format
        }

        private void _CalculateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in _dtInvoiceDetails.Rows)
            {
                total += Convert.ToDecimal(row["الاجمالي"]);
            }
            string format = (cmbCurrency.Text == "IQD" || string.IsNullOrEmpty(cmbCurrency.Text)) ? "N0" : "N2";
            lblTotalAmount.Text = total.ToString(format);
        }

        private void _LoadInvoiceData()
        {
            _Invoice = clsInvoices.Find(_InvoiceID);

            if (_Invoice == null)
            {
                MessageBox.Show("الفاتورة غير موجودة", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblTitle.Text = (_InvoiceType == clsInvoices.enInvoiceType.Sales) ? "تعديل فاتورة مبيعات" : "تعديل فاتورة مشتريات";

            // Set Customer
            if (cmbCustomer.Items.Count > 0)
            {
                cmbCustomer.SelectedValue = _Invoice.CustomerID;
            }

            dtpInvoiceDate.Value = _Invoice.InvoiceDate;
            cmbStatus.SelectedItem = _Invoice.Status;
            cmbCurrency.SelectedItem = _Invoice.Currency;

            // Format will be applied by cmbCurrency_SelectedIndexChanged or manually below
            string format = (_Invoice.Currency == "IQD") ? "N0" : "N2";
            lblTotalAmount.Text = _Invoice.TotalAmount.ToString(format);

            // Load Details
            DataTable dtDetails = clsInvoiceDetails.GetInvoiceDetails(_InvoiceID);
            foreach (DataRow row in dtDetails.Rows)
            {
                int productID = (int)row["ProductID"];
                clsProducts prod = clsProducts.Find(productID);
                string prodName = prod != null ? prod.ProductName : "Unknown";

                _dtInvoiceDetails.Rows.Add(
                    productID,
                    prodName,
                    row["Quantity"],
                    row["UnitPrice"],
                    row["Subtotal"]
                );
                txtPaidAmount.Text = Convert.ToDecimal(row["UnitPrice"]).ToString("0.##");
            }

            _UpdateGridFormat();
        }

        private void PrintInvoicePage(object sender, PrintPageEventArgs e)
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
            Font fontFooter = new Font("Segoe UI", 11, FontStyle.Bold);

            // 3. الألوان والأقلام
            Brush headerBrush = new SolidBrush(Color.OrangeRed);
            Brush textBlack = Brushes.Black;
            Brush textDarkBlue = new SolidBrush(Color.FromArgb(21, 67, 96));
            Brush brushGreen = new SolidBrush(Color.FromArgb(39, 174, 96));
            Brush brushRed = new SolidBrush(Color.FromArgb(192, 57, 43));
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

            // 5. جلب وتحديد عنوان الفاتورة
            string storeName = SAHL.Global.clsGlobal.CurrentUser?.StoreName;
            string invoiceTypeName = (_InvoiceType == clsInvoices.enInvoiceType.Sales) ? "فاتورة مبيعات" : "فاتورة مشتريات";

            if (string.IsNullOrEmpty(storeName))
                storeName = invoiceTypeName;

            // 6. رسم رأس الصفحة (Header Banner)
            RectangleF headerRect = new RectangleF(marginX, y, contentWidth, 65);
            g.FillRectangle(headerBrush, headerRect);

            g.DrawString(storeName, fontTitle, Brushes.White, new RectangleF(marginX, y + 8, contentWidth, 30), centerFormat);
            g.DrawString($"{invoiceTypeName} - Invoice", fontSubTitle, Brushes.White, new RectangleF(marginX, y + 38, contentWidth, 22), centerFormat);

            y += 75;

            // 7. رسم معلومات الفاتورة والعميل
            float infoRowHeight = 28;

            void DrawInfoRow(string label1, string val1, string label2, string val2)
            {
                float colWidth = contentWidth / 2;

                RectangleF rectLabel1 = new RectangleF(marginX + colWidth + 10, y, colWidth - 10, infoRowHeight);
                g.DrawString($"{label1} {val1}", fontSubTitle, textDarkBlue, rectLabel1, rightFormat);

                RectangleF rectLabel2 = new RectangleF(marginX + 10, y, colWidth - 10, infoRowHeight);
                g.DrawString($"{label2} {val2}", fontSubTitle, textDarkBlue, rectLabel2, rightFormat);

                y += infoRowHeight;
            }

            DrawInfoRow("رقم الفاتورة:", _Invoice.InvoiceID.ToString(), "التاريخ:", _Invoice.InvoiceDate.ToString("yyyy/MM/dd hh:mm tt"));
            DrawInfoRow("العميل / الحساب:", cmbCustomer.Text, "طريقة الدفع:", cmbStatus.Text);

            y += 10;
            g.DrawLine(thickPen, marginX, y, marginX + contentWidth, y);
            y += 15;

            // 8. أبعاد جدول المواد
            float colWidth1 = contentWidth * 0.40f; // اسم المادة
            float colWidth2 = contentWidth * 0.15f; // الكمية
            float colWidth3 = contentWidth * 0.20f; // السعر
            float colWidth4 = contentWidth * 0.25f; // الإجمالي

            float x1 = marginX + contentWidth - colWidth1;
            float x2 = x1 - colWidth2;
            float x3 = x2 - colWidth3;
            float x4 = marginX;

            // رسم هيدر الجدول
            float tableHeaderHeight = 30;
            g.FillRectangle(Brushes.WhiteSmoke, marginX, y, contentWidth, tableHeaderHeight);
            g.DrawRectangle(borderPen, marginX, y, contentWidth, tableHeaderHeight);

            g.DrawString("المادة", fontHeader, textDarkBlue, new RectangleF(x1 - 5, y, colWidth1, tableHeaderHeight), rightFormat);
            g.DrawString("الكمية", fontHeader, textDarkBlue, new RectangleF(x2, y, colWidth2, tableHeaderHeight), centerFormat);
            g.DrawString("السعر", fontHeader, textDarkBlue, new RectangleF(x3, y, colWidth3, tableHeaderHeight), centerFormat);
            g.DrawString("الاجمالي", fontHeader, textDarkBlue, new RectangleF(x4, y, colWidth4, tableHeaderHeight), centerFormat);

            y += tableHeaderHeight;

            // 9. طباعة صفوف المواد وحساب المجموع الكلي برمجياً
            string currencyText = cmbCurrency.Text;
            string format = (currencyText == "IQD" || string.IsNullOrEmpty(currencyText)) ? "N0" : "N2";
            float rowHeight = 26;
            decimal calculatedTotalAmount = 0;

            if (_dtInvoiceDetails != null)
            {
                foreach (DataRow row in _dtInvoiceDetails.Rows)
                {
                    string prodName = row["اسم المادة"].ToString();
                    string qty = Convert.ToDecimal(row["الكمية"]).ToString("N0");
                    decimal price = Convert.ToDecimal(row["السعر"]);
                    decimal subtotal = Convert.ToDecimal(row["الاجمالي"]);

                    calculatedTotalAmount += subtotal; // تجميع الإجمالي برمجياً بدلاً من lblTotalAmount

                    g.FillRectangle(Brushes.White, marginX, y, contentWidth, rowHeight);
                    g.DrawRectangle(borderPen, marginX, y, contentWidth, rowHeight);

                    g.DrawLine(borderPen, x1, y, x1, y + rowHeight);
                    g.DrawLine(borderPen, x2, y, x2, y + rowHeight);
                    g.DrawLine(borderPen, x3, y, x3, y + rowHeight);

                    g.DrawString(prodName, fontRows, textBlack, new RectangleF(x1 - 5, y, colWidth1 - 5, rowHeight), rightFormat);
                    g.DrawString(qty, fontRows, textBlack, new RectangleF(x2, y, colWidth2, rowHeight), centerFormat);
                    g.DrawString(price.ToString(format), fontRows, textBlack, new RectangleF(x3, y, colWidth3, rowHeight), centerFormat);
                    g.DrawString(subtotal.ToString(format), fontRows, textBlack, new RectangleF(x4, y, colWidth4, rowHeight), centerFormat);

                    y += rowHeight;
                }
            }

            y += 15;
            g.DrawLine(thickPen, marginX, y, marginX + contentWidth, y);
            y += 10;

            // 10. جلب المبلغ المدفوع والمتبقي بشكل آمن دون الاعتماد على _Invoice.PaidAmount
            decimal totalAmount = calculatedTotalAmount;
            decimal paidAmount = 0;

            // 1) محاولة قراءة المدفوع من حقل المدفوع في الشاشة إن وجد (مثل numPaidAmount أو txtPaidAmount)
            Control[] paidControls = this.Controls.Find("numPaidAmount", true);
            if (paidControls.Length == 0)
            {
                paidControls = this.Controls.Find("txtPaidAmount", true);
            }

            if (paidControls.Length > 0 && paidControls[0] is NumericUpDown numPaid)
            {
                paidAmount = numPaid.Value;
            }
            else if (paidControls.Length > 0 && paidControls[0] is TextBox txtPaid && decimal.TryParse(txtPaid.Text, out decimal parsedPaid))
            {
                paidAmount = parsedPaid;
            }
            else
            {
                // 2) في حال عدم وجود العنصر على الشاشة، يتم الاعتماد على طريقة الدفع في cmbStatus
                string paymentStatus = cmbStatus.Text.Trim();
                if (paymentStatus.Contains("نقداً") || paymentStatus.Contains("كاش") || paymentStatus.ToLower().Contains("cash"))
                {
                    paidAmount = totalAmount; // إذا كانت كاش يعتبر مدفوع بالكامل
                }
                else
                {
                    paidAmount = 0; // إذا كانت آجل يعتبر المدفوع 0
                }
            }

            decimal remainingAmount = totalAmount - paidAmount;

            // 11. عرض الحسابات والتذييل (المجموع، المدفوع، المتبقي)
            float footerColWidth = contentWidth / 3;
            float summaryBoxHeight = 35;

            RectangleF summaryRect = new RectangleF(marginX, y, contentWidth, summaryBoxHeight);
            g.FillRectangle(Brushes.WhiteSmoke, summaryRect);
            g.DrawRectangle(borderPen, marginX, y, contentWidth, summaryBoxHeight);

            // مجموع الفاتورة
            string strTotal = $"المجموع: {totalAmount.ToString(format)} {currencyText}";
            g.DrawString(strTotal, fontFooter, textDarkBlue, new RectangleF(marginX + (footerColWidth * 2), y + 5, footerColWidth - 10, summaryBoxHeight - 5), rightFormat);

            // المبلغ المسدد
            string strPaid = $"المسدد: {paidAmount.ToString(format)} {currencyText}";
            g.DrawString(strPaid, fontFooter, brushGreen, new RectangleF(marginX + footerColWidth, y + 5, footerColWidth - 10, summaryBoxHeight - 5), rightFormat);

            // المبلغ المتبقي
            string strRemaining = $"المتبقي: {remainingAmount.ToString(format)} {currencyText}";
            g.DrawString(strRemaining, fontFooter, remainingAmount > 0 ? brushRed : brushGreen, new RectangleF(marginX + 10, y + 5, footerColWidth - 10, summaryBoxHeight - 5), rightFormat);

            y += summaryBoxHeight + 25;

            // 12. قسم التواقيع السفلي
            int footerY = e.PageBounds.Height - 90;
            g.DrawLine(borderPen, marginX, footerY, marginX + contentWidth, footerY);
            footerY += 15;

            float sigWidth = contentWidth / 2;

            g.DrawString("توقيع المحاسب / تنظيم:", fontHeader, textBlack, new RectangleF(marginX + sigWidth, footerY, sigWidth, 25), rightFormat);
            g.DrawString("...................................", fontRows, Brushes.Gray, new RectangleF(marginX + sigWidth, footerY + 22, sigWidth, 25), rightFormat);

            g.DrawString("توقيع المستلم / العميل:", fontHeader, textBlack, new RectangleF(marginX, footerY, sigWidth, 25), rightFormat);
            g.DrawString("...................................", fontRows, Brushes.Gray, new RectangleF(marginX, footerY + 22, sigWidth, 25), rightFormat);
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null || string.IsNullOrWhiteSpace(txtQuantity.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("الرجاء اختيار اسم المادة, الكمية و السعر.");
                return;
            }

            int productID = -1;
            string productName = "";
            try
            {
                productID = Convert.ToInt32(cmbProduct.SelectedValue);
                productName = cmbProduct.Text;
            }
            catch
            {
                MessageBox.Show("خطا في اختيار المادة");
                return;
            }

            int qty = int.Parse(txtQuantity.Text);

            // Stock Validation - ONLY for Sales
            if (_InvoiceType == clsInvoices.enInvoiceType.Sales)
            {
                clsProducts prodCheck = clsProducts.Find(productID);
                if (prodCheck != null)
                {
                    int currentGridQty = 0;
                    foreach (DataRow row in _dtInvoiceDetails.Rows)
                    {
                        if ((int)row["ProductID"] == productID)
                        {
                            currentGridQty += (int)row["الكمية"];
                        }
                    }

                    if ((currentGridQty + qty) > prodCheck.QuantityInStock)
                    {
                        MessageBox.Show("الكمية الموجودة اقل من المطلوبة يرجى تعديل الكمية", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            decimal price = decimal.Parse(txtPrice.Text);
            decimal total = qty * price;

            _dtInvoiceDetails.Rows.Add(productID, productName, qty, price, total);
            _CalculateTotal();

            // Clear inputs
            txtQuantity.Clear();
            txtPrice.Clear();
            _dtProducts.DefaultView.RowFilter = string.Empty; // إعادة ضبط الفلتر
            cmbProduct.SelectedIndex = -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedIndex == -1 || cmbCustomer.SelectedValue == null)
            {
                MessageBox.Show("الرجاء اختيار زبون / مورد", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. التحقق من وجود مواد في الفاتورة
            if (_dtInvoiceDetails.Rows.Count == 0)
            {
                MessageBox.Show("لا يمكن حفظ فاتورة فارغة بدون مواد!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int custID = Convert.ToInt32(cmbCustomer.SelectedValue);
            string currency = cmbCurrency.Text.Trim();

            // 3. حساب المجموع الكلي وقيم المدين/الدائن حسب نوع الفاتورة وطريقة الدفع
            decimal total = decimal.Parse(lblTotalAmount.Text);
            decimal debitAmount = 0;  // مدين
            decimal creditAmount = 0; // دائن

            string statusText = cmbStatus.Text.Trim();

            if (_InvoiceType == clsInvoices.enInvoiceType.Sales)
            {
                // --- فاتورة مبيعات ---
                // الفاتورة تزيد من دين الزبون (Debit)
                debitAmount = total;

                if (statusText.Contains("كاش"))
                {
                    // كاش: الواصل (Credit) = المجموع الكلي
                    creditAmount = total;
                }
                else if (statusText.Contains("آجل") || statusText.Contains("اجل"))
                {
                    // آجل: قراءة المبلغ الجزئي المكتوب في txtPaidAmount
                    if (!string.IsNullOrWhiteSpace(txtPaidAmount.Text))
                    {
                        decimal.TryParse(
                            txtPaidAmount.Text.Trim(),
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out creditAmount
                        );
                    }

                    // حماية: التأكد من عدم إدخال مبلغ واصل أكبر من قيمة الفاتورة
                    if (creditAmount > total)
                    {
                        MessageBox.Show("المبلغ الواصل أكبر من إجمالي الفاتورة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            else // clsInvoices.enInvoiceType.Purchases
            {
                // --- فاتورة مشتريات ---
                // الفاتورة تقلل من دين العميل أو تنشئ حقاً له (Credit)
                creditAmount = total;

                if (statusText.Contains("كاش"))
                {
                    // كاش: المبلغ المدفوع له (Debit) = المجموع الكلي
                    debitAmount = total;
                }
                else if (statusText.Contains("آجل") || statusText.Contains("اجل"))
                {
                    // آجل: قراءة المبلغ المدفوع له جزئياً وتثبيته في الـ Debit
                    if (!string.IsNullOrWhiteSpace(txtPaidAmount.Text))
                    {
                        decimal.TryParse(
                            txtPaidAmount.Text.Trim(),
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out debitAmount
                        );
                    }

                    // حماية: التأكد من عدم إدخال مبلغ مدفوع أكبر من قيمة الفاتورة
                    if (debitAmount > total)
                    {
                        MessageBox.Show("المبلغ المدفوع أكبر من إجمالي الفاتورة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            // 4. تعبئة كائن الفاتورة الأساسي
            _Invoice.CustomerID = custID;
            _Invoice.InvoiceDate = dtpInvoiceDate.Value;
            _Invoice.Status = statusText;
            _Invoice.Currency = currency;
            _Invoice.TotalAmount = (_Invoice.Status == "راجع") ? 0 : total;

            try
            {
                // 5. في حالة التعديل: إرجاع الكميات القديمة للمخزون وحذف التفاصيل القديمة
                if (_Mode == enMode.Update)
                {
                    DataTable oldDetails = clsInvoiceDetails.GetInvoiceDetails(_Invoice.InvoiceID);
                    foreach (DataRow row in oldDetails.Rows)
                    {
                        int prodId = (int)row["ProductID"];
                        int oldQty = (int)row["Quantity"];
                        clsProducts prod = clsProducts.Find(prodId);

                        if (prod != null)
                        {
                            if (_InvoiceType == clsInvoices.enInvoiceType.Sales)
                                prod.QuantityInStock += oldQty;
                            else
                                prod.QuantityInStock -= oldQty;

                            prod.Save();
                        }
                    }

                    clsInvoiceDetails.DeleteDetailsByInvoiceID(_Invoice.InvoiceID);
                }

                // 6. حفظ الفاتورة الأساسية أولاً للحصول على InvoiceID
                if (_Invoice.Save())
                {
                    // 7. حفظ التفاصيل الجديدة وتحديث الكميات في المخزن
                    foreach (DataRow row in _dtInvoiceDetails.Rows)
                    {
                        clsInvoiceDetails detail = new clsInvoiceDetails();
                        detail.InvoiceID = _Invoice.InvoiceID;
                        detail.ProductID = (int)row["ProductID"];
                        detail.Quantity = (int)row["الكمية"];
                        detail.UnitPrice = (decimal)row["السعر"];
                        detail.Subtotal = (decimal)row["الاجمالي"];
                        detail.Save();

                        if (_Invoice.Status != "راجع")
                        {
                            clsProducts product = clsProducts.Find(detail.ProductID);
                            if (product != null)
                            {
                                if (_InvoiceType == clsInvoices.enInvoiceType.Sales)
                                    product.QuantityInStock -= detail.Quantity;
                                else
                                    product.QuantityInStock += detail.Quantity;

                                product.Save();
                            }
                        }
                    }

                    // 8. إعداد البيان ومزامنة القيد المحاسبي في CustomerLedger
                    string note = (_InvoiceType == clsInvoices.enInvoiceType.Sales) ? "فاتورة مبيعات #" : "فاتورة مشتريات #";

                    clsCustomerLedger.SyncInvoiceLedger(
                        _Invoice.InvoiceID,
                        custID,
                        dtpInvoiceDate.Value,
                        debitAmount,
                        creditAmount,
                        currency,
                        note + _Invoice.InvoiceID,
                        null,
                        null,
                        (byte)_InvoiceType
                    );

                    // 9. مزامنة رصيد الزبون
                    _SyncCustomerBalance(custID, currency);

                    MessageBox.Show("تم حفظ الفاتورة وتحديث الحساب بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("فشل حفظ الفاتورة الأساسية!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _SyncCustomerBalance(int customerID, string currency)
        {
            decimal actualBalance = clsCustomerLedger.GetBalance(customerID, currency);
            decimal storedBalance = clsCustomers.GetBalance(customerID, currency);
            decimal difference = actualBalance - storedBalance;

            if (difference != 0)
            {
                clsCustomers.UpdateBalance(customerID, difference, currency);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(PrintInvoicePage);
            PrintPreviewDialog ppd = new PrintPreviewDialog();
            ppd.Document = pd;
            ppd.WindowState = FormWindowState.Maximized;
            ppd.ShowDialog();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isCredit = (cmbStatus.SelectedIndex == 1);

            txtPaidAmount.Visible = isCredit;
            lblPaidAmount.Visible = isCredit;

            if (!isCredit)
            {
                txtPaidAmount.Clear();
            }
        }
    }
}