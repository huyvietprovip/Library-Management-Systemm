using Org.BouncyCastle.Asn1.Crmf;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Library_Management_System.user
{
    partial class FormBorrowReturn
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch;
        private GroupBox grpAvailableBooks;
        private DataGridView dgvAvailableBooks;
        private GroupBox grpBorrowedBooks;
        private DataGridView dgvBorrowedBooks;
        private Button btnBorrow;
        private Button btnReturn;
        private Button btnRenew;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            grpAvailableBooks = new GroupBox();
            dgvAvailableBooks = new DataGridView();
            grpBorrowedBooks = new GroupBox();
            dgvBorrowedBooks = new DataGridView();
            btnBorrow = new Button();
            btnReturn = new Button();
            btnRenew = new Button();
            grpAvailableBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableBooks).BeginInit();
            grpBorrowedBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowedBooks).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 140, 0);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(322, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📖 Mượn / Trả Sách";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(25, 70);
            txtSearch.Name = "txtSearch";
          //  txtSearch.PlaceholderText = "Nhập tên sách để tìm...";
            txtSearch.Size = new Size(250, 34);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(255, 140, 0);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(290, 70);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 25);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "🔍 Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // grpAvailableBooks
            // 
            grpAvailableBooks.Controls.Add(dgvAvailableBooks);
            grpAvailableBooks.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpAvailableBooks.ForeColor = Color.FromArgb(255, 140, 0);
            grpAvailableBooks.Location = new Point(20, 110);
            grpAvailableBooks.Name = "grpAvailableBooks";
            grpAvailableBooks.Size = new Size(740, 180);
            grpAvailableBooks.TabIndex = 3;
            grpAvailableBooks.TabStop = false;
            grpAvailableBooks.Text = "📚 Sách có thể mượn";
            // 
            // dgvAvailableBooks
            // 
            dgvAvailableBooks.BackgroundColor = Color.White;
            dgvAvailableBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvailableBooks.Dock = DockStyle.Fill;
            dgvAvailableBooks.Location = new Point(3, 30);
            dgvAvailableBooks.Name = "dgvAvailableBooks";
            dgvAvailableBooks.RowHeadersWidth = 62;
            dgvAvailableBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAvailableBooks.Size = new Size(734, 147);
            dgvAvailableBooks.TabIndex = 0;
            // 
            // grpBorrowedBooks
            // 
            grpBorrowedBooks.Controls.Add(dgvBorrowedBooks);
            grpBorrowedBooks.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpBorrowedBooks.ForeColor = Color.FromArgb(255, 140, 0);
            grpBorrowedBooks.Location = new Point(20, 320);
            grpBorrowedBooks.Name = "grpBorrowedBooks";
            grpBorrowedBooks.Size = new Size(740, 180);
            grpBorrowedBooks.TabIndex = 4;
            grpBorrowedBooks.TabStop = false;
            grpBorrowedBooks.Text = "📖 Sách đang mượn";
            // 
            // dgvBorrowedBooks
            // 
            dgvBorrowedBooks.BackgroundColor = Color.White;
            dgvBorrowedBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrowedBooks.Dock = DockStyle.Fill;
            dgvBorrowedBooks.Location = new Point(3, 30);
            dgvBorrowedBooks.Name = "dgvBorrowedBooks";
            dgvBorrowedBooks.RowHeadersWidth = 62;
            dgvBorrowedBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowedBooks.Size = new Size(734, 147);
            dgvBorrowedBooks.TabIndex = 0;
            // 
            // btnBorrow
            // 
            btnBorrow.BackColor = Color.FromArgb(255, 140, 0);
            btnBorrow.FlatAppearance.BorderSize = 0;
            btnBorrow.FlatStyle = FlatStyle.Flat;
            btnBorrow.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBorrow.ForeColor = Color.White;
            btnBorrow.Location = new Point(780, 150);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(120, 35);
            btnBorrow.TabIndex = 5;
            btnBorrow.Text = "➕ Mượn sách";
            btnBorrow.UseVisualStyleBackColor = false;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.FromArgb(255, 140, 0);
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReturn.ForeColor = Color.White;
            btnReturn.Location = new Point(780, 360);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(120, 35);
            btnReturn.TabIndex = 6;
            btnReturn.Text = "🔁 Trả sách";
            btnReturn.UseVisualStyleBackColor = false;
            // 
            // btnRenew
            // 
            btnRenew.BackColor = Color.FromArgb(255, 140, 0);
            btnRenew.FlatAppearance.BorderSize = 0;
            btnRenew.FlatStyle = FlatStyle.Flat;
            btnRenew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRenew.ForeColor = Color.White;
            btnRenew.Location = new Point(780, 410);
            btnRenew.Name = "btnRenew";
            btnRenew.Size = new Size(120, 35);
            btnRenew.TabIndex = 7;
            btnRenew.Text = "⏰ Gia hạn";
            btnRenew.UseVisualStyleBackColor = false;
            // 
            // FormBorrowReturn
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(940, 530);
            Controls.Add(lblTitle);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(grpAvailableBooks);
            Controls.Add(grpBorrowedBooks);
            Controls.Add(btnBorrow);
            Controls.Add(btnReturn);
            Controls.Add(btnRenew);
            Name = "FormBorrowReturn";
            Text = "Mượn / Trả Sách";
            // Load += FormBorrowReturn_Load;
            grpAvailableBooks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAvailableBooks).EndInit();
            grpBorrowedBooks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBorrowedBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
    }
}
