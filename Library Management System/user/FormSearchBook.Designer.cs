using Org.BouncyCastle.Asn1.Crmf;
using System.Drawing;
using System.Windows.Forms;

namespace Library_Management_System.user
{
    partial class FormSearchBook
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.Button btnDetails;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvBooks = new DataGridView();
            btnDetails = new Button();

            // lblTitle
            lblTitle.Text = "Tra cứu sách";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.AutoSize = true;

            // txtSearch
            txtSearch.Location = new Point(20, 60);
            txtSearch.Size = new Size(400, 30);

            // btnSearch
            btnSearch.Text = "🔍 Tìm kiếm";
            btnSearch.Location = new Point(430, 60);
            btnSearch.Size = new Size(120, 30);

            // dgvBooks
            dgvBooks.Location = new Point(20, 100);
            dgvBooks.Size = new Size(700, 300);
            dgvBooks.ReadOnly = true;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // btnDetails
            btnDetails.Text = "Chi tiết / Mượn";
            btnDetails.Location = new Point(20, 420);
            btnDetails.Size = new Size(150, 30);

            // Form
            Controls.Add(lblTitle);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(dgvBooks);
            Controls.Add(btnDetails);
            Size = new Size(750, 500);
        }
    }
}
