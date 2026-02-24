using System;
using System.Collections;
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

namespace QLSV_DOAN
{
    public partial class sinhvienControl : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["QLSV"].ConnectionString; private DataTable admin = new DataTable();
        private DataTable dtSinhVien = new DataTable();
        private bool isEditMode = false;
        private int selectedRowIndex = -1;
        public sinhvienControl()
        {
            InitializeComponent();
            LoadData();
            LoadComboBoxColumns();
            LoadComboBoxSort();
            cbsapxep.SelectedIndexChanged += comboBoxSort;
            dataGridViewsv.CellClick += dataGridViewsv_CellClick;
        }
        private void LoadData()
        {
            string query = "SELECT * FROM SinhVien";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                dtSinhVien.Clear();
                adapter.Fill(dtSinhVien);

            }
            dataGridViewsv.DataSource = dtSinhVien;
            dataGridViewsv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewsv.RowHeadersVisible = false;

            if (dataGridViewsv.Columns["NgaySinh"] != null)
            {
                dataGridViewsv.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            dataGridViewsv.ReadOnly = true;
            LoadComboBoxLop();
        }
        private void panelsinhvien_Paint(object sender, PaintEventArgs e)
        {

        }

        //timkiem
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            string selectedColumn = cbCotTimKiem.SelectedItem?.ToString() ?? "";

