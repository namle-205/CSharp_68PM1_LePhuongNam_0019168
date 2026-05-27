using System;
using System.Windows.Forms;

namespace CSharp_68PM1_LePhuongNam_0019168
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string emailSinhVien = "namty2005@gmail.com";
            string mssv = "0019168";

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == emailSinhVien && password == mssv)
            {
                // Khởi tạo database khi đăng nhập thành công
                DatabaseHelper.InitializeDatabase();

                MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                FormMain fMain = new FormMain();
                fMain.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Đăng nhập thất bại! Vui lòng kiểm tra lại.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblUsername_Click(object sender, EventArgs e) { }
    }
}