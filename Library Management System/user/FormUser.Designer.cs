using System;
using System.Drawing;
using System.Windows.Forms;

namespace Library_Management_System.user
{
    partial class FormUser
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelLeft;
        private Panel panelTop;
        private Panel panelMain;
        private Button btnHome;
        private Button btnSearch;
        private Button btnMyBooks;
        private Button btnBorrowReturn;
        private Button btnNotifications;
        private Button btnLogout;
        private Button btnProfile; // nút mới
        private Label lblWelcome;
        private Panel panelSelected;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelLeft = new Panel();
            this.btnBorrowReturn = new Button();
            this.panelSelected = new Panel();
            this.btnLogout = new Button();
            this.btnNotifications = new Button();
            this.btnMyBooks = new Button();
            this.btnSearch = new Button();
            this.btnHome = new Button();
            this.btnProfile = new Button(); // nút mới
            this.panelTop = new Panel();
            this.lblWelcome = new Label();
            this.panelMain = new Panel();

            // panelLeft
            this.panelLeft.BackColor = Color.FromArgb(255, 140, 0);
            this.panelLeft.Controls.Add(this.btnProfile); // thêm nút mới
            this.panelLeft.Controls.Add(this.btnBorrowReturn);
            this.panelLeft.Controls.Add(this.panelSelected);
            this.panelLeft.Controls.Add(this.btnLogout);
            this.panelLeft.Controls.Add(this.btnNotifications);
            this.panelLeft.Controls.Add(this.btnMyBooks);
            this.panelLeft.Controls.Add(this.btnSearch);
            this.panelLeft.Controls.Add(this.btnHome);
            this.panelLeft.Dock = DockStyle.Left;
            this.panelLeft.Location = new Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new Size(194, 480);

            // btnHome
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = FlatStyle.Flat;
            this.btnHome.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnHome.ForeColor = Color.White;
            this.btnHome.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnHome.Location = new Point(0, 33);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new Size(185, 53);
            this.btnHome.Text = "🏠  Trang chủ";
            this.btnHome.TextAlign = ContentAlignment.MiddleLeft;
            this.btnHome.UseVisualStyleBackColor = true;

            // btnSearch
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnSearch.Location = new Point(3, 92);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new Size(167, 40);
            this.btnSearch.Text = "🔍  Tra cứu sách";
            this.btnSearch.TextAlign = ContentAlignment.MiddleLeft;
            this.btnSearch.UseVisualStyleBackColor = true;

            // btnMyBooks
            this.btnMyBooks.FlatAppearance.BorderSize = 0;
            this.btnMyBooks.FlatStyle = FlatStyle.Flat;
            this.btnMyBooks.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnMyBooks.ForeColor = Color.White;
            this.btnMyBooks.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnMyBooks.Location = new Point(0, 146);
            this.btnMyBooks.Name = "btnMyBooks";
            this.btnMyBooks.Size = new Size(194, 40);
            this.btnMyBooks.Text = "📚  LS Mượn";
            this.btnMyBooks.TextAlign = ContentAlignment.MiddleLeft;
            this.btnMyBooks.UseVisualStyleBackColor = true;

            // btnBorrowReturn
            this.btnBorrowReturn.FlatAppearance.BorderSize = 0;
            this.btnBorrowReturn.FlatStyle = FlatStyle.Flat;
            this.btnBorrowReturn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnBorrowReturn.ForeColor = Color.White;
            this.btnBorrowReturn.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnBorrowReturn.Location = new Point(0, 190);
            this.btnBorrowReturn.Name = "btnBorrowReturn";
            this.btnBorrowReturn.Size = new Size(191, 65);
            this.btnBorrowReturn.Text = "🔄  Mượn /Trả";
            this.btnBorrowReturn.TextAlign = ContentAlignment.MiddleLeft;
            this.btnBorrowReturn.UseVisualStyleBackColor = true;

            // btnNotifications
            this.btnNotifications.FlatAppearance.BorderSize = 0;
            this.btnNotifications.FlatStyle = FlatStyle.Flat;
            this.btnNotifications.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnNotifications.ForeColor = Color.White;
            this.btnNotifications.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnNotifications.Location = new Point(3, 259);
            this.btnNotifications.Name = "btnNotifications";
            this.btnNotifications.Size = new Size(162, 40);
            this.btnNotifications.Text = "⚠️  Report";
            this.btnNotifications.TextAlign = ContentAlignment.MiddleLeft;
            this.btnNotifications.UseVisualStyleBackColor = true;

            // btnProfile (nút mới)
            this.btnProfile.FlatAppearance.BorderSize = 0;
            this.btnProfile.FlatStyle = FlatStyle.Flat;
            this.btnProfile.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnProfile.ForeColor = Color.White;
            this.btnProfile.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnProfile.Location = new Point(0, 310); // dưới btnNotifications
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new Size(194, 40);
            this.btnProfile.Text = "👤  Thông tin độc giả";
            this.btnProfile.TextAlign = ContentAlignment.MiddleLeft;
            this.btnProfile.UseVisualStyleBackColor = true;

            // btnLogout
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnLogout.Location = new Point(0, 414);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(179, 40);
            this.btnLogout.Text = "🚪  Đăng xuất";
            this.btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = true;

            // panelSelected
            this.panelSelected.BackColor = Color.White;
            this.panelSelected.Location = new Point(0, 48);
            this.panelSelected.Name = "panelSelected";
            this.panelSelected.Size = new Size(4, 40);

            // panelTop
            this.panelTop.BackColor = Color.White;
            this.panelTop.Controls.Add(this.lblWelcome);
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Location = new Point(194, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new Size(706, 48);

            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblWelcome.ForeColor = Color.FromArgb(255, 140, 0);
            this.lblWelcome.Location = new Point(18, 14);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new Size(342, 32);
            this.lblWelcome.Text = "Xin chào, bạn đọc thân mến!";

            // panelMain
            this.panelMain.BackColor = Color.WhiteSmoke;
            this.panelMain.Dock = DockStyle.Fill;
            this.panelMain.Location = new Point(194, 48);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new Size(706, 432);

            // FormUser
            this.AutoScaleDimensions = new SizeF(9F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 480);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelLeft);
            this.Name = "FormUser";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Thư viện - Người dùng";

            this.panelLeft.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
        }

        #endregion
    }
}
