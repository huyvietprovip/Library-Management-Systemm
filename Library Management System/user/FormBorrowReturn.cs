using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Library_Management_System.user
{
    public partial class FormBorrowReturn : Form
    {
        public FormMyBooks OwnerMyBooksForm { get; set; } // để refresh FormMyBooks
        private string connectionString = "server=127.0.0.1;port=3307;database=qltv;user=root;password=Huyviet1@;";
        private int currentDocGiaId; // 🔹 id độc giả hiện tại

        // 🔹 Constructor nhận id_docgia
        public FormBorrowReturn(int docGiaId)
        {
            InitializeComponent();
            currentDocGiaId = docGiaId;

            this.Load += FormBorrowReturn_Load;
            btnBorrow.Click += BtnBorrow_Click;
            btnReturn.Click += BtnReturn_Click;
            btnRenew.Click += BtnRenew_Click;

            if (!DesignMode)
            {
                LoadAvailableBooks();
                LoadBorrowedBooks();
            }
        }

        public void LoadAvailableBooks(string keyword = "")
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT s.id, s.TenSach AS `Tên sách`, COALESCE(tg.TenTacGia,'') AS `Tác giả`, 
                           COALESCE(tl.TenTheLoai,'') AS `Thể loại`, s.SoLuong AS `Số lượng`
                    FROM sach s
                    LEFT JOIN tacgia tg ON s.id_tacgia = tg.id
                    LEFT JOIN theloai tl ON s.id_theloai = tl.id
                    WHERE s.SoLuong > 0";
                if (!string.IsNullOrWhiteSpace(keyword))
                    query += " AND s.TenSach LIKE @kw";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (!string.IsNullOrWhiteSpace(keyword))
                        cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    new MySqlDataAdapter(cmd).Fill(dt);
                }
            }
            dgvAvailableBooks.DataSource = dt;
            dgvAvailableBooks.ClearSelection();
        }

        public void LoadBorrowedBooks()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT m.id, s.TenSach AS `Tên sách`, m.NgayMuon AS `Ngày mượn`, m.HanTra AS `Hạn trả`
                    FROM muon_sach m
                    JOIN sach s ON m.id_sach = s.id
                    WHERE m.id_docgia = @docgia
                      AND m.id NOT IN (SELECT id_muon FROM tra_sach)
                    ORDER BY m.NgayMuon DESC";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@docgia", currentDocGiaId);
                    new MySqlDataAdapter(cmd).Fill(dt);
                }
            }
            dgvBorrowedBooks.DataSource = dt;
            dgvBorrowedBooks.ClearSelection();
        }

        private void RefreshOwner() => OwnerMyBooksForm?.RefreshData();

        private void BtnBorrow_Click(object sender, EventArgs e)
        {
            if (dgvAvailableBooks.SelectedRows.Count == 0) return;
            int id_sach = Convert.ToInt32(dgvAvailableBooks.SelectedRows[0].Cells["id"].Value);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string updateQty = "UPDATE sach SET SoLuong = SoLuong - 1 WHERE id = @id AND SoLuong > 0";
                        using (var cmd = new MySqlCommand(updateQty, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@id", id_sach);
                            if (cmd.ExecuteNonQuery() == 0) { trans.Rollback(); return; }
                        }

                        string insertMuon = "INSERT INTO muon_sach (id_docgia, id_sach, NgayMuon, HanTra) VALUES (@id_docgia, @id_sach, CURDATE(), DATE_ADD(CURDATE(), INTERVAL 7 DAY))";
                        using (var cmd = new MySqlCommand(insertMuon, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@id_docgia", currentDocGiaId);
                            cmd.Parameters.AddWithValue("@id_sach", id_sach);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                        LoadAvailableBooks();
                        LoadBorrowedBooks();
                        RefreshOwner();
                    }
                    catch { trans.Rollback(); }
                }
            }
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            if (dgvBorrowedBooks.SelectedRows.Count == 0) return;
            int id_muon = Convert.ToInt32(dgvBorrowedBooks.SelectedRows[0].Cells["id"].Value);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        int id_sach = 0;
                        DateTime hanTra;
                        using (var cmd = new MySqlCommand("SELECT id_sach, HanTra FROM muon_sach WHERE id = @id_muon", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@id_muon", id_muon);
                            using (var reader = cmd.ExecuteReader())
                            {
                                reader.Read();
                                id_sach = Convert.ToInt32(reader["id_sach"]);
                                hanTra = Convert.ToDateTime(reader["HanTra"]);
                            }
                        }

                        int daysLate = (DateTime.Today - hanTra.Date).Days;
                        decimal fine = daysLate > 0 ? daysLate * 2000m : 0;

                        using (var cmd = new MySqlCommand("INSERT INTO tra_sach (id_muon, NgayTra, TienPhat, GhiChu) VALUES (@id_muon, CURDATE(), @tien, @ghichu)", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@id_muon", id_muon);
                            cmd.Parameters.AddWithValue("@tien", fine);
                            cmd.Parameters.AddWithValue("@ghichu", daysLate > 0 ? $"Trễ {daysLate} ngày" : "Đúng hạn");
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new MySqlCommand("UPDATE sach SET SoLuong = SoLuong + 1 WHERE id = @id_sach", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@id_sach", id_sach);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                        LoadAvailableBooks();
                        LoadBorrowedBooks();
                        RefreshOwner();
                    }
                    catch { trans.Rollback(); }
                }
            }
        }

        private void BtnRenew_Click(object sender, EventArgs e)
        {
            if (dgvBorrowedBooks.SelectedRows.Count == 0) return;
            int id_muon = Convert.ToInt32(dgvBorrowedBooks.SelectedRows[0].Cells["id"].Value);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE muon_sach SET HanTra = DATE_ADD(HanTra, INTERVAL 7 DAY) WHERE id = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id_muon);
                    cmd.ExecuteNonQuery();
                }
                LoadBorrowedBooks();
                RefreshOwner();
            }
        }

        private void FormBorrowReturn_Load(object sender, EventArgs e) { }

        public void SelectBookById(int id_sach)
        {
            if (dgvAvailableBooks.Rows.Count == 0) return;
            foreach (DataGridViewRow row in dgvAvailableBooks.Rows)
            {
                if (row.Cells["id"].Value != null && Convert.ToInt32(row.Cells["id"].Value) == id_sach)
                {
                    row.Selected = true;
                    dgvAvailableBooks.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }
    }
}
