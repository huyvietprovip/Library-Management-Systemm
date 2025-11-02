using System;
using System.Drawing;
using System.Windows.Forms;
using Library_Management_System.admin;

namespace Library_Management_System.user
{
    public partial class FormUser : Form
    {
        private int currentUserId;   // id trong bảng taikhoan
        private int currentDocGiaId; // id_docgia liên kết với tài khoản

        public FormUser(int userId, int docGiaId)
        {
            InitializeComponent();
            currentUserId = userId;
            currentDocGiaId = docGiaId; // truyền xuống từ login
        }

        public FormUser()
        {
            InitializeComponent();
            currentUserId = 0;
            currentDocGiaId = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
            {
                LoadHomePage();
            }

            // Gán event sidebar
            btnHome.Click += BtnHome_Click;
            btnSearch.Click += BtnSearch_Click;
            btnMyBooks.Click += BtnMyBooks_Click;
            btnBorrowReturn.Click += BtnBorrowReturn_Click;
            btnNotifications.Click += BtnNotifications_Click;
            btnLogout.Click += BtnLogout_Click;
            btnProfile.Click += BtnProfile_Click;
        }

        private void BtnProfile_Click(object sender, EventArgs e)
        {
            if (currentUserId == 0)
            {
                MessageBox.Show("Tài khoản không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FormReaderProfile frm = new FormReaderProfile(currentUserId);
            LoadFormInPanel(frm);
            panelSelected.Top = btnProfile.Top;
        }

        private void LoadFormInPanel(Form frm)
        {
            panelMain.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            panelMain.Controls.Add(frm);
            panelMain.Tag = frm;
            frm.Show();
        }

        private void LoadHomePage()
        {
            panelMain.Controls.Clear();
            FlowLayoutPanel flowBooks = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                Padding = new Padding(20),
                BackColor = Color.WhiteSmoke
            };

            string[] bookNames = { "Dế Mèn Phiêu Lưu Ký", "Lập Trình Java Cơ Bản", "Clean Code", "Harry Potter", "Sherlock Holmes" };
            Image[] bookImages = {
                Properties.Resources.de_men,
                Properties.Resources.java,
                Properties.Resources.cleancode,
                Properties.Resources.hp1,
                Properties.Resources.holmes
            };

            for (int i = 0; i < bookNames.Length; i++)
            {
                Panel pnlBook = new Panel
                {
                    Size = new Size(140, 180),
                    Margin = new Padding(15),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                PictureBox pbBook = new PictureBox
                {
                    Size = new Size(120, 120),
                    Location = new Point(10, 10),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Cursor = Cursors.Hand,
                    Image = bookImages[i]
                };

                pbBook.Click += (s, e) =>
                {
                    LoadFormInPanel(new FormBorrowReturn(currentDocGiaId)); // 🔹 truyền id_docgia
                    panelSelected.Top = btnBorrowReturn.Top;
                };

                Label lblBook = new Label
                {
                    Text = bookNames[i],
                    Dock = DockStyle.Bottom,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.FromArgb(255, 140, 0)
                };

                pnlBook.Controls.Add(pbBook);
                pnlBook.Controls.Add(lblBook);
                flowBooks.Controls.Add(pnlBook);
            }

            panelMain.Controls.Add(flowBooks);
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            LoadHomePage();
            panelSelected.Top = btnHome.Top;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new FormSearchBook(currentDocGiaId)); // 🔹 fix lỗi thiếu tham số
            panelSelected.Top = btnSearch.Top;
        }

        private void BtnMyBooks_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new FormMyBooks(currentDocGiaId));
            panelSelected.Top = btnMyBooks.Top;
        }

        private void BtnBorrowReturn_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new FormBorrowReturn(currentDocGiaId));
            panelSelected.Top = btnBorrowReturn.Top;
        }

        private void BtnNotifications_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new FormNotifications(currentDocGiaId));
            panelSelected.Top = btnNotifications.Top;
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Exit();
        }
    }
}
