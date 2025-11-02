using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace Library_Management_System.admin
{
    public partial class FormReports : Form
    {
        private string connectionString = "server=127.0.0.1;port=3307;database=qltv;user=root;password=Huyviet1@;";
        public FormReports()
        {
            InitializeComponent();
            LoadReportData();
        }

        private void LoadReportData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // -----------------------
                    // 1. Load dữ liệu vào DataGridView
                    // -----------------------
                    string query = @"
                        SELECT tb.id AS 'ID Thông Báo',
                               dg.HoTen AS 'Tên Độc Giả',
                               s.TenSach AS 'Tên Sách',
                               ms.NgayMuon AS 'Ngày Mượn',
                               ms.HanTra AS 'Hạn Trả',
                               tb.NgayTao AS 'Ngày Báo',
                               tb.TienPhat AS 'Tiền Phạt',
                               tb.TrangThai AS 'Trạng Thái'
                        FROM thongbao tb
                        INNER JOIN muon_sach ms ON tb.id_muon = ms.id
                        INNER JOIN sach s ON ms.id_sach = s.id
                        INNER JOIN docgia dg ON ms.id_docgia = dg.id;
                    ";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvReport.DataSource = dt;

                    // -----------------------
                    // 2. Tổng số người đang bị phạt (TienPhat > 0)
                    // -----------------------
                    string queryTotalUsers = @"
                        SELECT COUNT(DISTINCT dg.id) 
                        FROM thongbao tb
                        INNER JOIN muon_sach ms ON tb.id_muon = ms.id
                        INNER JOIN docgia dg ON ms.id_docgia = dg.id
                        WHERE tb.TienPhat > 0;
                    ";
                    MySqlCommand cmdUsers = new MySqlCommand(queryTotalUsers, conn);
                    int totalUsers = Convert.ToInt32(cmdUsers.ExecuteScalar());
                    lblTotalPenaltyUsers.Text = $"Tổng người đang bị phạt: {totalUsers}";

                    // -----------------------
                    // 3. Tổng tiền phạt
                    // -----------------------
                    string queryTotalMoney = "SELECT SUM(TienPhat) FROM thongbao;";
                    MySqlCommand cmdMoney = new MySqlCommand(queryTotalMoney, conn);
                    object result = cmdMoney.ExecuteScalar();
                    decimal totalMoney = result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                    lblTotalPenaltyMoney.Text = $"Tổng tiền phạt: {totalMoney}đ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message);
            }
        }
    }
}