            if (!string.IsNullOrEmpty(keyword) && !string.IsNullOrEmpty(selectedColumn))
            {
                DataView dv = dtSinhVien.DefaultView;
                if (selectedColumn == "NgaySinh")
                {
                    dv.RowFilter = $"CONVERT([{selectedColumn}], 'System.String') LIKE '%{keyword}%'";
                }
                else
                {
                    dv.RowFilter = $"[{selectedColumn}] LIKE '%{keyword}%'";
                }
                dataGridViewsv.DataSource = dv;
            }
            else
            {
                dtSinhVien.DefaultView.RowFilter = string.Empty;
                dataGridViewsv.DataSource = dtSinhVien;
            }
        }
        private void LoadComboBoxColumns()
        {
            cbCotTimKiem.Items.Clear();
            cbCotTimKiem.Items.Add("MaSV");
            cbCotTimKiem.Items.Add("HoTen");
            cbCotTimKiem.Items.Add("NgaySinh");
            cbCotTimKiem.Items.Add("GioiTinh");
            cbCotTimKiem.Items.Add("DiaChi");
            cbCotTimKiem.Items.Add("MaLop");
            cbCotTimKiem.Items.Add("SoDienThoai");
            cbCotTimKiem.SelectedIndex = 0;
            LoadData();
        }
        private void LoadComboBoxSort()
        {
            cbsapxep.Items.Clear();
            cbsapxep.Items.Add("A-Z");
            cbsapxep.Items.Add("Z-A");
            cbsapxep.SelectedIndex = 0;

        }
        private string lastSortDirection = "ASC";
        private void comboBoxSort(object? sender, EventArgs e)
        {
            string selectedColumn = cbCotTimKiem.SelectedItem?.ToString() ?? "";

            if (!string.IsNullOrEmpty(selectedColumn))
            {
                string newDirection = lastSortDirection == "ASC" ? "DESC" : "ASC";
                dtSinhVien.DefaultView.Sort = $"{selectedColumn} {newDirection}";
                dataGridViewsv.DataSource = dtSinhVien;

                lastSortDirection = newDirection;

                cbsapxep.SelectedItem = lastSortDirection == "ASC" ? "A-Z" : "Z-A";
            }
        }
        //Thêm
        private void btnthem_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền thêm sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isEditMode)
            {
                MessageBox.Show("Đang trong quá trình sửa thông tin, không thể 'Thêm'. Vui lòng hoàn tất việc sửa hoặc hủy bỏ trước khi thêm sinh viên mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string MaSV = txtmsv.Text.Trim();
            string HoTen = txtht.Text.Trim();
            string NgaySinh = txtns.Text.Trim();
            string GioiTinh = rdonam.Checked ? "Nam" : "Nữ";
            string DiaChi = txtdc.Text.Trim();
            string MaLop = cblop.SelectedItem?.ToString() ?? "";
            string SoDienThoai = txtsdt.Text.Trim();

            if (string.IsNullOrEmpty(MaSV) || string.IsNullOrEmpty(HoTen) || string.IsNullOrEmpty(MaLop))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                //masv trung
                string checkQuery = "SELECT COUNT(*) FROM SinhVien WHERE MaSV = @MaSV";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@MaSV", MaSV);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại, vui lòng nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //sdt trung
                string checkSDT = "SELECT COUNT(*) FROM SinhVien WHERE SoDienThoai = @SoDienThoai";
                SqlCommand cmdSDT = new SqlCommand(checkSDT, conn);
                cmdSDT.Parameters.AddWithValue("@SoDienThoai", SoDienThoai);
                int countSDT = (int)cmdSDT.ExecuteScalar();

                if (countSDT > 0)
                {
                    MessageBox.Show("Số điện thoại đã tồn tại, vui lòng nhập số khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string sql = "INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, MaLop, SoDienThoai) " + "VALUES (@MaSV, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @MaLop, @SoDienThoai)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSV", MaSV);
                cmd.Parameters.AddWithValue("@HoTen", HoTen);
                cmd.Parameters.AddWithValue("@NgaySinh", DateTime.ParseExact(NgaySinh, "d/M/yyyy", null));
                cmd.Parameters.AddWithValue("@GioiTinh", GioiTinh);
                cmd.Parameters.AddWithValue("@DiaChi", DiaChi);
                cmd.Parameters.AddWithValue("@MaLop", MaLop);
                cmd.Parameters.AddWithValue("@SoDienThoai", SoDienThoai);

                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Thêm sinh viên thành công!");
            LoadData();
            ClearForm();
        }

        private void LoadComboBoxLop()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT MaLop FROM Lop";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                cblop.Items.Clear();
                while (reader.Read())
                {
                    cblop.Items.Add(reader["MaLop"].ToString() ?? "");
                }
                reader.Close();
                conn.Close();
            }

            if (cblop.Items.Count > 0)
            {
                cblop.SelectedIndex = 0;
            }
        }
        private void ClearForm()
        {
            txtmsv.Clear();
            txtht.Clear();
            txtns.Clear();
            txtdc.Clear();
            txtsdt.Clear();

            rdonam.Checked = false;

            if (cblop.Items.Count > 0)
            {
                cblop.SelectedIndex = 0;
            }
            txtmsv.ReadOnly = true;
            txtmsv.Focus();
        }
        //Sửa
        private void LoadDataToForm(int rowIndex)
        {
             DataGridViewRow row = dataGridViewsv.Rows[rowIndex];
             txtmsv.Text = row.Cells["MaSV"].Value?.ToString() ?? "";
             txtht.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
             if (row.Cells["NgaySinh"].Value != null && row.Cells["NgaySinh"].Value != DBNull.Value)
             {
                 DateTime ngaySinh = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                 txtns.Text = ngaySinh.ToString("d/M/yyyy");
             }
             else
             {
                 txtns.Clear();
             }
             txtdc.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
             txtsdt.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
             string maLop = row.Cells["MaLop"].Value?.ToString() ?? "";
             if (cblop.Items.Contains(maLop))
             {
                 cblop.SelectedItem = maLop;
             }
        }
        private void btnsua_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền sửa thông tin sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                txtmsv.ReadOnly = true;
                MessageBox.Show("Đã load thông tin lên form. MaSV không thể thay đổi. Hãy chỉnh sửa thông tin khác và nhấn 'Sửa' lần nữa để lưu thay đổi.");
                return;
            }
            string MaSV = txtmsv.Text.Trim();
            string HoTen = txtht.Text.Trim();
            string NgaySinh = txtns.Text.Trim();
            string GioiTinh = rdonam.Checked ? "Nam" : "Nữ";
            string DiaChi = txtdc.Text.Trim();
            string MaLop = cblop.SelectedItem?.ToString() ?? "";
            string SoDienThoai = txtsdt.Text.Trim();
            if (string.IsNullOrEmpty(MaSV) || string.IsNullOrEmpty(HoTen) || string.IsNullOrEmpty(MaLop))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE SinhVien SET HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, DiaChi = @DiaChi, MaLop = @MaLop, SoDienThoai = @SoDienThoai WHERE MaSV = @MaSV";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSV", MaSV);
                cmd.Parameters.AddWithValue("@HoTen", HoTen);
                cmd.Parameters.AddWithValue("@NgaySinh", DateTime.ParseExact(NgaySinh, "d/M/yyyy", null));
                cmd.Parameters.AddWithValue("@GioiTinh", GioiTinh);
                cmd.Parameters.AddWithValue("@DiaChi", DiaChi);
                cmd.Parameters.AddWithValue("@MaLop", MaLop);
                cmd.Parameters.AddWithValue("@SoDienThoai", SoDienThoai);

                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật sinh viên thành công!");
                    LoadData();
                    ResetEditMode();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sinh viên để cập nhật!");
                }
            }
        }
        private void ResetEditMode()
        {
            isEditMode = false;
            selectedRowIndex = -1;
            txtmsv.ReadOnly = true;
        }
        private void dataGridViewsv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewsv.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;
                isEditMode = false;
            }
        }
        private void dataGridViewsv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewsv.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;

                isEditMode = false;
                dataGridViewsv.ClearSelection();
                dataGridViewsv.Rows[selectedRowIndex].Selected = true;
            }
        }
        //Đặt lại
        private void btndatlai_Click(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn hủy bỏ việc sửa thông tin?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    ResetEditMode();
                    ClearForm();
                    MessageBox.Show("Đã hủy bỏ việc sửa thông tin.");
                }
            }
            else
            {
                ClearForm();
            }
        }
        //Xóa
        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền xóa sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CheckEditModeWarning("Xóa"))
                return;

            if (selectedRowIndex == -1 || selectedRowIndex >= dataGridViewsv.Rows.Count)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataGridViewRow selectedRow = dataGridViewsv.Rows[selectedRowIndex];
                string maSV = selectedRow.Cells["MaSV"].Value?.ToString() ?? "";
                string hoTen = selectedRow.Cells["HoTen"].Value?.ToString() ?? "";

                if (string.IsNullOrEmpty(maSV))
                {
                    MessageBox.Show("Không thể xác định mã sinh viên để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa sinh viên:\nMã SV: {maSV}\nHọ tên: {hoTen}?",  "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = "DELETE FROM SinhVien WHERE MaSV = @MaSV";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaSV", maSV);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa sinh viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            selectedRowIndex = -1;
                            ClearForm();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy sinh viên để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi xóa sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    }
}
