using System;
using System.Data;
using System.Windows.Forms;
using Business_Logic_Layer;

namespace SAHL.Products.Categories
{
    public partial class frmShowCategories : Form
    {
        private DataTable _dtAllCategories;

        public frmShowCategories()
        {
            InitializeComponent();
        }

        private void frmShowCategories_Load(object sender, EventArgs e)
        {
            _RefreshCategoriesList();
        }

        private void _RefreshCategoriesList()
        {
            _dtAllCategories = clsCategories.GetAllCategories();
            dgvCategories.DataSource = _dtAllCategories;

            if (dgvCategories.Rows.Count > 0)
            {
                dgvCategories.Columns[0].HeaderText = "التسلسل";
                dgvCategories.Columns[1].HeaderText = "اسم الصنف";
                dgvCategories.Columns[2].HeaderText = "تاريخ الاضافة";
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            frmAddEditCategories frm = new frmAddEditCategories();
            frm.ShowDialog();
            _RefreshCategoriesList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow != null)
            {
                int CategoryID = (int)dgvCategories.CurrentRow.Cells[0].Value;
                frmAddEditCategories frm = new frmAddEditCategories(CategoryID);
                frm.ShowDialog();
                _RefreshCategoriesList();
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow != null)
            {
                if (MessageBox.Show("Are you sure you want to delete this Category [" + dgvCategories.CurrentRow.Cells[1].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    if (clsCategories.DeleteCategory((int)dgvCategories.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("Category Deleted Successfully.");
                        _RefreshCategoriesList();
                    }
                    else
                        MessageBox.Show("Category is not deleted.");
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
