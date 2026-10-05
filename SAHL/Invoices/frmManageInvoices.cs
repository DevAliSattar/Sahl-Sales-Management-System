using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Business_Logic_Layer;
namespace SAHL.Invoices
{
    public partial class frmManageInvoices : Form
    {
        private static DataTable _dtAllInvoices;
        private clsInvoices.enInvoiceType _InvoiceType = clsInvoices.enInvoiceType.Sales;

        public frmManageInvoices()
        {
            InitializeComponent();
            _InvoiceType = clsInvoices.enInvoiceType.Sales;
        }

        public frmManageInvoices(clsInvoices.enInvoiceType invoiceType)
        {
            InitializeComponent();
            _InvoiceType = invoiceType;
        }

        private void frmManageInvoices_Load(object sender, EventArgs e)
        {
            this.Text = (_InvoiceType == clsInvoices.enInvoiceType.Sales) ? "إدارة المبيعات" : "إدارة المشتريات";
            lblTitle.Text = (_InvoiceType == clsInvoices.enInvoiceType.Sales) ? " المبيعات" : "المشتريات";
            dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.CellDoubleClick += dgvInvoices_CellDoubleClick;
            _RefreshInvoicesList();
        }

        private void dgvInvoices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (dgvInvoices.CurrentRow != null)
                {
                    int InvoiceID = (int)dgvInvoices.CurrentRow.Cells[0].Value;
                    frmAddUpdateInvoice frm = new frmAddUpdateInvoice(InvoiceID, _InvoiceType);
                    frm.ShowDialog();
                    _RefreshInvoicesList();
                }
            }
        }



        private void btnAddInvoice_Click(object sender, EventArgs e)
        {
            frmAddUpdateInvoice frm = new frmAddUpdateInvoice(_InvoiceType);
            frm.ShowDialog();
            _RefreshInvoicesList();
        }

        private void _RefreshInvoicesList()
        {
            _dtAllInvoices = clsInvoices.GetAllInvoices((byte)_InvoiceType);
            dgvInvoices.DataSource = _dtAllInvoices;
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
            if (dgvInvoices.Columns.Contains("InvoiceType")) // أو "invoice type" حسب اسم العمود في الداتا سورس
            {
                dgvInvoices.Columns["InvoiceType"].Visible = false;
            }
            if (dgvInvoices.Rows.Count > 0)
            {
                dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dgvInvoices.Columns[0].HeaderText = "رقم الفاتورة";
                dgvInvoices.Columns[1].HeaderText = "اسم الحساب";
                dgvInvoices.Columns[2].HeaderText = "التاريخ";
                dgvInvoices.Columns[3].HeaderText = "الإجمالي";
                dgvInvoices.Columns[4].HeaderText = "الحالة";
            }

            if (dgvInvoices.Columns.Count > 5)
            {
                dgvInvoices.Columns[5].HeaderText = "العملة";
                dgvInvoices.Columns[5].Width = 80;
            }


        }



        private void addNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateInvoice frm = new frmAddUpdateInvoice(_InvoiceType);
            frm.ShowDialog();
            _RefreshInvoicesList();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.CurrentRow != null)
            {
                int InvoiceID = (int)dgvInvoices.CurrentRow.Cells[0].Value;
                frmAddUpdateInvoice frm = new frmAddUpdateInvoice(InvoiceID, _InvoiceType);
                frm.ShowDialog();
                _RefreshInvoicesList();
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.CurrentRow != null)
            {
                int InvoiceID = (int)dgvInvoices.CurrentRow.Cells[0].Value;
                frmAddUpdateInvoice frm = new frmAddUpdateInvoice(InvoiceID, _InvoiceType);
                frm.ShowDialog();
                _RefreshInvoicesList();
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.CurrentRow != null)
            {
                int invoiceID = (int)dgvInvoices.CurrentRow.Cells[0].Value;

                if (MessageBox.Show("Are you sure you want to delete this Invoice [" + invoiceID + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    // Return Quantities to Stock (Depends on Type)
                    DataTable dtDetails = clsInvoiceDetails.GetInvoiceDetails(invoiceID);
                    foreach (DataRow row in dtDetails.Rows)
                    {
                        int productID = Convert.ToInt32(row["ProductID"]);
                        int quantity = Convert.ToInt32(row["Quantity"]);

                        clsProducts product = clsProducts.Find(productID);
                        if (product != null)
                        {
                            if (_InvoiceType == clsInvoices.enInvoiceType.Sales)
                                product.QuantityInStock += quantity;
                            else
                                product.QuantityInStock -= quantity;
                                
                            product.Save();
                        }
                    }

                    if (clsInvoices.DeleteInvoice(invoiceID))
                    {
                        MessageBox.Show("Invoice Deleted Successfully.");
                        _RefreshInvoicesList();
                    }
                    else
                        MessageBox.Show("Invoice is not deleted.");
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
