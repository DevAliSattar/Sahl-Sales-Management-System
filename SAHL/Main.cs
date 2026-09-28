using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SAHL.Accounting;
using SAHL.Global;
using SAHL.Products;

namespace SAHL
{
    public partial class frmMain : Form
    {
        private frmLogin frm;

        public frmMain()
        {
            InitializeComponent();
        }

        public frmMain(frmLogin frm) : this()
        {
            this.frm = frm;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lbltime.Text = DateTime.Now.ToString();
            lblCompanyName.Text = clsGlobal.CurrentUser.StoreName;

            // Optional Auto-Upgrade Script for InvoiceType (Sales=1, Purchases=2)
            try
            {
                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(Data_Access_Layer.clsDataAccessSetting.Connection))
                {
                    conn.Open();
                    string sql = "IF COL_LENGTH('dbo.Invoices', 'InvoiceType') IS NULL BEGIN ALTER TABLE [dbo].[Invoices] ADD [InvoiceType] tinyint NOT NULL DEFAULT 1; END";
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }

            // Make sure Products constraints allow Nulls from our new changes
            try
            {
                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(Data_Access_Layer.clsDataAccessSetting.Connection))
                {
                    conn.Open();
                    string sqlProductsUpdate = @"
                            ALTER TABLE [dbo].[Products] ALTER COLUMN [PurchasePrice] decimal(18,2) NULL;
                            ALTER TABLE [dbo].[Products] ALTER COLUMN [SalePrice] decimal(18,2) NULL;
                            ALTER TABLE [dbo].[Products] ALTER COLUMN [QuantityInStock] int NULL;
                            ALTER TABLE [dbo].[Products] ALTER COLUMN [ExpiryDate] datetime NULL;
                            ALTER TABLE [dbo].[Products] ALTER COLUMN [Description] nvarchar(MAX) NULL;
                            ALTER TABLE [dbo].[Products] ALTER COLUMN [Category] nvarchar(MAX) NULL;";
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sqlProductsUpdate, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }

            // Hook up events manually if not in Designer
            this.btnsales.Click += new System.EventHandler(this.btnsales_Click);

            _CreateMainMenu();
        }

        private void _CreateMainMenu()
        {
            MenuStrip menuStrip = new MenuStrip();

            ToolStripMenuItem dataItem = new ToolStripMenuItem("Data Management");

            ToolStripMenuItem customersItem = new ToolStripMenuItem("Manage Customers");
            customersItem.Click += (s, e) => { new SAHL.Customers.frmManageCustomers().ShowDialog(); };

            dataItem.DropDownItems.Add(customersItem);

            menuStrip.Items.Add(dataItem);

            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;
        }

        private void btnproducts_Click(object sender, EventArgs e)
        {
            Form frm = new frmProductsMainMenu();
            frm.ShowDialog();
        }


        private void btnpurchases_Click(object sender, EventArgs e)
        {
            SAHL.Invoices.frmManageInvoices frm = new SAHL.Invoices.frmManageInvoices(Business_Logic_Layer.clsInvoices.enInvoiceType.Purchases);
            frm.ShowDialog();
        }

        private void btnsales_Click(object sender, EventArgs e)
        {
            SAHL.Invoices.frmManageInvoices frm = new SAHL.Invoices.frmManageInvoices(Business_Logic_Layer.clsInvoices.enInvoiceType.Sales);
            frm.ShowDialog();
        }


        private void btnaccounts_Click_1(object sender, EventArgs e)
        {
            Form frm = new frmAccountingMainMenu();
            frm.ShowDialog();
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Backup Files (*.bak)|*.bak";
                sfd.DefaultExt = "bak";
                sfd.FileName = $"SAHL_Backup_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (Business_Logic_Layer.clsSystem.BackupDatabase(sfd.FileName))
                    {
                        MessageBox.Show("تم إنشاء النسخة الاحتياطية بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("فشل إنشاء النسخة الاحتياطية", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

    }
}
