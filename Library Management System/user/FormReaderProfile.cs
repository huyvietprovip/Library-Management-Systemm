using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Library_Management_System.user
{
    public partial class FormReaderProfile : Form
    {
        private int currentUserId;
        private string connectionString = "server=127.0.0.1;port=3307;database=qltv;user=root;password=Huyviet1@;";

        public FormReaderProfile(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            this.Load += FormReaderProfile_Load;
            btnSave.Click += BtnSave_Click;
        }

        private void FormReaderProfile_Load(object sender, EventArgs e)
        {
            if (currentUserId == 0)
            {
                MessageBox.Show("Tài khoản không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            LoadUserInfo();
        }

        private void LoadUserInfo()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT t.username, d.HoTen, d.GioiTinh, d.Email, d.SoDienThoai, d.DiaChi
                        FROM taikhoan t
                        LEFT JOIN docgia d ON t.id_docgia = d.id
                        WHERE t.id=@id";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", currentUserId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblUsername.Text = reader["username"].ToString();
                            txtFullName.Text = reader["HoTen"] != DBNull.Value ? reader["HoTen"].ToString() : "";
                            cboGender.SelectedItem = reader["GioiTinh"] != DBNull.Value ? reader["GioiTinh"].ToString() : null;
                            txtEmail.Text = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "";
                            txtPhone.Text = reader["SoDienThoai"] != DBNull.Value ? reader["SoDienThoai"].ToString() : "";
                            txtAddress.Text = reader["DiaChi"] != DBNull.Value ? reader["DiaChi"].ToString() : "";
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy thông tin người dùng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            this.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối MySQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra id_docgia
                    string checkSql = "SELECT id_docgia FROM taikhoan WHERE id=@userId";
                    MySqlCommand checkCmd = new MySqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@userId", currentUserId);
                    object idDocGiaObj = checkCmd.ExecuteScalar();

                    int idDocGia;
                    if (idDocGiaObj == DBNull.Value || idDocGiaObj == null)
                    {
                        // Insert mới
                        string insertSql = @"INSERT INTO docgia (HoTen, GioiTinh, Email, SoDienThoai, DiaChi)
                                             VALUES (@HoTen, @GioiTinh, @Email, @SoDienThoai, @DiaChi);
                                             SELECT LAST_INSERT_ID();";
                        MySqlCommand insertCmd = new MySqlCommand(insertSql, conn);
                        insertCmd.Parameters.AddWithValue("@HoTen", txtFullName.Text);
                        insertCmd.Parameters.AddWithValue("@GioiTinh", cboGender.SelectedItem?.ToString());
                        insertCmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        insertCmd.Parameters.AddWithValue("@SoDienThoai", txtPhone.Text);
                        insertCmd.Parameters.AddWithValue("@DiaChi", txtAddress.Text);

                        idDocGia = Convert.ToInt32(insertCmd.ExecuteScalar());

                        // Update id_docgia vào taikhoan
                        string updateTkSql = "UPDATE taikhoan SET id_docgia=@idDocGia WHERE id=@userId";
                        MySqlCommand updateTkCmd = new MySqlCommand(updateTkSql, conn);
                        updateTkCmd.Parameters.AddWithValue("@idDocGia", idDocGia);
                        updateTkCmd.Parameters.AddWithValue("@userId", currentUserId);
                        updateTkCmd.ExecuteNonQuery();
                    }
                    else
                    {
                        // Update
                        idDocGia = Convert.ToInt32(idDocGiaObj);
                        string updateSql = @"UPDATE docgia
                                             SET HoTen=@HoTen, GioiTinh=@GioiTinh, Email=@Email, 
                                                 SoDienThoai=@SoDienThoai, DiaChi=@DiaChi
                                             WHERE id=@idDocGia";
                        MySqlCommand updateCmd = new MySqlCommand(updateSql, conn);
                        updateCmd.Parameters.AddWithValue("@HoTen", txtFullName.Text);
                        updateCmd.Parameters.AddWithValue("@GioiTinh", cboGender.SelectedItem?.ToString());
                        updateCmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        updateCmd.Parameters.AddWithValue("@SoDienThoai", txtPhone.Text);
                        updateCmd.Parameters.AddWithValue("@DiaChi", txtAddress.Text);
                        updateCmd.Parameters.AddWithValue("@idDocGia", idDocGia);
                        updateCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Cập nhật thông tin thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu thông tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
