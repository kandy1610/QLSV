using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLSV_DOAN
{
    public partial class Taikhoan : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["QLSV"].ConnectionString; private DataTable admin = new DataTable();
        private DataTable gv = new DataTable();
        private string HoTen;
        private bool isEditMode = false;
        private int selectedRowIndex = -1;
        private int selectedAdminId = -1;
        private bool isEditModeGV = false;
        private int selectedRowIndexGV = -1;
        public Taikhoan(string HoTen)
        {
            InitializeComponent();
            LoadDataToTabs();
            this.Load += taikhoan_Load;
            this.HoTen = HoTen;
            lbluser.Text = HoTen;

            dataGridViewadmin.CellClick += dataGridViewad_CellClick;
            dataGridViewtkgv.CellClick += dataGridViewGV_CellClick;
            LoadMaGVToComboBox();
        }
        private void taikhoan_Load(object? sender, EventArgs e)
        {
            this.MaximizeBox = false;
            AdminId();
            LoadMaGVToComboBox();
        }
        private void LoadDataToTabs()
        {
            LoadData_admin();
            LoadData_GV();

            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng quản lý tài khoản!\nChức năng này chỉ dành cho Quản trị viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
        }
        private void LoadData_admin()
        {
            string query = "SELECT * FROM TaiKhoan";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                admin.Clear();
                adapter.Fill(admin);

            }
            dataGridViewadmin.DataSource = admin;
            dataGridViewadmin.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewadmin.RowHeadersVisible = false;
            dataGridViewadmin.ReadOnly = true;
        }
        private void LoadData_GV()
        {
            string query = "SELECT * FROM TaiKhoanGV";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                gv.Clear();
                adapter.Fill(gv);

            }
            dataGridViewtkgv.DataSource = gv;
            dataGridViewtkgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewtkgv.RowHeadersVisible = false;
            dataGridViewtkgv.ReadOnly = true;
        }
        private void AdminId()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ISNULL(MAX(Id), 0) + 1 FROM TaiKhoan";
                SqlCommand cmd = new SqlCommand(query, conn);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    txtid.Text = result.ToString();
                    txtid.ReadOnly = true;
                }
            }
        }
        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }
        //Thêm tk
        private void btnthem_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền thêm tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (TenDangNhapExists(txttdnad.Text))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại! Vui lòng chọn tên khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txttdnad.Focus();
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO TaiKhoan (HoTen, TenDangNhap, MatKhau) VALUES (@HoTen, @TenDangNhap, @MatKhau)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@HoTen", txthtad.Text.Trim());
                cmd.Parameters.AddWithValue("@TenDangNhap", txttdnad.Text.Trim());
                cmd.Parameters.AddWithValue("@MatKhau", txtmkad.Text.Trim());

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData_admin();
                    AdminId();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Thêm tài khoản thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private bool TenDangNhapExists(string tenDangNhap)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private void ClearForm()
        {
            txttdnad.Clear();
            txthtad.Clear();
            txtmkad.Clear();
            txttdnad.Focus();
        }

        //Đặt lại
        private void btndl_Click(object sender, EventArgs e)
        {
            ClearForm();
            AdminId();
        }

        //Sửa
        private void btnsua_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền sửa tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedRowIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }
            if (!isEditMode)
            {
                LoadDataToForm(selectedRowIndex);
                isEditMode = true;
                txtid.ReadOnly = true;
                MessageBox.Show("Đã load thông tin lên form. Id không thể thay đổi. Hãy chỉnh sửa thông tin khác và nhấn 'Sửa' lần nữa để lưu thay đổi.");
                return;
            }
            string Id = txtid.Text.Trim();
            string HoTen = txthtad.Text.Trim();
            string TenDangNhap = txttdnad.Text.Trim();
            string MatKhau = txtmkad.Text.Trim();
            if (string.IsNullOrEmpty(Id) || string.IsNullOrEmpty(HoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }
            // Kiểm tra tên đăng nhập trùng
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND Id <> @Id";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@TenDangNhap", TenDangNhap);
                checkCmd.Parameters.AddWithValue("@Id", Id);

                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại! Vui lòng chọn tên khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Nếu không trùng thì update
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE TaiKhoan SET HoTen = @HoTen, TenDangNhap = @TenDangNhap, MatKhau = @MatKhau WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", Id);
                cmd.Parameters.AddWithValue("@HoTen", HoTen);
                cmd.Parameters.AddWithValue("@TenDangNhap", TenDangNhap);
                cmd.Parameters.AddWithValue("@MatKhau", MatKhau);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật tài khoản thành công!");
                    LoadData_admin();
                    ResetEditMode();
                    ClearForm();
                    AdminId();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy tài khoản để cập nhật!");
                }
            }
        }
        private void LoadDataToForm(int rowIndex)
        {
            DataGridViewRow row = dataGridViewadmin.Rows[rowIndex];
            txtid.Text = row.Cells["Id"].Value?.ToString() ?? "";
            txthtad.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
            txttdnad.Text = row.Cells["TenDangNhap"].Value?.ToString() ?? "";
            txtmkad.Text = row.Cells["MatKhau"].Value?.ToString() ?? "";
        }
        private void ResetEditMode()
        {
            isEditMode = false;
            selectedRowIndex = -1;
            txtid.ReadOnly = true;
        }
        private void dataGridViewad_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewadmin.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;
                isEditMode = false;
            }
        }
        private void dataGridViewad_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewadmin.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;

                isEditMode = false;
                dataGridViewadmin.ClearSelection();
                dataGridViewadmin.Rows[selectedRowIndex].Selected = true;
            }
        }
        //Xóa
        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền xóa tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CheckEditModeWarning("Xóa"))
                return;

            if (selectedRowIndex == -1 || selectedRowIndex >= dataGridViewadmin.Rows.Count)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow selectedRow = dataGridViewadmin.Rows[selectedRowIndex];
            string Id = selectedRow.Cells["Id"].Value?.ToString() ?? "";
            string hoTen = selectedRow.Cells["HoTen"].Value?.ToString() ?? "";

            if (string.IsNullOrEmpty(Id))
            {
                MessageBox.Show("Không thể xác định mã tài khoản để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản:\nMã SV: {Id}\nHọ tên: {hoTen}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                string connectionString = "Data Source=LAPTOP-6BJ9KE33;Initial Catalog=QLSV;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM TaiKhoan WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Id", Id);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xóa tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData_admin();
                        selectedRowIndex = -1;
                        ClearForm();
                        AdminId();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy tài khoản để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private bool CheckEditModeWarning(string action)
        {
            if (isEditMode)
            {
                MessageBox.Show($"Đang trong quá trình sửa thông tin, không thể '{action}'. Vui lòng hoàn tất việc sửa hoặc đặt lại trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }
        // GV
        private void LoadMaGVToComboBox()
        {
            string query = @"SELECT gv.MaGV FROM GiaoVien gv 
                        LEFT JOIN TaiKhoanGV tkgv ON gv.MaGV = tkgv.MaGV 
                        WHERE tkgv.MaGV IS NULL ORDER BY gv.MaGV";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cbidgv.Items.Clear();
                while (reader.Read())
                {
                    string maGV = reader["MaGV"].ToString() ?? "";
                    cbidgv.Items.Add(maGV);
                }
                reader.Close();
            }
        }
        private void dataGridViewGV_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewtkgv.Rows.Count)
            {
                selectedRowIndexGV = e.RowIndex;
                isEditModeGV = false;
                dataGridViewtkgv.ClearSelection();
                dataGridViewtkgv.Rows[selectedRowIndexGV].Selected = true;
            }
        }

        //Thêm gv
        private void btnthemgv_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền thêm tài khoản giáo viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cbidgv.Text) || string.IsNullOrEmpty(txttengv.Text) || string.IsNullOrEmpty(txttdn.Text) || string.IsNullOrEmpty(txtmatkhaugv.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!CheckMaGVExists(cbidgv.Text))
            {
                MessageBox.Show("Mã giáo viên không tồn tại trong hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CheckGiaoVienCoTaiKhoan(cbidgv.Text))
            {
                MessageBox.Show("Giáo viên này đã có tài khoản đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (TenDangNhapGVExists(txttdn.Text))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại! Vui lòng chọn tên khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txttdn.Focus();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO TaiKhoanGV (MaGV, TenGiaoVien, TenDangNhap, MatKhau) VALUES (@MaGV, @TenGiaoVien, @TenDangNhap, @MatKhau)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaGV", cbidgv.Text.Trim());
                cmd.Parameters.AddWithValue("@TenGiaoVien", txttengv.Text.Trim());
                cmd.Parameters.AddWithValue("@TenDangNhap", txttdn.Text.Trim());
                cmd.Parameters.AddWithValue("@MatKhau", txtmatkhaugv.Text.Trim());

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Tạo tài khoản giáo viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData_GV();
                    ClearFormGV();
                }
                else
                {
                    MessageBox.Show("Tạo tài khoản giáo viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private bool CheckGiaoVienCoTaiKhoan(string maGV)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM TaiKhoanGV WHERE MaGV = @MaGV AND TenDangNhap IS NOT NULL AND MatKhau IS NOT NULL";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaGV", maGV);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private bool CheckMaGVExists(string maGV)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM GiaoVien WHERE MaGV = @MaGV";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaGV", maGV);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private bool TenDangNhapGVExists(string tenDangNhap)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM TaiKhoanGV WHERE TenDangNhap = @TenDangNhap";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        //Sửa gv
        private void btnsuagv_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền sửa tài khoản giáo viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedRowIndexGV == -1)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }

            if (!isEditModeGV)
            {
                LoadDataToFormGV(selectedRowIndexGV);
                isEditModeGV = true;
                cbidgv.Enabled = false;
                MessageBox.Show("Đã load thông tin lên form. Mã GV không thể thay đổi. Hãy chỉnh sửa thông tin khác và nhấn 'Sửa' lần nữa để lưu thay đổi.");
                return;
            }

            string MaGV = cbidgv.Text.Trim();
            string TenGiaoVien = txttengv.Text.Trim();
            string TenDangNhap = txttdn.Text.Trim();
            string MatKhau = txtmatkhaugv.Text.Trim();

            if (string.IsNullOrEmpty(MaGV) || string.IsNullOrEmpty(HoTen) || string.IsNullOrEmpty(TenDangNhap) || string.IsNullOrEmpty(MatKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Kiểm tra tên đăng nhập trùng (trừ chính tài khoản đang sửa)
                string checkQuery = "SELECT COUNT(*) FROM TaiKhoanGV WHERE TenDangNhap = @TenDangNhap AND MaGV <> @MaGV";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@TenDangNhap", TenDangNhap);
                checkCmd.Parameters.AddWithValue("@MaGV", MaGV);

                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại! Vui lòng chọn tên khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Update nếu hợp lệ
                string sql = "UPDATE TaiKhoanGV SET TenDangNhap = @TenDangNhap, MatKhau = @MatKhau, TenGiaoVien = @TenGiaoVien WHERE MaGV = @MaGV";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaGV", MaGV);
                cmd.Parameters.AddWithValue("@TenGiaoVien", TenGiaoVien);
                cmd.Parameters.AddWithValue("@TenDangNhap", TenDangNhap);
                cmd.Parameters.AddWithValue("@MatKhau", MatKhau);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật tài khoản giáo viên thành công!");
                    LoadData_GV();
                    ResetEditMode();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy tài khoản để cập nhật!");
                }
            }
        }
        private void LoadDataToFormGV(int rowIndex)
        {
            DataGridViewRow row = dataGridViewtkgv.Rows[rowIndex];
            cbidgv.Text = row.Cells["MaGV"].Value?.ToString() ?? "";
            txttengv.Text = row.Cells["TenGiaoVien"].Value?.ToString() ?? "";
            txttdn.Text = row.Cells["TenDangNhap"].Value?.ToString() ?? "";
            txtmatkhaugv.Text = row.Cells["MatKhau"].Value?.ToString() ?? "";
        }

        private void ResetEditModeGV()
        {
            isEditModeGV = false;
            selectedRowIndexGV = -1;
            cbidgv.Enabled = true;
        }
        //Xóa gv
        private void btnxoagv_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền xóa tài khoản giáo viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CheckEditModeWarningGV("Xóa"))
                return;

            if (selectedRowIndexGV == -1 || selectedRowIndexGV >= dataGridViewtkgv.Rows.Count)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dataGridViewtkgv.Rows[selectedRowIndexGV];
            string MaGV = selectedRow.Cells["MaGV"].Value?.ToString() ?? "";
            string TenGiaoVien = selectedRow.Cells["TenGiaoVien"].Value?.ToString() ?? "";

            if (string.IsNullOrEmpty(MaGV))
            {
                MessageBox.Show("Không thể xác định mã giáo viên để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản giáo viên:\nMã GV: {MaGV}\nHọ tên: {TenGiaoVien}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM TaiKhoanGV WHERE MaGV = @MaGV";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaGV", MaGV);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xóa tài khoản giáo viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData_GV();
                        selectedRowIndexGV = -1;
                        ClearFormGV();
                        LoadMaGVToComboBox();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy giáo viên để xóa tài khoản!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private bool CheckEditModeWarningGV(string action)
        {
            if (isEditModeGV)
            {
                MessageBox.Show($"Đang trong quá trình sửa thông tin, không thể '{action}'. Vui lòng hoàn tất việc sửa hoặc đặt lại trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }
        private void ClearFormGV()
        {
            cbidgv.SelectedIndex = -1;
            txttengv.Clear();
            txttdn.Clear();
            txtmatkhaugv.Clear();
            LoadData_GV();
        }
        //Đặt lại gv
        private void btndlgv_Click(object sender, EventArgs e)
        {
            ClearFormGV();
            ResetEditModeGV();
        }

        private void hello_Click(object sender, EventArgs e)
        {
        }
    }
}
