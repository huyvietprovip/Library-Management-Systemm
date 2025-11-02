using System.Drawing;
using System.Windows.Forms;

namespace Library_Management_System.user
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        private Button btnRegister;
        private PictureBox picLogo;
        private PictureBox picRight;
        private Label label1;
        private ComboBox cbRole;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnExit = new Button();
            btnRegister = new Button();
            picLogo = new PictureBox();
            picRight = new PictureBox();
            label1 = new Label();
            cbRole = new ComboBox();

            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picRight).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkSlateBlue;
            lblTitle.Location = new Point(120, 20);
            lblTitle.Text = "ĐĂNG NHẬP";

            // lblUser
            lblUser.AutoSize = true;
            lblUser.Location = new Point(40, 130);
            lblUser.Text = "Tên đăng nhập:";

            // lblPass
            lblPass.AutoSize = true;
            lblPass.Location = new Point(40, 170);
            lblPass.Text = "Mật khẩu:";

            // txtUsername
            txtUsername.Location = new Point(180, 130);
            txtUsername.Size = new Size(160, 31);

            // txtPassword
            txtPassword.Location = new Point(180, 170);
            txtPassword.Size = new Size(160, 31);
            txtPassword.PasswordChar = '*';

            btnLogin.BackColor = Color.LightSteelBlue;
            btnLogin.Location = new Point(40, 273);
            btnLogin.Size = new Size(140, 35); // tăng rộng
            btnLogin.Text = "Đăng nhập";

            // btnRegister
            btnRegister.BackColor = Color.LightGreen;
            btnRegister.Location = new Point(200, 273); // dịch sang phải chút để giãn đều
            btnRegister.Size = new Size(140, 35); // tăng rộng
            btnRegister.Text = "Tạo tài khoản";

            // btnExit
            btnExit.BackColor = Color.Salmon;
            btnExit.Location = new Point(360, 273); // dịch sang phải để giãn đều
            btnExit.Size = new Size(140, 35); // tăng rộng
            btnExit.Text = "Thoát";

            // picLogo
            picLogo.Location = new Point(20, 20);
            picLogo.Size = new Size(80, 80);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.Image = Properties.Resources.logo;

            // picRight
            picRight.Location = new Point(450, 20);
            picRight.Size = new Size(120, 120);
            picRight.SizeMode = PictureBoxSizeMode.StretchImage;
            picRight.Image = Properties.Resources.thuvien;

            // label1
            label1.AutoSize = true;
            label1.Location = new Point(40, 219);
            label1.Text = "Vai trò :";

            // cbRole
            cbRole.FormattingEnabled = true;
            cbRole.Location = new Point(180, 219);
            cbRole.Size = new Size(157, 33);

            // FormLogin
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 350);

            // Thêm controls
            Controls.AddRange(new Control[] {
                lblTitle, lblUser, lblPass, txtUsername, txtPassword,
                btnLogin, btnRegister, btnExit, picLogo, picRight,
                label1, cbRole
            });

            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";

            // Gradient nền
            Paint += FormLogin_Paint;

            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picRight).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        // Gradient nền cam -> trắng
        private void FormLogin_Paint(object sender, PaintEventArgs e)
        {
            using (System.Drawing.Drawing2D.LinearGradientBrush brush =
                new System.Drawing.Drawing2D.LinearGradientBrush(this.ClientRectangle,
                Color.Orange, Color.White,
                System.Drawing.Drawing2D.LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    }
}
