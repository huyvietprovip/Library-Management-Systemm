using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Library_Management_System.admin
{
    public partial class FormBooks : Form
    {
        private string connectionString = "server=127.0.0.1;port=3307;database=qltv;user=root;password=Huyviet1@;";

        public FormBooks()
        {
            InitializeComponent();

            LoadBooks();

            dgvBooks.CellClick += DgvBooks_CellClick;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
        }

        private void LoadBooks()
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT s.id, s.TenSach, t.TenTacGia, c.TenTheLoai, s.NamXuatBan, s.SoLuong
                        FROM sach s
                        LEFT JOIN tacgia t ON s.id_tacgia = t.id
                        LEFT JOIN theloai c ON s.id_theloai = c.id";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvBooks.DataSource = dt;

                    dgvBooks.Columns["id"].Visible = false;

                    dgvBooks.Columns["TenSach"].HeaderText = "Tên sách";
                    dgvBooks.Columns["TenTacGia"].HeaderText = "Tác giả";
                    dgvBooks.Columns["TenTheLoai"].HeaderText = "Thể loại";
                    dgvBooks.Columns["NamXuatBan"].HeaderText = "Năm XB";
                    dgvBooks.Columns["SoLuong"].HeaderText = "Số lượng";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load sách: " + ex.Message);
            }
        }

        private void DgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvBooks.Rows[e.RowIndex];
                txtName.Text = row.Cells["TenSach"].Value.ToString();
                txtAuthor.Text = row.Cells["TenTacGia"].Value.ToString();
                txtCategory.Text = row.Cells["TenTheLoai"].Value.ToString();
                txtYear.Text = row.Cells["NamXuatBan"].Value.ToString();
                txtQuantity.Text = row.Cells["SoLuong"].Value.ToString();
            }
        }

        // Lấy hoặc tạo tác giả
        private int GetAuthorId(string authorName, MySqlConnection conn)
        {
            MySqlCommand cmd = new MySqlCommand("SELECT id FROM tacgia WHERE TenTacGia=@name", conn);
            cmd.Parameters.AddWithValue("@name", authorName);
            object result = cmd.ExecuteScalar();
            if (result != null) return Convert.ToInt32(result);

            cmd = new MySqlCommand("INSERT INTO tacgia (TenTacGia) VALUES (@name); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@name", authorName);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // Lấy hoặc tạo thể loại
        private int GetCategoryId(string categoryName, MySqlConnection conn)
        {
            MySqlCommand cmd = new MySqlCommand("SELECT id FROM theloai WHERE TenTheLoai=@name", conn);
            cmd.Parameters.AddWithValue("@name", categoryName);
            object result = cmd.ExecuteScalar();
            if (result != null) return Convert.ToInt32(result);

            cmd = new MySqlCommand("INSERT INTO theloai (TenTheLoai) VALUES (@name); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@name", categoryName);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    int authorId = GetAuthorId(txtAuthor.Text.Trim(), conn);
                    int categoryId = GetCategoryId(txtCategory.Text.Trim(), conn);

                    string sql = @"INSERT INTO sach (TenSach, id_tacgia, id_theloai, NamXuatBan, SoLuong)
                                   VALUES (@name, @author, @cat, @year, @qty)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@author", authorId);
                    cmd.Parameters.AddWithValue("@cat", categoryId);
                    cmd.Parameters.AddWithValue("@year", txtYear.Text.Trim());
                    cmd.Parameters.AddWithValue("@qty", txtQuantity.Text.Trim());
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm sách thành công!");
                    LoadBooks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sách: " + ex.Message);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvBooks.CurrentRow.Cells["id"].Value);

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    int authorId = GetAuthorId(txtAuthor.Text.Trim(), conn);
                    int categoryId = GetCategoryId(txtCategory.Text.Trim(), conn);

                    string sql = @"UPDATE sach
                                   SET TenSach=@name, id_tacgia=@author, id_theloai=@cat, NamXuatBan=@year, SoLuong=@qty
                                   WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@author", authorId);
                    cmd.Parameters.AddWithValue("@cat", categoryId);
                    cmd.Parameters.AddWithValue("@year", txtYear.Text.Trim());
                    cmd.Parameters.AddWithValue("@qty", txtQuantity.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Sửa sách thành công!");
                    LoadBooks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa sách: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvBooks.CurrentRow.Cells["id"].Value);
            var confirm = MessageBox.Show("Bạn có chắc muốn xóa sách này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM sach WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Xóa sách thành công!");
                    LoadBooks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa sách: " + ex.Message);
            }
        }
    }
}
