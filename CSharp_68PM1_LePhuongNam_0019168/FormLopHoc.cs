using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CSharp_68PM1_LePhuongNam_0019168
{
    public partial class FormLopHoc : Form
    {
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalRecords = 0;
        private string searchKeyword = "";

        public FormLopHoc()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string countSql = @"SELECT COUNT(*) FROM LopHoc 
                        WHERE MaLop LIKE @kw OR TenLop LIKE @kw 
                        OR CAST(MaID AS NVARCHAR) LIKE @kw";
                    SqlCommand countCmd = new SqlCommand(countSql, conn);
                    countCmd.Parameters.AddWithValue("@kw", "%" + searchKeyword + "%");
                    totalRecords = (int)countCmd.ExecuteScalar();

                    int offset = (currentPage - 1) * pageSize;
                    string sql = @"
                        SELECT MaID AS [Mã ID], MaLop AS [Mã lớp],
                               TenLop AS [Tên lớp], GhiChu AS [Ghi chú]
                        FROM LopHoc
                        WHERE MaLop LIKE @kw OR TenLop LIKE @kw
                           OR CAST(MaID AS NVARCHAR) LIKE @kw
                        ORDER BY MaID
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@kw", "%" + searchKeyword + "%");
                    cmd.Parameters.AddWithValue("@offset", offset);
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvLopHoc.DataSource = dt;

                    // Căn chỉnh cột
                    if (dgvLopHoc.Columns["Mã ID"] != null)
                    {
                        dgvLopHoc.Columns["Mã ID"].Width = 70;
                        dgvLopHoc.Columns["Mã ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    if (dgvLopHoc.Columns["Mã lớp"] != null)
                        dgvLopHoc.Columns["Mã lớp"].Width = 100;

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
            if (string.IsNullOrWhiteSpace(txtMaLop.Text))
            {
                MessageBox.Show("Vui lòng nhập mã lớp!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    // Kiểm tra trùng mã lớp
                    string checkSql = "SELECT COUNT(*) FROM LopHoc WHERE MaLop = @maLop";
                    SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@maLop", txtMaLop.Text.Trim());
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Mã lớp đã tồn tại!", "Cảnh báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sql = "INSERT INTO LopHoc (MaLop, TenLop, GhiChu) VALUES (@maLop, @tenLop, @ghiChu)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@maLop", txtMaLop.Text.Trim());
                    cmd.Parameters.AddWithValue("@tenLop", txtTenLop.Text.Trim());
                    cmd.Parameters.AddWithValue("@ghiChu", txtGhiChu.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Thêm lớp học thành công!", "Thông báo",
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
            if (string.IsNullOrWhiteSpace(txtMaID.Text))
            {
                MessageBox.Show("Vui lòng chọn lớp cần sửa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE LopHoc SET MaLop=@maLop, TenLop=@tenLop, GhiChu=@ghiChu WHERE MaID=@maID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@maLop", txtMaLop.Text.Trim());
                    cmd.Parameters.AddWithValue("@tenLop", txtTenLop.Text.Trim());
                    cmd.Parameters.AddWithValue("@ghiChu", txtGhiChu.Text.Trim());
                    cmd.Parameters.AddWithValue("@maID", int.Parse(txtMaID.Text));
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
            if (string.IsNullOrWhiteSpace(txtMaID.Text))
            {
                MessageBox.Show("Vui lòng chọn lớp cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa lớp học này?\n(Các sinh viên thuộc lớp này cũng sẽ bị xóa)",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    // Xóa sinh viên trong lớp trước
                    string maLop = txtMaLop.Text.Trim();
                    string deleteSV = "DELETE FROM SinhVien WHERE MaLop = @maLop";
                    SqlCommand cmdSV = new SqlCommand(deleteSV, conn);
                    cmdSV.Parameters.AddWithValue("@maLop", maLop);
                    cmdSV.ExecuteNonQuery();

                    // Xóa lớp
                    string sql = "DELETE FROM LopHoc WHERE MaID = @maID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@maID", int.Parse(txtMaID.Text));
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
            txtMaID.Text = "";
            txtMaLop.Text = "";
            txtTenLop.Text = "";
            txtGhiChu.Text = "";
            txtMaLop.Focus();
        }

        private void btnXemSinhVien_Click(object sender, EventArgs e)
        {
            FormSinhVien f = new FormSinhVien();
            f.ShowDialog();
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

        private void dgvLopHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvLopHoc.Rows[e.RowIndex];
            txtMaID.Text = row.Cells["Mã ID"].Value?.ToString() ?? "";
            txtMaLop.Text = row.Cells["Mã lớp"].Value?.ToString() ?? "";
            txtTenLop.Text = row.Cells["Tên lớp"].Value?.ToString() ?? "";
            txtGhiChu.Text = row.Cells["Ghi chú"].Value?.ToString() ?? "";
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
}