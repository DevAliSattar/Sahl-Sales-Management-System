using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business_Logic_Layer;

namespace SAHL.Products
{
    public partial class frmShowProducts : Form
    {
        private DataTable _dtAllProducts;

        public frmShowProducts()
        {
            InitializeComponent();
        }
        private void _RefreshPeoplList()
        {
            _dtAllProducts = clsProducts.GetAllProduct();
            dgvProducts.DataSource = _dtAllProducts;
            lblCounts.Text = _dtAllProducts.Rows.Count.ToString();
        }

        private void frmShowProducts_Load(object sender, EventArgs e)
        {
            _RefreshPeoplList();
            
            txtFilter.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtFilter.AutoCompleteSource = AutoCompleteSource.CustomSource;
            dgvProducts.RowsDefaultCellStyle.BackColor = Color.White;
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240); // لون الرمادي الفاتح للأسطر الزوجية

            // تحسين مظهر التحديد (Color Selection)
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.White;

            // تحسين شكل الخطوط والأعمدة (اختياري)
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.GridColor = Color.Gainsboro;
            dgvProducts.EnableHeadersVisualStyles = false;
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

            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();
            foreach (DataRow row in _dtAllProducts.Rows)
            {
                coll.Add(row["ProductName"].ToString());
            }
            txtFilter.AutoCompleteCustomSource = coll;

            cbFilterBy.SelectedIndex = 0;
            lblCounts.Text = dgvProducts.Rows.Count.ToString();
            if (dgvProducts.Rows.Count > 0)
            {

                dgvProducts.Columns[0].HeaderText = "التسلسل";
                dgvProducts.Columns[0].Width = 115;

                dgvProducts.Columns[1].HeaderText = "اسم المادة";
                dgvProducts.Columns[1].Width = 400;


                dgvProducts.Columns[2].HeaderText = "كمية المادة";
                dgvProducts.Columns[2].Width = 200;


                dgvProducts.Columns[3].HeaderText = "سعر الشراء";
                dgvProducts.Columns[3].Width = 200;
                dgvProducts.Columns[3].DefaultCellStyle.Format = "N0";

                dgvProducts.Columns[4].HeaderText = "سعر البيع";
                dgvProducts.Columns[4].Width = 200;
                dgvProducts.Columns[4].DefaultCellStyle.Format = "N0";

                dgvProducts.Columns[5].HeaderText = "القسم";
                dgvProducts.Columns[5].Width = 200;


                dgvProducts.Columns[6].HeaderText = "وصف المادة";
                dgvProducts.Columns[6].Width = 400;


            }

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if (_dtAllProducts == null) return;

            string filterText = txtFilter.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(filterText))
            {
                _dtAllProducts.DefaultView.RowFilter = "";
            }
            else
            {
                // تحقق هل يوجد عمود باسم ProductName في الجدول أم لا
                string colName = _dtAllProducts.Columns.Contains("ProductName") ? "ProductName" :
                                  _dtAllProducts.Columns.Contains("اسم المادة") ? "اسم المادة" : "";

                if (!string.IsNullOrEmpty(colName))
                {
                    // البحث عن النص المكتوب داخل اسم المادة (Contains)
                    _dtAllProducts.DefaultView.RowFilter = string.Format("{0} LIKE '%{1}%'", colName, filterText);
                }
            }

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilterBy.Text != "بدون");

            if (txtFilter.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }
        }

        private void عرضالمادةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmShowProductDetails((int)dgvProducts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshPeoplList();
        }

        private void تعديلالمادةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdateProducts((int)dgvProducts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshPeoplList();
        }

        private void حذفالمادةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من حذف المادة [" + dgvProducts.CurrentRow.Cells[1].Value + "]", " تاكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)

            {
                if (clsProducts._DeleteProduct((int)dgvProducts.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("تم الحذف بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshPeoplList();
                }
                else
                {
                    MessageBox.Show("لم يتم الحذف", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
