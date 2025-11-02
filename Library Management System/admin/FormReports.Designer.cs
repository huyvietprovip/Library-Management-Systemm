using System.Windows.Forms;

namespace Library_Management_System.admin
{
    partial class FormReports : Form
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
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTotalPenaltyUsers = new System.Windows.Forms.Label();
            this.lblTotalPenaltyMoney = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblTitle.Location = new System.Drawing.Point(25, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "BÁO CÁO / THỐNG KÊ PHẠT";
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Location = new System.Drawing.Point(25, 80);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.RowTemplate.Height = 28;
            this.dgvReport.Size = new System.Drawing.Size(830, 380);
            this.dgvReport.TabIndex = 1;
            // 
            // lblTotalPenaltyUsers
            // 
            this.lblTotalPenaltyUsers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalPenaltyUsers.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalPenaltyUsers.Location = new System.Drawing.Point(25, 480);
            this.lblTotalPenaltyUsers.Name = "lblTotalPenaltyUsers";
            this.lblTotalPenaltyUsers.Size = new System.Drawing.Size(350, 30);
            this.lblTotalPenaltyUsers.TabIndex = 2;
            this.lblTotalPenaltyUsers.Text = "Tổng người đang bị phạt: --";
            // 
            // lblTotalPenaltyMoney
            // 
            this.lblTotalPenaltyMoney.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalPenaltyMoney.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalPenaltyMoney.Location = new System.Drawing.Point(400, 480);
            this.lblTotalPenaltyMoney.Name = "lblTotalPenaltyMoney";
            this.lblTotalPenaltyMoney.Size = new System.Drawing.Size(400, 30);
            this.lblTotalPenaltyMoney.TabIndex = 3;
            this.lblTotalPenaltyMoney.Text = "Tổng tiền phạt: --";
            // 
            // FormReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(880, 530);
            this.Controls.Add(this.lblTotalPenaltyMoney);
            this.Controls.Add(this.lblTotalPenaltyUsers);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormReport";
            this.Text = "FormReport";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTotalPenaltyUsers;
        private System.Windows.Forms.Label lblTotalPenaltyMoney;
    }
}
