using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Library_Management_System.user
{
    public partial class FormSearchBook : Form
    {
        private int currentDocGiaId;
        string connectionString = "server=127.0.0.1;port=3307;database=qltv;user=root;password=Huyviet1@;";
        DataTable dtBooks = new DataTable();

        public FormSearchBook(int docGiaId)
        {
            InitializeComponent();
            currentDocGiaId = docGiaId;

            this.Load += FormSearchBook_Load;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            btnDetails.Click += BtnDetails_Click;
        }

        private void FormSearchBook_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void LoadBooks(string keyword = "")
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
SELECT 
    s.id AS 'id',
    s.TenSach AS 'Tên sách',
    tg.TenTacGia AS 'Tác giả',
    tl.TenTheLoai AS 'Thể loại',
    s.SoLuong AS 'Số lượng'
FROM sach s
LEFT JOIN tacgia tg ON s.id_tacgia = tg.id
LEFT JOIN theloai tl ON s.id_theloai = tl.id
";

                if (!string.IsNullOrEmpty(keyword))
                    query += " WHERE s.TenSach LIKE @kw";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(keyword))
                        cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    dtBooks.Clear();
                    new MySqlDataAdapter(cmd).Fill(dtBooks);
                    dgvBooks.DataSource = dtBooks;
                    dgvBooks.ClearSelection();
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string filter = txtSearch.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(filter))
                dgvBooks.DataSource = dtBooks;
            else
                LoadBooks(filter);
        }

        private void BtnDetails_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null)
            {
                MessageBox.Show("Chọn sách để mượn!");
                return;
            }

            int id_sach = Convert.ToInt32(dgvBooks.CurrentRow.Cells["id"].Value);

            // 🔹 Mở FormBorrowReturn truyền đúng docGiaId
            FormBorrowReturn frmBorrow = new FormBorrowReturn(currentDocGiaId);
            frmBorrow.SelectBookById(id_sach);
            frmBorrow.ShowDialog();
        }
    }
}
