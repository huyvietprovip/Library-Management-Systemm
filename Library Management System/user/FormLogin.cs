using Library_Management_System.user;
using Library_Management_System.admin;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace Library_Management_System.user
{
    public partial class FormLogin : Form
    {
        string connectionString = "server=127.0.0.1;port=3307;database=qltv;user=root;password=Huyviet1@;";

        public FormLogin()
        {
            InitializeComponent();
            this.Load += FormLogin_Load;

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
            btnExit.Click += BtnExit_Click;
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            cbRole.Items.Clear();
            cbRole.Items.Add("Admin");
            cbRole.Items.Add("User");
            cbRole.SelectedIndex = -1;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string selectedRole = cbRole.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(selectedRole))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string sql = "SELECT id, role, id_docgia FROM taikhoan WHERE username=@user AND password=@pass";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int userId = Convert.ToInt32(reader["id"]);
                        string roleInDB = reader["role"].ToString();
                        int idDocGia = reader["id_docgia"] != DBNull.Value ? Convert.ToInt32(reader["id_docgia"]) : 0;

                        // Kiểm tra role
                        if (!roleInDB.Equals(selectedRole, StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show($"Tài khoản này không có quyền đăng nhập với vai trò {selectedRole}!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        MessageBox.Show($"Đăng nhập thành công ({roleInDB})", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Hide();

                        if (roleInDB.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                        {
                            FormAdmin frmAdmin = new FormAdmin();
                            frmAdmin.ShowDialog();
                        }
                        else if (roleInDB.Equals("User", StringComparison.OrdinalIgnoreCase))
                        {
                            FormUser frmUser = new FormUser(userId, idDocGia);
                            frmUser.ShowDialog();
                        }

                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối MySQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            FormRegister frm = new FormRegister();
            frm.ShowDialog();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
