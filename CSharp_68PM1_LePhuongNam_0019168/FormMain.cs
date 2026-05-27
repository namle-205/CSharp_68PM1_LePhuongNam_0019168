using System;
using System.Windows.Forms;

namespace CSharp_68PM1_LePhuongNam_0019168
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void menuSinhVien_Click(object sender, EventArgs e)
        {
            FormSinhVien f = new FormSinhVien();
            f.ShowDialog();
        }

        private void menuLopHoc_Click(object sender, EventArgs e)
        {
            FormLopHoc f = new FormLopHoc();
            f.ShowDialog();
        }

        private void menuDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}