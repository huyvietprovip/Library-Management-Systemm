using Org.BouncyCastle.Asn1.Crmf;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Library_Management_System.user
{
    partial class FormNotifications
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvOverdue;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblTotalOverdue;
        private System.Windows.Forms.Label lblTotalFine;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelTop = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            dgvOverdue = new System.Windows.Forms.DataGridView();
            panelBottom = new System.Windows.Forms.Panel();
            lblTotalOverdue = new System.Windows.Forms.Label();
            lblTotalFine = new System.Windows.Forms.Label();

            panelTop.SuspendLayout();
            panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOverdue).BeginInit();
            SuspendLayout();

            // 
            // panelTop
            // 
            panelTop.BackColor = System.Drawing.Color.FromArgb(255, 140, 0);
            panelTop.Controls.Add(lblTitle);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(800, 60);
            panelTop.TabIndex = 0;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(350, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📋 Báo cáo sách quá hạn";

            // 
            // dgvOverdue
            // 
            dgvOverdue.AllowUserToAddRows = false;
            dgvOverdue.AllowUserToDeleteRows = false;
            dgvOverdue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvOverdue.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            dgvOverdue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOverdue.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvOverdue.Location = new System.Drawing.Point(0, 60);
            dgvOverdue.Name = "dgvOverdue";
            dgvOverdue.ReadOnly = true;
            dgvOverdue.RowHeadersVisible = false;
            dgvOverdue.RowTemplate.Height = 28;
            dgvOverdue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvOverdue.TabIndex = 1;

            // 
            // panelBottom
            // 
            panelBottom.BackColor = System.Drawing.Color.White;
            panelBottom.Controls.Add(lblTotalOverdue);
            panelBottom.Controls.Add(lblTotalFine);
            panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            panelBottom.Location = new System.Drawing.Point(0, 460);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new System.Drawing.Size(800, 60);
            panelBottom.TabIndex = 2;

            // 
            // lblTotalOverdue
            // 
            lblTotalOverdue.AutoSize = true;
            lblTotalOverdue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblTotalOverdue.ForeColor = System.Drawing.Color.FromArgb(255, 140, 0);
            lblTotalOverdue.Location = new System.Drawing.Point(20, 18);
            lblTotalOverdue.Name = "lblTotalOverdue";
            lblTotalOverdue.Size = new System.Drawing.Size(180, 30);
            lblTotalOverdue.TabIndex = 0;
            lblTotalOverdue.Text = "Tổng sách quá hạn: 0";

            // 
            // lblTotalFine
            // 
            lblTotalFine.AutoSize = true;
            lblTotalFine.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblTotalFine.ForeColor = System.Drawing.Color.FromArgb(255, 140, 0);
            lblTotalFine.Location = new System.Drawing.Point(400, 18);
            lblTotalFine.Name = "lblTotalFine";
            lblTotalFine.Size = new System.Drawing.Size(180, 30);
            lblTotalFine.TabIndex = 1;
            lblTotalFine.Text = "Tổng tiền phạt: 0 VNĐ";

            // 
            // FormNotifications
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 520);
            Controls.Add(dgvOverdue);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Name = "FormNotifications";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Báo cáo sách quá hạn";
            Load += new System.EventHandler(this.FormNotifications_Load);

            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOverdue).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
