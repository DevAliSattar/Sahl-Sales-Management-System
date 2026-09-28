using SAHL.Security;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SAHL.Activation
{
    public class frmActivation : Form
    {
        private readonly TextBox _txtMachineId;
        private readonly TextBox _txtLicense;

        public frmActivation()
        {
            Text = "تفعيل SAHL";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Width = 720;
            Height = 430;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            Label lblInfo = new Label
            {
                AutoSize = false,
                Width = 650,
                Height = 50,
                Left = 20,
                Top = 20,
                Text = "أرسل معرّف الجهاز التالي لك ليتم توليد مفتاح تفعيل أوف لاين، ثم الصق المفتاح في الحقل أدناه.",
                Font = new Font("Segoe UI", 10F)
            };

            _txtMachineId = new TextBox
            {
                Left = 20,
                Top = 80,
                Width = 650,
                ReadOnly = true,
                Font = new Font("Consolas", 11F),
                Text = LicenseManager.GetMachineId()
            };

            Button btnCopy = new Button
            {
                Text = "نسخ معرّف الجهاز",
                Width = 150,
                Height = 32,
                Left = 20,
                Top = 115
            };
            btnCopy.Click += (s, e) =>
            {
                Clipboard.SetText(_txtMachineId.Text);
                MessageBox.Show("تم نسخ معرّف الجهاز.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            Label lblLicense = new Label
            {
                Text = "مفتاح التفعيل:",
                AutoSize = true,
                Left = 20,
                Top = 165,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            _txtLicense = new TextBox
            {
                Left = 20,
                Top = 195,
                Width = 650,
                Height = 100,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10F)
            };

            Button btnActivate = new Button
            {
                Text = "تفعيل",
                Width = 120,
                Height = 38,
                Left = 550,
                Top = 315
            };
            btnActivate.Click += BtnActivate_Click;

            Button btnExit = new Button
            {
                Text = "خروج",
                Width = 120,
                Height = 38,
                Left = 420,
                Top = 315
            };
            btnExit.Click += (s, e) => Close();

            Controls.Add(lblInfo);
            Controls.Add(_txtMachineId);
            Controls.Add(btnCopy);
            Controls.Add(lblLicense);
            Controls.Add(_txtLicense);
            Controls.Add(btnActivate);
            Controls.Add(btnExit);
        }

        private void BtnActivate_Click(object sender, EventArgs e)
        {
            if (LicenseManager.Activate(_txtLicense.Text.Trim(), out string message))
            {
                MessageBox.Show(message, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            MessageBox.Show(message, "فشل التفعيل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
