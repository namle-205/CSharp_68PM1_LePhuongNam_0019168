using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CSharp_68PM1_LePhuongNam_0019168
{
    public static class DatabaseHelper
    {
        private static string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\QuanLySV.mdf;Integrated Security=True;Connect Timeout=30";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static void InitializeDatabase()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();

                    string createLopHoc = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='LopHoc' AND xtype='U')
                        CREATE TABLE LopHoc (
                            MaID   INT PRIMARY KEY IDENTITY(1,1),
                            MaLop  NVARCHAR(20)  NOT NULL UNIQUE,
                            TenLop NVARCHAR(100) NULL,
                            GhiChu NVARCHAR(200) NULL
                        )";

                    string createSinhVien = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SinhVien' AND xtype='U')
                        CREATE TABLE SinhVien (
                            MaSV     INT PRIMARY KEY IDENTITY(1,1),
                            HoVaTen  NVARCHAR(100) NULL,
                            GioiTinh NVARCHAR(10)  NULL,
                            NgaySinh DATETIME      NULL,
                            MaLop    NVARCHAR(20)  NULL,
                            FOREIGN KEY (MaLop) REFERENCES LopHoc(MaLop)
                        )";

                    new SqlCommand(createLopHoc, conn).ExecuteNonQuery();
                    new SqlCommand(createSinhVien, conn).ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo database:\n" + ex.Message,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}