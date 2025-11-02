using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Library_Management_System.user
{
    public partial class FormMyBooks : Form
    {
        string connectionString = "server=127.0.0.1;port=3307;database=qltv;user=root;password=Huyviet1@;";
        int currentUserId; // sẽ được gán khi tạo form

        // Constructor mới
        public FormMyBooks(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            this.Load += FormMyBooks_Load;
        }

        // Constructor cũ nếu muốn giữ (không khuyến khích)
        public FormMyBooks()
        {
            InitializeComponent();
            this.Load += FormMyBooks_Load;
        }

        private void FormMyBooks_Load(object sender, EventArgs e)
        {
            LoadMyBooks();
        }

        public void RefreshData()
        {
            LoadMyBooks();
        }

        private void LoadMyBooks()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                SELECT 
                    s.TenSach AS `Tên sách`,
                    COALESCE(tg.TenTacGia, '') AS `Tác giả`,
                    COALESCE(tl.TenTheLoai, '') AS `Thể loại`,
                    m.NgayMuon AS `Ngày mượn`,
                    t.NgayTra AS `Ngày trả`,
                    CASE 
                        WHEN t.id_muon IS NULL THEN 'Đang mượn'
                        ELSE 'Đã trả'
                    END AS `Trạng thái`
                FROM muon_sach m
                JOIN sach s ON m.id_sach = s.id
                LEFT JOIN tacgia tg ON s.id_tacgia = tg.id
                LEFT JOIN theloai tl ON s.id_theloai = tl.id
                LEFT JOIN tra_sach t ON m.id = t.id_muon
                WHERE m.id_docgia = @docgia
                ORDER BY m.NgayMuon DESC;
            ";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@docgia", currentUserId);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            dgvMyBooks.DataSource = dt;
            dgvMyBooks.ClearSelection();
        }
    }

}
