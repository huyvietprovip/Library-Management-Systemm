namespace Library_Management_System.admin
{
    partial class FormAdmin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnAccount = new System.Windows.Forms.Button();
            this.btnBooks = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.cardGenre = new System.Windows.Forms.Panel();
            this.lblGenreCount = new System.Windows.Forms.Label();
            this.lblGenre = new System.Windows.Forms.Label();
            this.cardAuthor = new System.Windows.Forms.Panel();
            this.lblAuthorCount = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.cardBook = new System.Windows.Forms.Panel();
            this.lblBookCount = new System.Windows.Forms.Label();
            this.lblBook = new System.Windows.Forms.Label();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelMain.SuspendLayout();
            this.cardGenre.SuspendLayout();
            this.cardAuthor.SuspendLayout();
            this.cardBook.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.Orange;
            this.panelSidebar.Controls.Add(this.pictureBox1);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.btnReport);
            this.panelSidebar.Controls.Add(this.btnAccount);
            this.panelSidebar.Controls.Add(this.btnBooks);
            this.panelSidebar.Controls.Add(this.btnHome);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(225, 600);
            this.panelSidebar.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Library_Management_System.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(75, 64);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // btnLogout
            // 
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 530);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(204, 50);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "🚪  Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnReport
            // 
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReport.ForeColor = System.Drawing.Color.White;
            this.btnReport.Location = new System.Drawing.Point(0, 220);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(219, 92);
            this.btnReport.TabIndex = 3;
            this.btnReport.Text = "📊  Báo cáo / Thống kê";
            this.btnReport.UseVisualStyleBackColor = true;
            // 
            // btnAccount
            // 
            this.btnAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAccount.ForeColor = System.Drawing.Color.White;
            this.btnAccount.Location = new System.Drawing.Point(0, 170);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Size = new System.Drawing.Size(219, 50);
            this.btnAccount.TabIndex = 2;
            this.btnAccount.Text = "👤  Quản lý độc giả";
            this.btnAccount.UseVisualStyleBackColor = true;
            // 
            // btnBooks
            // 
            this.btnBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBooks.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBooks.ForeColor = System.Drawing.Color.White;
            this.btnBooks.Location = new System.Drawing.Point(0, 120);
            this.btnBooks.Name = "btnBooks";
            this.btnBooks.Size = new System.Drawing.Size(219, 50);
            this.btnBooks.TabIndex = 1;
            this.btnBooks.Text = "📘  Quản lý sách";
            this.btnBooks.UseVisualStyleBackColor = true;
            // 
            // btnHome
            // 
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(0, 70);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(219, 50);
            this.btnHome.TabIndex = 0;
            this.btnHome.Text = "🏠  Trang chủ";
            this.btnHome.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblTitle.Location = new System.Drawing.Point(248, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(562, 40);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "BẢNG ĐIỀU KHIỂN ADMIN";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMain.Controls.Add(this.cardGenre);
            this.panelMain.Controls.Add(this.cardAuthor);
            this.panelMain.Controls.Add(this.cardBook);
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(225, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(900, 600);
            this.panelMain.TabIndex = 2;
            // 
            // cardGenre
            // 
            this.cardGenre.BackColor = System.Drawing.Color.White;
            this.cardGenre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardGenre.Controls.Add(this.lblGenreCount);
            this.cardGenre.Controls.Add(this.lblGenre);
            this.cardGenre.Location = new System.Drawing.Point(641, 100);
            this.cardGenre.Name = "cardGenre";
            this.cardGenre.Size = new System.Drawing.Size(202, 120);
            this.cardGenre.TabIndex = 4;
            // 
            // lblGenreCount
            // 
            this.lblGenreCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblGenreCount.ForeColor = System.Drawing.Color.Gray;
            this.lblGenreCount.Location = new System.Drawing.Point(0, 40);
            this.lblGenreCount.Name = "lblGenreCount";
            this.lblGenreCount.Size = new System.Drawing.Size(202, 40);
            this.lblGenreCount.TabIndex = 1;
            this.lblGenreCount.Text = "--";
            this.lblGenreCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGenre
            // 
            this.lblGenre.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGenre.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblGenre.Location = new System.Drawing.Point(0, 10);
            this.lblGenre.Name = "lblGenre";
            this.lblGenre.Size = new System.Drawing.Size(202, 30);
            this.lblGenre.TabIndex = 0;
            this.lblGenre.Text = "Thể loại";
            this.lblGenre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardAuthor
            // 
            this.cardAuthor.BackColor = System.Drawing.Color.White;
            this.cardAuthor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardAuthor.Controls.Add(this.lblAuthorCount);
            this.cardAuthor.Controls.Add(this.lblAuthor);
            this.cardAuthor.Location = new System.Drawing.Point(405, 100);
            this.cardAuthor.Name = "cardAuthor";
            this.cardAuthor.Size = new System.Drawing.Size(202, 120);
            this.cardAuthor.TabIndex = 3;
            // 
            // lblAuthorCount
            // 
            this.lblAuthorCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblAuthorCount.ForeColor = System.Drawing.Color.Gray;
            this.lblAuthorCount.Location = new System.Drawing.Point(0, 40);
            this.lblAuthorCount.Name = "lblAuthorCount";
            this.lblAuthorCount.Size = new System.Drawing.Size(202, 40);
            this.lblAuthorCount.TabIndex = 1;
            this.lblAuthorCount.Text = "--";
            this.lblAuthorCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAuthor
            // 
            this.lblAuthor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAuthor.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblAuthor.Location = new System.Drawing.Point(0, 10);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(202, 30);
            this.lblAuthor.TabIndex = 0;
            this.lblAuthor.Text = "Tác giả";
            this.lblAuthor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardBook
            // 
            this.cardBook.BackColor = System.Drawing.Color.White;
            this.cardBook.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardBook.Controls.Add(this.lblBookCount);
            this.cardBook.Controls.Add(this.lblBook);
            this.cardBook.Location = new System.Drawing.Point(169, 100);
            this.cardBook.Name = "cardBook";
            this.cardBook.Size = new System.Drawing.Size(202, 120);
            this.cardBook.TabIndex = 2;
            // 
            // lblBookCount
            // 
            this.lblBookCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBookCount.ForeColor = System.Drawing.Color.Gray;
            this.lblBookCount.Location = new System.Drawing.Point(0, 40);
            this.lblBookCount.Name = "lblBookCount";
            this.lblBookCount.Size = new System.Drawing.Size(202, 40);
            this.lblBookCount.TabIndex = 1;
            this.lblBookCount.Text = "--";
            this.lblBookCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBook
            // 
            this.lblBook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBook.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblBook.Location = new System.Drawing.Point(0, 10);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(202, 30);
            this.lblBook.TabIndex = 0;
            this.lblBook.Text = "Sách";
            this.lblBook.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1125, 600);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FormAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thư viện - Admin";
            this.panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.cardGenre.ResumeLayout(false);
            this.cardAuthor.ResumeLayout(false);
            this.cardBook.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        private System.Windows.Forms.Label lblTotalBooks;
        private System.Windows.Forms.Label lblTotalUsers;
        private System.Windows.Forms.Label lblTotalBorrowing;
        private System.Windows.Forms.Label lblTotalPenaltyUsers;


        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnAccount;
        private System.Windows.Forms.Button btnBooks;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel cardBook;
        private System.Windows.Forms.Label lblBookCount;
        private System.Windows.Forms.Label lblBook;
        private System.Windows.Forms.Panel cardAuthor;
        private System.Windows.Forms.Label lblAuthorCount;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Panel cardGenre;
        private System.Windows.Forms.Label lblGenreCount;
        private System.Windows.Forms.Label lblGenre;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
