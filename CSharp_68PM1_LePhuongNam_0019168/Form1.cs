using System;
using System.Windows.Forms;

namespace CSharp_68PM1_LePhuongNam_0019168
{
    public partial class Form1 : Form
    {
        // Hàm khởi tạo bắt buộc để dựng giao diện từ file Designer lên màn hình
        public Form1()
        {
            InitializeComponent();
        }

        // Sự kiện click của nút Đăng nhập
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Thay bằng thông tin tài khoản mẫu của bạn
            string emailSinhVien = "namty2005@gmail.com";
            string mssv = "0019168";

            // Lấy dữ liệu từ 2 ô TextBox mà bạn đã kéo thả
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Kiểm tra điều kiện đăng nhập
            if (username == emailSinhVien && password == mssv)
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Đăng nhập thất bại! Vui lòng kiểm tra lại.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cần thêm hàm trống này vì trong file Designer của bạn đang có liên kết sự kiện Click cho lblUsername
        private void lblUsername_Click(object sender, EventArgs e)
        {
            // Có thể để trống hoặc viết xử lý nếu muốn
        }
    }
}