using Org.BouncyCastle.Asn1.Crmf;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;


namespace Library_Management_System.user
{
    partial class FormRegister
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.PictureBox picRight;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            lblConfirm = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtConfirm = new TextBox();
            btnRegister = new Button();
            btnCancel = new Button();
            picLogo = new PictureBox();
            picRight = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picRight).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkSlateBlue;
            lblTitle.Location = new Point(120, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(164, 45);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "ĐĂNG KÝ";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(40, 130);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(133, 25);
            lblUser.TabIndex = 3;
            lblUser.Text = "Tên đăng nhập:";
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Location = new Point(40, 170);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(90, 25);
            lblPass.TabIndex = 4;
            lblPass.Text = "Mật khẩu:";
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new Point(40, 210);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(160, 25);
            lblConfirm.TabIndex = 5;
            lblConfirm.Text = "Nhập lại mật khẩu:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(180, 130);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(160, 31);
            txtUsername.TabIndex = 6;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(180, 170);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(160, 31);
            txtPassword.TabIndex = 7;
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(180, 210);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '*';
            txtConfirm.Size = new Size(160, 31);
            txtConfirm.TabIndex = 8;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.LightGreen;
            btnRegister.Location = new Point(80, 260);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(100, 35);
            btnRegister.TabIndex = 9;
            btnRegister.Text = "Đăng ký";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Salmon;
            btnCancel.Location = new Point(200, 260);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.logo;
            picLogo.Location = new Point(20, 20);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(80, 80);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // picRight
            // 
            picRight.Image = Properties.Resources.thuvien;
            picRight.Location = new Point(450, 20);
            picRight.Name = "picRight";
            picRight.Size = new Size(120, 120);
            picRight.SizeMode = PictureBoxSizeMode.StretchImage;
            picRight.TabIndex = 1;
            picRight.TabStop = false;
            // 
            // FormRegister
            // 
            BackColor = Color.White;
            ClientSize = new Size(600, 350);
            Controls.Add(picLogo);
            Controls.Add(picRight);
            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(lblPass);
            Controls.Add(lblConfirm);
            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Controls.Add(txtConfirm);
            Controls.Add(btnRegister);
            Controls.Add(btnCancel);
            Name = "FormRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng ký tài khoản";
            Load += FormRegister_Load;
            Paint += FormRegister_Paint;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picRight).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        // Vẽ gradient nền cam → trắng
        private void FormRegister_Paint(object sender, PaintEventArgs e)
        {
            using (System.Drawing.Drawing2D.LinearGradientBrush brush =
                new System.Drawing.Drawing2D.LinearGradientBrush(this.ClientRectangle,
                System.Drawing.Color.Orange, System.Drawing.Color.White,
                System.Drawing.Drawing2D.LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    }
}
