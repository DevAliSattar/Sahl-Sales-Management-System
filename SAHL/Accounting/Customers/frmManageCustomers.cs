using System;
using System.Data;
using System.Windows.Forms;
using Business_Logic_Layer;

namespace SAHL.Customers
{
    public partial class frmManageCustomers : Form
    {
        private static DataTable _dtAllCustomers;

        public frmManageCustomers()
        {
            InitializeComponent();
        }

        private void frmManageCustomers_Load(object sender, EventArgs e)
        {
            _dtAllCustomers = clsCustomers.GetAllCustomers();
            dataGridView1.DataSource = _dtAllCustomers;

            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Columns[0].HeaderText = "تسلسل الزبون";
                dataGridView1.Columns[0].Width = 110;

                dataGridView1.Columns[1].HeaderText = "الاسم الكامل";
                dataGridView1.Columns[1].Width = 150;

                dataGridView1.Columns[2].HeaderText = "الرقم";
                dataGridView1.Columns[2].Width = 120;

                dataGridView1.Columns[3].HeaderText = "الايميل";
                dataGridView1.Columns[3].Width = 150;

                dataGridView1.Columns[4].HeaderText = "العنوان";
                dataGridView1.Columns[4].Width = 150;

                dataGridView1.Columns[5].HeaderText = "تاريخ التسجيل";
                dataGridView1.Columns[5].Width = 120;

                // Hide Balance
                if (dataGridView1.Columns.Contains("Balance"))
                    dataGridView1.Columns["Balance"].Visible = false;

                // Hide IQD
                if (dataGridView1.Columns.Contains("BalanceIQD"))
                {
                    dataGridView1.Columns["BalanceIQD"].Visible = false;
                }

                // Hide USD
                if (dataGridView1.Columns.Contains("BalanceUSD"))
                {
                    dataGridView1.Columns["BalanceUSD"].Visible = false;
                }
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            frmAddUpdateCustomer frm = new frmAddUpdateCustomer();
            frm.ShowDialog();
            _RefreshCustomersList();
        }

        private void _RefreshCustomersList()
        {
            _dtAllCustomers = clsCustomers.GetAllCustomers();
            dataGridView1.DataSource = _dtAllCustomers;
        }

        private void addNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateCustomer frm = new frmAddUpdateCustomer();
            frm.ShowDialog();
            _RefreshCustomersList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int CustomerID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            frmAddUpdateCustomer frm = new frmAddUpdateCustomer(CustomerID);
            frm.ShowDialog();
            _RefreshCustomersList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من حذف الزبون [" + dataGridView1.CurrentRow.Cells[1].Value + "]", "تاكيد الحذف", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (clsCustomers.DeleteCustomer((int)dataGridView1.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("تم الحذف بنجاح.");
                    _RefreshCustomersList();
                }
                else
                    MessageBox.Show("لم يتم الحذف لان الزبون مرتبط بقوائم مبيعات");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
