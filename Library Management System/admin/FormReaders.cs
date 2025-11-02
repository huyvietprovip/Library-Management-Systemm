using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Library_Management_System.admin
{
    public partial class FormReaders : Form
    {
        // Chuỗi kết nối tới MySQL
        private string connectionString = "server=127.0.0.1;port=3307;database=qltv;user=root;password=Huyviet1@;";

        private int selectedReaderId = -1; 
        public FormReaders()
        {
            InitializeComponent();
            LoadReaders();
            dgvReaders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReaders.MultiSelect = false;
            dgvReaders.ReadOnly = true;

            // Xử lý sự kiện click row
            dgvReaders.CellClick += DgvReaders_CellClick;

            // Xử lý nút Sửa
            btnEdit.Click += BtnEdit_Click;

            // Xử lý nút Xóa
            btnDelete.Click += BtnDelete_Click;

            // Nút Thêm không dùng → ẩn
           // btnAdd.Visible = false;
        }

        private void LoadReaders()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT id, HoTen, GioiTinh, DiaChi, SoDienThoai, Email 
                                     FROM docgia ORDER BY HoTen";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvReaders.DataSource = dt;

                    // Cập nhật tổng số độc giả
                    lblTotal.Text = $"Tổng số độc giả: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách độc giả: " + ex.Message);
            }
        }

        private void DgvReaders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvReaders.Rows[e.RowIndex];
                selectedReaderId = Convert.ToInt32(row.Cells["id"].Value);
                txtName.Text = row.Cells["HoTen"].Value.ToString();
                cboGender.SelectedItem = row.Cells["GioiTinh"].Value.ToString();
                txtAddress.Text = row.Cells["DiaChi"].Value.ToString();
                txtPhone.Text = row.Cells["SoDienThoai"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedReaderId == -1)
            {
                MessageBox.Show("Vui lòng chọn một độc giả để sửa.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE docgia 
                                     SET HoTen=@HoTen, GioiTinh=@GioiTinh, DiaChi=@DiaChi, 
                                         SoDienThoai=@SoDienThoai, Email=@Email
                                     WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@HoTen", txtName.Text);
                    cmd.Parameters.AddWithValue("@GioiTinh", cboGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@DiaChi", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@SoDienThoai", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@id", selectedReaderId);

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Cập nhật thành công!");
                        LoadReaders();
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật thất bại.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedReaderId == -1)
            {
                MessageBox.Show("Vui lòng chọn một độc giả để xóa.");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa độc giả này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM docgia WHERE id=@id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", selectedReaderId);
                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Xóa thành công!");
                            selectedReaderId = -1;
                            txtName.Clear();
                            cboGender.SelectedIndex = -1;
                            txtAddress.Clear();
                            txtPhone.Clear();
                            txtEmail.Clear();
                            LoadReaders();
                        }
                        else
                        {
                            MessageBox.Show("Xóa thất bại.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }
    }
}
