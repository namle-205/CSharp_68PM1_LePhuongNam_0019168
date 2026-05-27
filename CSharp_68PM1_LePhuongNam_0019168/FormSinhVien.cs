using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CSharp_68PM1_LePhuongNam_0019168
{
    public partial class FormSinhVien : Form
    {
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalRecords = 0;
        private string searchKeyword = "";

        public FormSinhVien()
        {
            InitializeComponent();
            cboGioiTinh.SelectedIndex = 0;
            LoadLopHocComboBox();
            LoadData();
        }

        private void LoadLopHocComboBox()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT MaLop, TenLop FROM LopHoc ORDER BY MaLop";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboLop.Items.Clear();
                    foreach (DataRow row in dt.Rows)
                    {
                        cboLop.Items.Add(new LopItem
                        {
                            Display = $"{row["MaLop"]} \u2013 {row["TenLop"]}",
                            Value = row["MaLop"].ToString()
                        });
                    }
                    cboLop.DisplayMember = "Display";
                    cboLop.ValueMember = "Value";
                    if (cboLop.Items.Count > 0)
                        cboLop.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách lớp: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string countSql = @"SELECT COUNT(*) FROM SinhVien 
                        WHERE HoVaTen LIKE @kw OR MaLop LIKE @kw 
                        OR CAST(MaSV AS NVARCHAR) LIKE @kw";
                    SqlCommand countCmd = new SqlCommand(countSql, conn);
                    countCmd.Parameters.AddWithValue("@kw", "%" + searchKeyword + "%");
                    totalRecords = (int)countCmd.ExecuteScalar();

                    int offset = (currentPage - 1) * pageSize;
                    string sql = @"
                        SELECT 
                            ROW_NUMBER() OVER (ORDER BY MaSV) AS [Mã SV],
                            MaSV,
                            HoVaTen AS [Họ và Tên],
                            GioiTinh AS [Giới Tính],
                            FORMAT(NgaySinh, 'dd/MM/yyyy') AS [Ngày Sinh],
                            MaLop AS [Lớp]
                        FROM SinhVien
                        WHERE HoVaTen LIKE @kw OR MaLop LIKE @kw
                           OR CAST(MaSV AS NVARCHAR) LIKE @kw
                        ORDER BY MaSV
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@kw", "%" + searchKeyword + "%");
                    cmd.Parameters.AddWithValue("@offset", offset);
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSinhVien.DataSource = dt;

                    // Ẩn cột MaSV (dùng nội bộ)
                    if (dgvSinhVien.Columns["MaSV"] != null)
                        dgvSinhVien.Columns["MaSV"].Visible = false;

                    // Căn chỉnh cột
                    if (dgvSinhVien.Columns["Mã SV"] != null)
                    {
                        dgvSinhVien.Columns["Mã SV"].Width = 60;
                        dgvSinhVien.Columns["Mã SV"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    if (dgvSinhVien.Columns["Giới Tính"] != null)
                    {
                        dgvSinhVien.Columns["Giới Tính"].Width = 80;
                        dgvSinhVien.Columns["Giới Tính"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    if (dgvSinhVien.Columns["Ngày Sinh"] != null)
                    {
                        dgvSinhVien.Columns["Ngày Sinh"].Width = 100;
                        dgvSinhVien.Columns["Ngày Sinh"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    if (dgvSinhVien.Columns["Lớp"] != null)
                    {
                        dgvSinhVien.Columns["Lớp"].Width = 80;
                        dgvSinhVien.Columns["Lớp"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                    if (totalPages == 0) totalPages = 1;
                    lblPage.Text = $"Trang {currentPage}/{totalPages}  |  {totalRecords} bản ghi";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboLop.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn lớp!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"INSERT INTO SinhVien (HoVaTen, GioiTinh, NgaySinh, MaLop)
                                   VALUES (@hoTen, @gioiTinh, @ngaySinh, @maLop)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@hoTen", txtHoTen.Text.Trim());
                    cmd.Parameters.AddWithValue("@gioiTinh", cboGioiTinh.Text);
                    cmd.Parameters.AddWithValue("@ngaySinh", dtpNgaySinh.Value.Date);
                    cmd.Parameters.AddWithValue("@maLop", ((LopItem)cboLop.SelectedItem).Value);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"UPDATE SinhVien SET HoVaTen=@hoTen, GioiTinh=@gioiTinh,
                                   NgaySinh=@ngaySinh, MaLop=@maLop WHERE MaSV=@maSV";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@hoTen", txtHoTen.Text.Trim());
                    cmd.Parameters.AddWithValue("@gioiTinh", cboGioiTinh.Text);
                    cmd.Parameters.AddWithValue("@ngaySinh", dtpNgaySinh.Value.Date);
                    cmd.Parameters.AddWithValue("@maLop", ((LopItem)cboLop.SelectedItem).Value);
                    cmd.Parameters.AddWithValue("@maSV", int.Parse(txtMaSV.Text));
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Sửa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "DELETE FROM SinhVien WHERE MaSV = @maSV";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@maSV", int.Parse(txtMaSV.Text));
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Xóa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoi();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtMaSV.Text = "";
            txtHoTen.Text = "";
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Today;
            if (cboLop.Items.Count > 0)
                cboLop.SelectedIndex = 0;
            txtHoTen.Focus();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            searchKeyword = txtTimKiem.Text.Trim();
            currentPage = 1;
            LoadData();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnTim_Click(sender, e);
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];

            txtMaSV.Text = row.Cells["MaSV"].Value?.ToString() ?? "";
            txtHoTen.Text = row.Cells["Họ và Tên"].Value?.ToString() ?? "";
            cboGioiTinh.Text = row.Cells["Giới Tính"].Value?.ToString() ?? "Nam";

            if (DateTime.TryParseExact(
                row.Cells["Ngày Sinh"].Value?.ToString(),
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime dt))
            {
                dtpNgaySinh.Value = dt;
            }

            string maLop = row.Cells["Lớp"].Value?.ToString() ?? "";
            foreach (var item in cboLop.Items)
            {
                if (((LopItem)item).Value == maLop)
                {
                    cboLop.SelectedItem = item;
                    break;
                }
            }
        }

        // ===== Phân trang =====
        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadData();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1) { currentPage--; LoadData(); }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (currentPage < totalPages) { currentPage++; LoadData(); }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPage = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (currentPage < 1) currentPage = 1;
            LoadData();
        }
    }

    // Helper class cho ComboBox lớp
    public class LopItem
    {
        public string Display { get; set; }
        public string Value { get; set; }
        public override string ToString() => Display;
    }
}