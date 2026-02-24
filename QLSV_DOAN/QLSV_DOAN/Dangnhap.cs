using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QLSV_DOAN
{
    public partial class Dangnhap : Form
    {
        public Dangnhap()
        {
            InitializeComponent();
            this.MaximizeBox = false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            tdnm.Visible = string.IsNullOrEmpty(textBoxtdn.Text);
        }

        private void Dangnhap_Load(object sender, EventArgs e)
        {

        }

        private void dn_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["QLSV"].ConnectionString;
            string TenDangNhap = textBoxtdn.Text.Trim();
            string MatKhau = textBoxmk.Text.Trim();

            if (string.IsNullOrEmpty(TenDangNhap) || string.IsNullOrEmpty(MatKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string queryTaiKhoan = "SELECT Id, HoTen FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";
                using (SqlCommand cmd = new SqlCommand(queryTaiKhoan, conn))
                {
                    cmd.Parameters.AddWithValue("@TenDangNhap", TenDangNhap);
                    cmd.Parameters.AddWithValue("@MatKhau", MatKhau);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            CurrentUser.UserId = reader["Id"].ToString() ?? "";
                            CurrentUser.Username = TenDangNhap;
                            CurrentUser.FullName = reader.GetString("HoTen");
                            CurrentUser.UserType = UserType.Admin;

                            this.Hide();
                            Sinhvien form1 = new Sinhvien(CurrentUser.FullName);
                            form1.Show();
                            return;
                        }
                    }
                }

                string queryGiaoVien = "SELECT MaGV, TenGiaoVien FROM TaiKhoanGV WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";
                using (SqlCommand cmdGiaoVien = new SqlCommand(queryGiaoVien, conn))
                {
                    cmdGiaoVien.Parameters.AddWithValue("@TenDangNhap", TenDangNhap);
                    cmdGiaoVien.Parameters.AddWithValue("@MatKhau", MatKhau);

                    using (SqlDataReader readerGiaoVien = cmdGiaoVien.ExecuteReader())
                    {
                        if (readerGiaoVien.Read())
                        {
                            CurrentUser.UserId = readerGiaoVien["MaGV"].ToString() ?? "";
                            CurrentUser.Username = TenDangNhap;
                            CurrentUser.FullName = readerGiaoVien.GetString("TenGiaoVien");
                            CurrentUser.UserType = UserType.Teacher;

                            this.Hide();
                            Sinhvien form1 = new Sinhvien(CurrentUser.FullName);
                            form1.Show();
                            return;
                        }
                    }
                }

                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxmk.Clear();
                textBoxtdn.Focus();
            }
        }
        private void textBoxmk_TextChanged(object sender, EventArgs e)
        {
            mkm.Visible = string.IsNullOrEmpty(textBoxmk.Text);
        }
    }
}
