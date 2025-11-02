using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Library_Management_System.user
{
    public partial class FormRegister : Form
    {
        string connectionString = "server=127.0.0.1;port=3307;database=qltv;user=root;password=Huyviet1@;";

        public FormRegister()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirm = txtConfirm.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🚫 Chặn người dùng cố gắng đăng ký với tên "admin"
            if (username.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể đăng ký tài khoản Admin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Kiểm tra tài khoản đã tồn tại
                    string checkUser = "SELECT COUNT(*) FROM taikhoan WHERE username=@user";
                    MySqlCommand checkCmd = new MySqlCommand(checkUser, conn);
                    checkCmd.Parameters.AddWithValue("@user", username);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // ✅ Chỉ thêm tài khoản mới với role mặc định là User
                    string sql = "INSERT INTO taikhoan (username, password, role) VALUES (@user, @pass, 'User')";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Đăng ký thành công! Vui lòng quay lại đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối MySQL: " + ex.Message);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void FormRegister_Load(object sender, EventArgs e)
        {
            // Không cần làm gì
        }

    }
}
