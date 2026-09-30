using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SAHL.Accounting.Checking;
using SAHL.Accounting.Customers;
using SAHL.Customers;

namespace SAHL.Accounting
{
    public partial class frmAccountingMainMenu : Form
    {
        public frmAccountingMainMenu()
        {
            InitializeComponent();
            lbltime.Text = DateTime.Now.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageCustomers();
            frm.ShowDialog();
        }

        private void btnJournalEntry_Click(object sender, EventArgs e)
        {
            Form frm = new frmJournalEntry();
            frm.ShowDialog();
        }

        private void btnStatment_Click(object sender, EventArgs e)
        {
            Form frm = new frmAccountDetails();
            frm.ShowDialog();
        }

        private void btnsalesChecking_Click(object sender, EventArgs e)
        {
            Form frm = new frmSalesChecking();
            frm.ShowDialog();
        }

        private void btnProfitCheck_Click(object sender, EventArgs e)
        {
            Form frm = new frmProfitChecking();
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form frm = new frmThursdayAccounts();
            frm.ShowDialog();
        }
    }
}
