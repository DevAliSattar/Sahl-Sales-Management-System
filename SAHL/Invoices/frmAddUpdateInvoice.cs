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
            }
            _UpdateGridFormat();
        }

        private void PrintInvoicePage(object sender, PrintPageEventArgs e)
        {
            // Setup
            Graphics g = e.Graphics;
            Font fontHeader = new Font("Arial", 20, FontStyle.Bold);
            Font fontSubHeader = new Font("Arial", 14, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 12);
            Brush brush = Brushes.Black;
            Pen pen = new Pen(Color.Black, 1);

            float marginX = 50;
            float marginY = 50;
            float pageWidth = e.PageBounds.Width;
            float contentWidth = pageWidth - (2 * marginX);
            float y = marginY;

            // Header
            string title = SAHL.Global.clsGlobal.CurrentUser.StoreName;
            if (string.IsNullOrEmpty(title))
                title = (_InvoiceType == clsInvoices.enInvoiceType.Sales) ? "فاتورة مبيعات" : "فاتورة مشتريات";

            SizeF titleSize = g.MeasureString(title, fontHeader);
            g.DrawString(title, fontHeader, brush, (pageWidth - titleSize.Width) / 2, y);
            y += 40;

            // Invoice Info
            StringFormat rightAlign = new StringFormat();
            rightAlign.FormatFlags = StringFormatFlags.DirectionRightToLeft;

            g.DrawString("رقم الفاتورة: " + _Invoice.InvoiceID.ToString(), fontSubHeader, brush, pageWidth - marginX, y, rightAlign);
            g.DrawString("التاريخ: " + _Invoice.InvoiceDate.ToShortDateString(), fontSubHeader, brush, marginX + 200, y, rightAlign);
            y += 30;

            g.DrawString("العميل: " + cmbCustomer.Text, fontSubHeader, brush, pageWidth - marginX, y, rightAlign);
            g.DrawString("طريقة الدفع: " + cmbStatus.Text, fontSubHeader, brush, marginX + 200, y, rightAlign);
            y += 40;

            // Table Header
            float col1X = pageWidth - marginX - 250; // Product Name (Wide)
            float col2X = col1X - 100; // Qty
            float col3X = col2X - 100; // Price
            float col4X = col3X - 150; // Total

            // Draw Header Line
            g.DrawLine(pen, marginX, y, pageWidth - marginX, y);
            y += 5;

            g.DrawString("المادة", fontSubHeader, brush, pageWidth - marginX, y, rightAlign);
            g.DrawString("الكمية", fontSubHeader, brush, col1X, y, rightAlign);
            g.DrawString("السعر", fontSubHeader, brush, col2X, y, rightAlign);
            g.DrawString("الاجمالي", fontSubHeader, brush, col3X, y, rightAlign);

            y += 30;
            g.DrawLine(pen, marginX, y, pageWidth - marginX, y);
            y += 10;

            string format = (cmbCurrency.Text == "IQD" || string.IsNullOrEmpty(cmbCurrency.Text)) ? "N0" : "N2";

            // Table Rows
            foreach (DataRow row in _dtInvoiceDetails.Rows)
            {
                string prodName = row["اسم المادة"].ToString();
                string qty = row["الكمية"].ToString();
                decimal price = Convert.ToDecimal(row["السعر"]);
                decimal subtotal = Convert.ToDecimal(row["الاجمالي"]);

                g.DrawString(prodName, fontNormal, brush, pageWidth - marginX, y, rightAlign);
                g.DrawString(qty, fontNormal, brush, col1X, y, rightAlign);
                g.DrawString(price.ToString(format), fontNormal, brush, col2X, y, rightAlign);
                g.DrawString(subtotal.ToString(format), fontNormal, brush, col3X, y, rightAlign);

                y += 25;
            }

            // Footer
            y += 20;
            g.DrawLine(pen, marginX, y, pageWidth - marginX, y);
            y += 10;

            string totalStr = "المجموع الكلي: " + lblTotalAmount.Text + " " + cmbCurrency.Text;
            g.DrawString(totalStr, fontHeader, brush, pageWidth - marginX, y, rightAlign);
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