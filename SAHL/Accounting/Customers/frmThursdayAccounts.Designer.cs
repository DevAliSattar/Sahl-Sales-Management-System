namespace SAHL.Accounting
{
    partial class frmThursdayAccounts
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThursdayAccounts));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearchCustomer = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnUnpaidReport = new System.Windows.Forms.Button();
            this.dgvThursday = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblTotalRemaining = new System.Windows.Forms.Label();
            this.lblTotalPaid = new System.Windows.Forms.Label();
            this.lblTotalGiven = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThursday)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.OrangeRed;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(140, 274);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1028, 99);
            this.panel1.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.OrangeRed;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(353, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(271, 55);
            this.label1.TabIndex = 1;
            this.label1.Text = "إدارة الحسابات";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.OrangeRed;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(408, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(472, 73);
            this.label2.TabIndex = 1;
            this.label2.Text = "حسابات يوم الخميس";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.OrangeRed;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(2, 1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1320, 115);
            this.panel2.TabIndex = 6;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.Location = new System.Drawing.Point(1191, 140);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSearch.Size = new System.Drawing.Size(106, 25);
            this.lblSearch.TabIndex = 7;
            this.lblSearch.Text = "بحث الزبون :";
            // 
            // txtSearchCustomer
            // 
            this.txtSearchCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchCustomer.Location = new System.Drawing.Point(985, 134);
            this.txtSearchCustomer.Name = "txtSearchCustomer";
            this.txtSearchCustomer.Size = new System.Drawing.Size(203, 38);
            this.txtSearchCustomer.TabIndex = 8;
            this.txtSearchCustomer.TextChanged += new System.EventHandler(this.txtSearchCustomer_TextChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(243, 138);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(144, 40);
            this.btnRefresh.TabIndex = 9;
            this.btnRefresh.Text = "تحديث";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnUnpaidReport
            // 
            this.btnUnpaidReport.BackColor = System.Drawing.Color.OrangeRed;
            this.btnUnpaidReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUnpaidReport.ForeColor = System.Drawing.SystemColors.Control;
            this.btnUnpaidReport.Location = new System.Drawing.Point(423, 138);
            this.btnUnpaidReport.Name = "btnUnpaidReport";
            this.btnUnpaidReport.Size = new System.Drawing.Size(144, 40);
            this.btnUnpaidReport.TabIndex = 10;
            this.btnUnpaidReport.Text = "كشف";
            this.btnUnpaidReport.UseVisualStyleBackColor = false;
            this.btnUnpaidReport.Click += new System.EventHandler(this.btnUnpaidReport_Click);
            // 
            // dgvThursday
            // 
            this.dgvThursday.AllowUserToAddRows = false;
            this.dgvThursday.AllowUserToDeleteRows = false;
            this.dgvThursday.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThursday.BackgroundColor = System.Drawing.Color.White;
            this.dgvThursday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvThursday.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvThursday.Location = new System.Drawing.Point(12, 218);
            this.dgvThursday.MultiSelect = false;
            this.dgvThursday.Name = "dgvThursday";
            this.dgvThursday.ReadOnly = true;
            this.dgvThursday.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvThursday.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThursday.Size = new System.Drawing.Size(1297, 355);
            this.dgvThursday.TabIndex = 11;
            this.dgvThursday.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvThursday_CellDoubleClick);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel3.Controls.Add(this.btnClose);
            this.panel3.Controls.Add(this.lblTotalRemaining);
            this.panel3.Controls.Add(this.lblTotalPaid);
            this.panel3.Controls.Add(this.lblTotalGiven);
            this.panel3.Location = new System.Drawing.Point(2, 574);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1320, 72);
            this.panel3.TabIndex = 12;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.SystemColors.Control;
            this.btnClose.Location = new System.Drawing.Point(10, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(148, 49);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "اغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click_1);
            // 
            // lblTotalRemaining
            // 
            this.lblTotalRemaining.AutoSize = true;
            this.lblTotalRemaining.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRemaining.ForeColor = System.Drawing.Color.Red;
            this.lblTotalRemaining.Location = new System.Drawing.Point(445, 25);
            this.lblTotalRemaining.Name = "lblTotalRemaining";
            this.lblTotalRemaining.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalRemaining.Size = new System.Drawing.Size(128, 24);
            this.lblTotalRemaining.TabIndex = 2;
            this.lblTotalRemaining.Text = "اجمالي المتبقي : ";
            // 
            // lblTotalPaid
            // 
            this.lblTotalPaid.AutoSize = true;
            this.lblTotalPaid.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPaid.ForeColor = System.Drawing.Color.Green;
            this.lblTotalPaid.Location = new System.Drawing.Point(825, 25);
            this.lblTotalPaid.Name = "lblTotalPaid";
            this.lblTotalPaid.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalPaid.Size = new System.Drawing.Size(134, 24);
            this.lblTotalPaid.TabIndex = 1;
            this.lblTotalPaid.Text = "المجموع المسدد : ";
            // 
            // lblTotalGiven
            // 
            this.lblTotalGiven.AutoSize = true;
            this.lblTotalGiven.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalGiven.Location = new System.Drawing.Point(1138, 25);
            this.lblTotalGiven.Name = "lblTotalGiven";
            this.lblTotalGiven.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalGiven.Size = new System.Drawing.Size(119, 24);
            this.lblTotalGiven.TabIndex = 0;
            this.lblTotalGiven.Text = "اجمالي المبلغ : ";
            // 
            // frmThursdayAccounts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1324, 647);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.dgvThursday);
            this.Controls.Add(this.btnUnpaidReport);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.txtSearchCustomer);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.panel2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmThursdayAccounts";
            this.Text = "حسابات يوم الخميس";
            this.Load += new System.EventHandler(this.frmThursdayAccounts_Load_1);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThursday)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearchCustomer;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnUnpaidReport;
        private System.Windows.Forms.DataGridView dgvThursday;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblTotalGiven;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTotalRemaining;
        private System.Windows.Forms.Label lblTotalPaid;
    }
}