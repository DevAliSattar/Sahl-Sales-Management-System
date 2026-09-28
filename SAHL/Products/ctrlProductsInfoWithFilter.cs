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
    public partial class ctrlProductsInfoWithFilter : UserControl
    {
        private DataTable _dtProducts;
        private ListBox _lstSuggestions;

        public event Action<int> OnProductSelected;
        protected virtual void PersonSelected(int ProductID)
        {
            Action<int> handler = OnProductSelected;
            if (handler != null)
            {
                handler(ProductID);
            }
        }

        public ctrlProductsInfoWithFilter()
        {
            InitializeComponent();
            InitializeCustomListBox();
        }

        private void InitializeCustomListBox()
        {
            // إنشاء ListBox ديناميكي للمقترحات لدعم Contains
            _lstSuggestions = new ListBox();
            _lstSuggestions.Visible = false;
            _lstSuggestions.Click += LstSuggestions_Click;
            _lstSuggestions.KeyDown += LstSuggestions_KeyDown;
            this.Controls.Add(_lstSuggestions);
            _lstSuggestions.BringToFront();
        }

        public int ProductID
        {
            get { return ctrlProductsInfo1.ProductID; }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!this.DesignMode)
            {
                // إلغاء الـ AutoComplete المباشر الخاص بالتكست بوكس لأنه يدعم StartsWith فقط
                txtFilter.AutoCompleteMode = AutoCompleteMode.None;

                // جلب بيانات المنتجات
                _dtProducts = clsProducts.GetAllProduct();

                // ضبط موقع قائمة المقترحات أسفل التكست بوكس تماماً
                _lstSuggestions.Left = txtFilter.Left;
                _lstSuggestions.Top = txtFilter.Bottom + 2;
                _lstSuggestions.Width = txtFilter.Width;
                _lstSuggestions.Height = 120;
            }
        }

        public clsProducts SelectedProductInfo
        {
            get { return ctrlProductsInfo1.SelectedProduct; }
        }

        public void LoadPersonInfo(int ProductID)
        {
            txtFilter.Text = ProductID.ToString();
            FindNow();
        }

        public void LoadPersonInfo(string ProductName)
        {
            txtFilter.Text = ProductName;
            FindNow();
        }

        public void FindNow()
        {
            _lstSuggestions.Visible = false;
            if (string.IsNullOrWhiteSpace(txtFilter.Text)) return;

            ctrlProductsInfo1.LoadProductInfo(txtFilter.Text);
            if (OnProductSelected != null)
            {
                OnProductSelected(ctrlProductsInfo1.ProductID);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("بعض الحقول غير مملوءة", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FindNow();
        }

        private void txtFilter_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilter.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilter, "يرجى ملء الحقل");
            }
            else
            {
                errorProvider1.SetError(txtFilter, null);
            }
        }

        // --- حدث تغير النص للبحث بأسلوب Contains ---
        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string filterText = txtFilter.Text.Trim();

            if (_dtProducts == null || string.IsNullOrEmpty(filterText))
            {
                _lstSuggestions.Visible = false;
                return;
            }

            string safeFilter = filterText.Replace("'", "''");

            // البحث بـ Contains في أي مكان داخل اسم المادة
            DataRow[] foundRows = _dtProducts.Select($"ProductName LIKE '%{safeFilter}%'");

            if (foundRows.Length > 0)
            {
                _lstSuggestions.Items.Clear();
                foreach (DataRow row in foundRows)
                {
                    _lstSuggestions.Items.Add(row["ProductName"].ToString());
                }

                _lstSuggestions.Visible = true;
                _lstSuggestions.BringToFront();
            }
            else
            {
                _lstSuggestions.Visible = false;
            }
        }

        // عند اختيار مادة بالماوس من قائمة المقترحات
        private void LstSuggestions_Click(object sender, EventArgs e)
        {
            if (_lstSuggestions.SelectedItem != null)
            {
                txtFilter.Text = _lstSuggestions.SelectedItem.ToString();
                _lstSuggestions.Visible = false;
                FindNow();
            }
        }

        // عند التنقل بالأسهم واختيار بالـ Enter من قائمة المقترحات
        private void LstSuggestions_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && _lstSuggestions.SelectedItem != null)
            {
                txtFilter.Text = _lstSuggestions.SelectedItem.ToString();
                _lstSuggestions.Visible = false;
                FindNow();
            }
        }
    }
}