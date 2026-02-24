using Microsoft.Data.SqlClient;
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
    public partial class diemControl : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["QLSV"].ConnectionString; private DataTable admin = new DataTable();
        private DataTable dt = new DataTable();
        private int selectedRowIndex = -1;
        private bool isEditMode = false; 
        private string editMaSV = ""; 
        private string editMaMH = ""; 
        public diemControl()
        {
            InitializeComponent();
            LoadData();
            LoadComboBoxColumns();
            LoadComboBoxSort();
            LoadComboBoxData(); 

            cbsapxep.SelectedIndexChanged += comboBoxSort;
            dataGridViewd.CellClick += dataGridViewd_CellClick;
            cbmsv.SelectedIndexChanged += cbmsv_SelectedIndexChanged;
        }

        private void cbmsv_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadMonHocChuaCoDiem();
        }

        private void LoadComboBoxData()
        {
            LoadSinhVienChuaCoDiem();
            LoadMonHocChuaCoDiem();
        }

        private void LoadSinhVienChuaCoDiem()
        {
            cbmsv.Items.Clear();

            string query = @"SELECT DISTINCT sv.MaSV, sv.HoTen 
                            FROM sinhvien sv 
                            WHERE EXISTS (
                                SELECT 1 FROM monhoc mh 
                                WHERE NOT EXISTS (
                                    SELECT 1 FROM Diem d 
                                    WHERE d.MaSV = sv.MaSV AND d.MaMH = mh.MaMH
                                )
                            )
                            ORDER BY sv.MaSV";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string display = $"{reader["MaSV"]} - {reader["HoTen"]}";
                                cbmsv.Items.Add(new ComboBoxItem
                                {
                                    Text = display,
                                    Value = reader["MaSV"].ToString() ?? ""
                                });
                            }
                        }
                    }
                }

                if (cbmsv.Items.Count > 0)
                {
                    cbmsv.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi load danh sách sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMonHocChuaCoDiem()
        {
            cbmmh.Items.Clear();

            if (cbmsv.SelectedItem == null) return;

            string maSV = ((ComboBoxItem)cbmsv.SelectedItem).Value ?? "";

            string query = @"SELECT mh.MaMH, mh.TenMH 
                            FROM monhoc mh 
                            WHERE NOT EXISTS (
                                SELECT 1 FROM Diem d 
                                WHERE d.MaSV = @MaSV AND d.MaMH = mh.MaMH
                            )
                            ORDER BY mh.MaMH";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSV", maSV);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string display = $"{reader["MaMH"]} - {reader["TenMH"]}";
                                cbmmh.Items.Add(new ComboBoxItem
                                {
                                    Text = display,
                                    Value = reader["MaMH"].ToString() ?? ""
                                });
                            }
                        }
                    }
                }

                if (cbmmh.Items.Count > 0)
                {
                    cbmmh.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi load danh sách môn học: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridViewd_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                selectedRowIndex = e.RowIndex;
                dataGridViewd.ClearSelection();
                dataGridViewd.Rows[e.RowIndex].Selected = true;
            }
        }

        private void LoadData()
        {
            string query = @"SELECT   d.MaSV,  sv.HoTen, d.MaMH,  mh.TenMH, 
                                gv.HoTen as TenGiaoVien,
                                d.HocKy1,  d.HocKy2,
                                CAST((CAST(d.HocKy1 AS FLOAT) + CAST(d.HocKy2 AS FLOAT)) / 2 AS DECIMAL(3,2)) as TrungBinh,
                                CASE 
                                    WHEN (CAST(d.HocKy1 AS FLOAT) + CAST(d.HocKy2 AS FLOAT)) / 2 >= 5 THEN N'Đạt'
                                    ELSE N'Không đạt' END as KetQua
                            FROM Diem d
                            LEFT JOIN sinhvien sv ON d.MaSV = sv.MaSV
                            LEFT JOIN monhoc mh ON d.MaMH = mh.MaMH
                            LEFT JOIN GiaoVien gv ON mh.MaGV = gv.MaGV
                            ORDER BY d.MaSV, d.MaMH";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                dt.Clear();
                adapter.Fill(dt);
            }
            dataGridViewd.DataSource = dt;
            dataGridViewd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewd.RowHeadersVisible = false;
            dataGridViewd.ReadOnly = true;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            string? selectedColumn = cbCotTimKiem.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(keyword) && !string.IsNullOrEmpty(selectedColumn))
            {
                DataView dv = dt.DefaultView;
                if (selectedColumn == "HocKy1" || selectedColumn == "HocKy2" || selectedColumn == "TrungBinh")
                {
                    dv.RowFilter = $"CONVERT([{selectedColumn}], 'System.String') LIKE '%{keyword}%'";
                }
                else
                {
                    dv.RowFilter = $"[{selectedColumn}] LIKE '%{keyword}%'";
                }
                dataGridViewd.DataSource = dv;
            }
            else
            {
                dt.DefaultView.RowFilter = string.Empty;
                dataGridViewd.DataSource = dt;
            }
        }

        private void LoadComboBoxColumns()
        {
            cbCotTimKiem.Items.Clear();
            cbCotTimKiem.Items.Add("MaSV");
            cbCotTimKiem.Items.Add("HoTen");
            cbCotTimKiem.Items.Add("MaMH");
            cbCotTimKiem.Items.Add("TenMH");
            cbCotTimKiem.Items.Add("TenGiaoVien");
            cbCotTimKiem.Items.Add("HocKy1");
            cbCotTimKiem.Items.Add("HocKy2");
            cbCotTimKiem.Items.Add("TrungBinh");
            cbCotTimKiem.Items.Add("KetQua");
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
            string? selectedColumn = cbCotTimKiem.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(selectedColumn))
            {
                string newDirection = lastSortDirection == "ASC" ? "DESC" : "ASC";
                dt.DefaultView.Sort = $"{selectedColumn} {newDirection}";
                dataGridViewd.DataSource = dt;
                lastSortDirection = newDirection;
            }
        }
        // Thêm
        private void btntt_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex >= 0 && selectedRowIndex < dataGridViewd.Rows.Count)
            {
                try
                {
                    DataGridViewRow selectedRow = dataGridViewd.Rows[selectedRowIndex];

                    string maSV = selectedRow.Cells["MaSV"].Value?.ToString() ?? "";
                    string hoTen = selectedRow.Cells["HoTen"].Value?.ToString() ?? "";
                    string maMH = selectedRow.Cells["MaMH"].Value?.ToString() ?? "";
                    string tenMH = selectedRow.Cells["TenMH"].Value?.ToString() ?? "";
                    string tenGiaoVien = selectedRow.Cells["TenGiaoVien"].Value?.ToString() ?? "";
                    string hocKy1 = selectedRow.Cells["HocKy1"].Value?.ToString() ?? "";
                    string hocKy2 = selectedRow.Cells["HocKy2"].Value?.ToString() ?? "";
                    string trungBinh = selectedRow.Cells["TrungBinh"].Value?.ToString() ?? "";
                    string ketQua = selectedRow.Cells["KetQua"].Value?.ToString() ?? "";

                    var studentInfo = GetStudentInfo(maSV);

                    Thongtinsv ttsvForm = new Thongtinsv();

                    SetStudentInfo(ttsvForm, maSV, hoTen, studentInfo, tenMH, tenGiaoVien, trungBinh, ketQua);

                    ttsvForm.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi hiển thị thông tin: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xem thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private Dictionary<string, string> GetStudentInfo(string maSV)
        {
            var studentInfo = new Dictionary<string, string>();
            string query = @"SELECT NgaySinh, GioiTinh, DiaChi, SoDienThoai FROM sinhvien WHERE MaSV = @MaSV";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSV", maSV);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (reader["NgaySinh"] != DBNull.Value && DateTime.TryParse(reader["NgaySinh"]?.ToString(), out DateTime ngaySinh))
                                {
                                    studentInfo["NgaySinh"] = ngaySinh.ToString("dd/MM/yyyy");
                                }
                                else
                                {
                                    studentInfo["NgaySinh"] = "N/A";
                                }

                                studentInfo["GioiTinh"] = reader["GioiTinh"]?.ToString() ?? "N/A";
                                studentInfo["DiaChi"] = reader["DiaChi"]?.ToString() ?? "N/A";
                                studentInfo["SoDienThoai"] = reader["SoDienThoai"]?.ToString() ?? "N/A";
                            }
                            else
                            {
                                studentInfo["NgaySinh"] = "N/A";
                                studentInfo["GioiTinh"] = "N/A";
                                studentInfo["DiaChi"] = "N/A";
                                studentInfo["SoDienThoai"] = "N/A";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy thông tin sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                studentInfo["NgaySinh"] = "N/A";
                studentInfo["GioiTinh"] = "N/A";
                studentInfo["DiaChi"] = "N/A";
                studentInfo["SoDienThoai"] = "N/A";
            }

            return studentInfo;
        }

        private void SetStudentInfo(Thongtinsv form, string maSV, string hoTen, Dictionary<string, string> studentInfo, string tenMH, string tenGiaoVien, string trungBinh, string ketQua)
        {
            foreach (Control control in form.Controls)
            {
                if (control is Label label)
                {
                    switch (label.Name.ToLower())
                    {
                        case "lblmsv":
                            label.Text = maSV;
                            break;
                        case "lbltsv":
                            label.Text = hoTen;
                            break;
                        case "lblns":
                            label.Text = studentInfo["NgaySinh"];
                            break;
                        case "lblgt":
                            label.Text = studentInfo["GioiTinh"];
                            break;
                        case "lbldc":
                            label.Text = studentInfo["DiaChi"];
                            break;
                        case "lblsdt":
                            label.Text = studentInfo["SoDienThoai"];
                            break;
                        case "lbltmh":
                            label.Text = tenMH;
                            break;
                        case "lbltb":
                            label.Text = trungBinh;
                            break;
                        case "lblkq":
                            label.Text = ketQua;
                            break;
                    }
                }
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền thêm điểm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (cbmsv.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn mã sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbmmh.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn mã môn học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txthk1.Text))
                {
                    MessageBox.Show("Vui lòng nhập điểm học kỳ 1!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txthk1.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txthk2.Text))
                {
                    MessageBox.Show("Vui lòng nhập điểm học kỳ 2!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txthk2.Focus();
                    return;
                }

                if (!float.TryParse(txthk1.Text.Trim(), out float diemHK1) || diemHK1 < 0 || diemHK1 > 10)
                {
                    MessageBox.Show("Điểm học kỳ 1 phải là số từ 0 đến 10!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txthk1.Focus();
                    return;
                }

                if (!float.TryParse(txthk2.Text.Trim(), out float diemHK2) || diemHK2 < 0 || diemHK2 > 10)
                {
                    MessageBox.Show("Điểm học kỳ 2 phải là số từ 0 đến 10!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txthk2.Focus();
                    return;
                }

                string maSV = ((ComboBoxItem)cbmsv.SelectedItem).Value ?? "";
                string maMH = ((ComboBoxItem)cbmmh.SelectedItem).Value ?? "";

                string insertQuery = @"INSERT INTO Diem (MaSV, MaMH, HocKy1, HocKy2) VALUES (@MaSV, @MaMH, @HocKy1, @HocKy2)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSV", maSV);
                        cmd.Parameters.AddWithValue("@MaMH", maMH);
                        cmd.Parameters.AddWithValue("@HocKy1", diemHK1);
                        cmd.Parameters.AddWithValue("@HocKy2", diemHK2);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Thêm điểm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            txthk1.Clear();
                            txthk2.Clear();

                            LoadData();
                            LoadComboBoxData();
                        }
                        else
                        {
                            MessageBox.Show("Thêm điểm thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm điểm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Sửa
        private void btnsua_Click_1(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền sửa điểm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!isEditMode)
            {
                if (selectedRowIndex >= 0 && selectedRowIndex < dataGridViewd.Rows.Count)
                {
                    DataGridViewRow selectedRow = dataGridViewd.Rows[selectedRowIndex];
                    editMaSV = selectedRow.Cells["MaSV"].Value?.ToString() ?? "";
                    editMaMH = selectedRow.Cells["MaMH"].Value?.ToString() ?? "";
                    string hoTen = selectedRow.Cells["HoTen"].Value?.ToString() ?? "";
                    string tenMH = selectedRow.Cells["TenMH"].Value?.ToString() ?? "";
                    string hocKy1 = selectedRow.Cells["HocKy1"].Value?.ToString() ?? "";
                    string hocKy2 = selectedRow.Cells["HocKy2"].Value?.ToString() ?? "";

                    LoadDataForEdit(editMaSV, editMaMH, hoTen, tenMH, hocKy1, hocKy2);

                    isEditMode = true;
                    btnsua.Text = "Sửa";

                    cbmsv.Enabled = false;
                    cbmmh.Enabled = false;

                    txthk1.Enabled = true;
                    txthk2.Enabled = true;

                    btnthem.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một dòng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txthk1.Text))
                    {
                        MessageBox.Show("Vui lòng nhập điểm học kỳ 1!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txthk1.Focus();
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txthk2.Text))
                    {
                        MessageBox.Show("Vui lòng nhập điểm học kỳ 2!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txthk2.Focus();
                        return;
                    }

                    if (!decimal.TryParse(txthk1.Text.Trim(), out decimal diemHK1) || diemHK1 < 0 || diemHK1 > 10)
                    {
                        MessageBox.Show("Điểm học kỳ 1 phải là số từ 0 đến 10!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txthk1.Focus();
                        return;
                    }

                    if (!decimal.TryParse(txthk2.Text.Trim(), out decimal diemHK2) || diemHK2 < 0 || diemHK2 > 10)
                    {
                        MessageBox.Show("Điểm học kỳ 2 phải là số từ 0 đến 10!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txthk2.Focus();
                        return;
                    }

                    string updateQuery = @"UPDATE Diem SET HocKy1 = @HocKy1, HocKy2 = @HocKy2 WHERE MaSV = @MaSV AND MaMH = @MaMH";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@MaSV", editMaSV);
                            cmd.Parameters.AddWithValue("@MaMH", editMaMH);
                            cmd.Parameters.AddWithValue("@HocKy1", diemHK1);
                            cmd.Parameters.AddWithValue("@HocKy2", diemHK2);

                            int result = cmd.ExecuteNonQuery();
                            if (result > 0)
                            {
                                MessageBox.Show("Sửa điểm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                ResetEditMode();

                                LoadData();
                                LoadComboBoxData();
                            }
                            else
                            {
                                MessageBox.Show("Sửa điểm thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi sửa điểm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void LoadDataForEdit(string maSV, string maMH, string hoTen, string tenMH, string hocKy1, string hocKy2)
        {
            cbmsv.Items.Clear();
            cbmmh.Items.Clear();

            cbmsv.Items.Add(new ComboBoxItem
            {
                Text = $"{maSV} - {hoTen}",
                Value = maSV
            });
            cbmsv.SelectedIndex = 0;

            cbmmh.Items.Add(new ComboBoxItem
            {
                Text = $"{maMH} - {tenMH}",
                Value = maMH
            });
            cbmmh.SelectedIndex = 0;
            txthk1.Text = hocKy1;
            txthk2.Text = hocKy2;
        }

        private void ResetEditMode()
        {
            isEditMode = false;
            btnsua.Text = "Sửa";
            editMaSV = "";
            editMaMH = "";
            selectedRowIndex = -1;

            cbmsv.Enabled = true;
            cbmmh.Enabled = true;
            btnthem.Enabled = true;

            txthk1.Clear();
            txthk2.Clear();

            dataGridViewd.ClearSelection();
        }
        //Xóa
        private void btnxoa_Click_1(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền xóa điểm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedRowIndex >= 0 && selectedRowIndex < dataGridViewd.Rows.Count)
            {
                try
                {
                    DataGridViewRow selectedRow = dataGridViewd.Rows[selectedRowIndex];
                    string maSV = selectedRow.Cells["MaSV"].Value?.ToString() ?? "";
                    string maMH = selectedRow.Cells["MaMH"].Value?.ToString() ?? "";
                    string hoTen = selectedRow.Cells["HoTen"].Value?.ToString() ?? "";
                    string tenMH = selectedRow.Cells["TenMH"].Value?.ToString() ?? "";

                    DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa điểm của sinh viên {hoTen} ({maSV}) môn {tenMH} ({maMH})?","Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        string deleteQuery = @"DELETE FROM Diem WHERE MaSV = @MaSV AND MaMH = @MaMH";

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();
                            using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@MaSV", maSV);
                                cmd.Parameters.AddWithValue("@MaMH", maMH);

                                int deleteResult = cmd.ExecuteNonQuery();
                                if (deleteResult > 0)
                                {
                                    MessageBox.Show("Xóa điểm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    selectedRowIndex = -1;

                                    LoadData();
                                    LoadComboBoxData();
                                }
                                else
                                {
                                    MessageBox.Show("Xóa điểm thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa điểm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        private void ClearForm()
        {
            txthk1.Clear();
            txthk2.Clear();

            cbmsv.Items.Clear();
            cbmmh.Items.Clear();
        }
    }
    public class ComboBoxItem
    {
        public string Text { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;

        public override string ToString()
        {
            return Text;
        }
    }
}