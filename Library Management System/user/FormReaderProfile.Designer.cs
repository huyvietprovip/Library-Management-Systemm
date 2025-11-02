using System;
using System.Drawing;
using System.Windows.Forms;

namespace Library_Management_System.user
{
    partial class FormReaderProfile
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblUsernameLabel;
        private Label lblFullNameLabel;
        private Label lblGenderLabel;
        private Label lblEmailLabel;
        private Label lblPhoneLabel;
        private Label lblAddressLabel;

        private Label lblUsername;
        private TextBox txtFullName;
        private ComboBox cboGender;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.Text = "Thông tin độc giả";
            this.ClientSize = new Size(450, 320);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Load += FormReaderProfile_Load;

            // Labels
            lblUsernameLabel = new Label() { Text = "Username:", Location = new Point(20, 30), AutoSize = true };
            lblFullNameLabel = new Label() { Text = "Họ tên:", Location = new Point(20, 70), AutoSize = true };
            lblGenderLabel = new Label() { Text = "Giới tính:", Location = new Point(20, 110), AutoSize = true };
            lblEmailLabel = new Label() { Text = "Email:", Location = new Point(20, 150), AutoSize = true };
            lblPhoneLabel = new Label() { Text = "Số điện thoại:", Location = new Point(20, 190), AutoSize = true };
            lblAddressLabel = new Label() { Text = "Địa chỉ:", Location = new Point(20, 230), AutoSize = true };

            // Controls
            lblUsername = new Label() { Location = new Point(140, 30), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtFullName = new TextBox() { Location = new Point(140, 70), Width = 250 };
            cboGender = new ComboBox() { Location = new Point(140, 110), Width = 100 };
            cboGender.Items.AddRange(new string[] { "Nam", "Nữ", "Khác" });
            txtEmail = new TextBox() { Location = new Point(140, 150), Width = 250 };
            txtPhone = new TextBox() { Location = new Point(140, 190), Width = 150 };
            txtAddress = new TextBox() { Location = new Point(140, 230), Width = 300 };

            btnSave = new Button() { Text = "Lưu", Location = new Point(180, 270), Width = 80 };
            btnSave.Click += BtnSave_Click;


            // Thêm vào form
            this.Controls.Add(lblUsernameLabel);
            this.Controls.Add(lblFullNameLabel);
            this.Controls.Add(lblGenderLabel);
            this.Controls.Add(lblEmailLabel);
            this.Controls.Add(lblPhoneLabel);
            this.Controls.Add(lblAddressLabel);

            this.Controls.Add(lblUsername);
            this.Controls.Add(txtFullName);
            this.Controls.Add(cboGender);
            this.Controls.Add(txtEmail);
            this.Controls.Add(txtPhone);
            this.Controls.Add(txtAddress);
            this.Controls.Add(btnSave);
        }
    }
}
