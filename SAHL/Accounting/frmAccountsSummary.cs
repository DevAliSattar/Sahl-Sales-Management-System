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

namespace SAHL.Accounting
{
    public partial class frmAccountsSummary : Form
    {
        public frmAccountsSummary()
        {
            InitializeComponent();
            this.Load += frmAccountsSummary_Load;
            this.btnclose.Click += (s, e) => this.Close();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAccountsSummary_Load(object sender, EventArgs e)
        {
            _LoadSummaryData();
            _StyleDataGridView();
        }
        private void _StyleDataGridView()
        {
            dgvSummary.RowsDefaultCellStyle.BackColor = Color.White;
            dgvSummary.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240); // لون الرمادي الفاتح للأسطر الزوجية

            // تحسين مظهر التحديد (Color Selection)
            dgvSummary.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dgvSummary.DefaultCellStyle.SelectionForeColor = Color.White;

            // تحسين شكل الخطوط والأعمدة (اختياري)
            dgvSummary.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSummary.GridColor = Color.Gainsboro;
            dgvSummary.EnableHeadersVisualStyles = false;

            // اتجاه الجدول من اليمين لليار
            dgvSummary.RightToLeft = RightToLeft.Yes;
            dgvSummary.AllowUserToAddRows = false;
            dgvSummary.AllowUserToDeleteRows = false;
            dgvSummary.ReadOnly = true;
            dgvSummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSummary.MultiSelect = false;
            dgvSummary.RowHeadersVisible = false; // إخفاء العمود الجانبي الأول
            dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSummary.BackgroundColor = Color.Gray; // خلفية المساحة الفارغة تحت الصفوف

            // تنسيق رؤوس الأعمدة (Headers)
            dgvSummary.EnableHeadersVisualStyles = false;
            dgvSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSummary.ColumnHeadersHeight = 40;

            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            headerStyle.BackColor = Color.White;
            headerStyle.ForeColor = Color.Black;
            headerStyle.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point);
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSummary.ColumnHeadersDefaultCellStyle = headerStyle;

            // تنسيق خلايا البيانات (Rows Cell Style)
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            cellStyle.BackColor = Color.White;
            cellStyle.ForeColor = Color.Black;
            cellStyle.Font = new Font("Tahoma", 13F, FontStyle.Bold, GraphicsUnit.Point);
            cellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215); // لون التحديد الأزرق
            cellStyle.SelectionForeColor = Color.White;
            cellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSummary.DefaultCellStyle = cellStyle;

            // خطوط الشبكة السوداء حول الخلايا
            dgvSummary.GridColor = Color.Black;
            dgvSummary.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvSummary.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            // ارتفاع الصفوف
            dgvSummary.RowTemplate.Height = 35;
        }
        private void _LoadSummaryData()
        {
            try
            {
                // استدعاء مباشر من طبقة BLL وملء الجدول
                DataTable dt = clsCustomerLedger.GetAccountsSummary();
                dgvSummary.DataSource = dt;

                // إخفاء المعرف وتنسيق العرض
                if (dgvSummary.Columns.Contains("CustomerID"))
                    dgvSummary.Columns["CustomerID"].Visible = false;

                dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                _CalculateRemainingBalances(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل الحسابات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void _CalculateRemainingBalances(DataTable dt)
        {
            decimal totalRemainingIQD = 0;
            decimal totalRemainingUSD = 0;

            foreach (DataRow row in dt.Rows)
            {
                decimal remaining = row["إجمالي المتبقي"] != DBNull.Value ? Convert.ToDecimal(row["إجمالي المتبقي"]) : 0;
                string currency = row["العملة"] != DBNull.Value ? row["العملة"].ToString().Trim() : "IQD";

                if (currency.Equals("USD", StringComparison.OrdinalIgnoreCase))
                {
                    totalRemainingUSD += remaining;
                }
                else // IQD
                {
                    totalRemainingIQD += remaining;
                }
            }

            // تحديث الليبلات بالقيم المحسوبة
            lblTotalRemainingIQD.Text = $"إجمالي المتبقي (IQD): {totalRemainingIQD:N0}";
            lblTotalRemainingUSD.Text = $"إجمالي المتبقي ($): {totalRemainingUSD:N2}";
        }
    }
}

