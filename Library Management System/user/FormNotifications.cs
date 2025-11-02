using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Library_Management_System.user
{
    public partial class FormNotifications : Form
    {
        private string connectionString = "server=127.0.0.1;port=3307;database=qltv;user=root;password=Huyviet1@;";
        private int currentDocGiaId;

        public FormNotifications(int docGiaId)
        {
            InitializeComponent();
            currentDocGiaId = docGiaId;
            this.Load += FormNotifications_Load;
        }

        private void FormNotifications_Load(object sender, EventArgs e)
        {
            LoadOverdueReport();
        }

        private void LoadOverdueReport()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
SELECT 
    s.TenSach AS 'Tên sách',
    ms.NgayMuon AS 'Ngày mượn',
    ms.HanTra AS 'Hạn trả',
    ts.NgayTra AS 'Ngày trả thực tế',
    CASE WHEN ts.NgayTra > ms.HanTra THEN DATEDIFF(ts.NgayTra, ms.HanTra) ELSE 0 END AS 'Số ngày trễ',
    CASE WHEN ts.NgayTra > ms.HanTra THEN DATEDIFF(ts.NgayTra, ms.HanTra) * 2000 ELSE 0 END AS 'Tiền phạt (VNĐ)'
FROM muon_sach ms
JOIN sach s ON ms.id_sach = s.id
LEFT JOIN tra_sach ts ON ts.id_muon = ms.id
WHERE ms.id_docgia = @docgia
ORDER BY ts.NgayTra DESC;
";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@docgia", currentDocGiaId);
                    new MySqlDataAdapter(cmd).Fill(dt);
                }
            }

            dgvOverdue.DataSource = dt;
            dgvOverdue.ClearSelection();

            int totalOverdue = dt.AsEnumerable().Count(r => r["Số ngày trễ"] != DBNull.Value && Convert.ToInt32(r["Số ngày trễ"]) > 0);
            int totalFine = dt.AsEnumerable().Where(r => r["Tiền phạt (VNĐ)"] != DBNull.Value).Sum(r => Convert.ToInt32(r["Tiền phạt (VNĐ)"]));

            lblTotalOverdue.Text = $"Tổng sách quá hạn: {totalOverdue}";
            lblTotalFine.Text = $"Tổng tiền phạt: {totalFine} VNĐ";
        }
    }
}
