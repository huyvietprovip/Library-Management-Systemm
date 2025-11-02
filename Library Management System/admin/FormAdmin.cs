using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Library_Management_System.admin
{
    public partial class FormAdmin : Form
    {
        private string connectionString = "server=127.0.0.1;port=3307;database=qltv;user=root;password=Huyviet1@;";

        public FormAdmin()
        {
            InitializeComponent();
            // Gắn event cho các nút
            btnHome.Click += BtnHome_Click;
            btnBooks.Click += BtnBooks_Click;
            btnAccount.Click += BtnAccount_Click;
            btnReport.Click += BtnReport_Click;
            btnLogout.Click += BtnLogout_Click;

            // Load dashboard khi mở form
            this.Load += FormAdmin_Load;
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Tổng sách
                    MySqlCommand cmdBooks = new MySqlCommand("SELECT COUNT(*) FROM sach;", conn);
                    lblBookCount.Text = cmdBooks.ExecuteScalar().ToString();

                    // Tổng tác giả
                    MySqlCommand cmdAuthors = new MySqlCommand("SELECT COUNT(DISTINCT id_tacgia) FROM sach;", conn);
                    lblAuthorCount.Text = cmdAuthors.ExecuteScalar().ToString();

                    // Tổng thể loại
                    MySqlCommand cmdGenres = new MySqlCommand("SELECT COUNT(DISTINCT id_theloai) FROM sach;", conn);
                    lblGenreCount.Text = cmdGenres.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu thống kê: " + ex.Message);
            }
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(cardBook);
            panelMain.Controls.Add(cardAuthor);
            panelMain.Controls.Add(cardGenre);
            LoadDashboardData();
        }

        private void BtnBooks_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormBooks f = new FormBooks();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            panelMain.Controls.Add(f);
            f.Show();
        }

        private void BtnAccount_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormReaders f = new FormReaders();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            panelMain.Controls.Add(f);
            f.Show();
        }

        private void BtnReport_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormReports f = new FormReports();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            panelMain.Controls.Add(f);
            f.Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
