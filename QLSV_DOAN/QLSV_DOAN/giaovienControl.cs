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
    public partial class giaovienControl : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["QLSV"].ConnectionString; private DataTable admin = new DataTable();
        private DataTable dt = new DataTable();
        private bool isEditMode = false;
        private int selectedRowIndex = -1;
        public giaovienControl()
        {
            InitializeComponent();
            LoadData();
            LoadComboBoxColumns();
            LoadComboBoxSort();
            cbsapxep.SelectedIndexChanged += comboBoxSort;
            dataGridViewgv.CellClick += dataGridViewgv_CellClick_1;
        }
        private void LoadData()
        {
            string query = "SELECT * FROM GiaoVien";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                dt.Clear();
                adapter.Fill(dt);

            }
            if (dataGridViewgv.Columns["MatKhau"] != null)
            {
                dataGridViewgv.Columns["MatKhau"].Visible = false;
            }
            dataGridViewgv.DataSource = dt;
            dataGridViewgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewgv.RowHeadersVisible = false;
            dataGridViewgv.ReadOnly = true;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            string selectedColumn = cbCotTimKiem.SelectedItem?.ToString() ?? "";

            if (!string.IsNullOrEmpty(keyword) && !string.IsNullOrEmpty(selectedColumn))
            {
                DataView dv = dt.DefaultView;
                if (selectedColumn == "NgaySinh")
                {
                    dv.RowFilter = $"CONVERT([{selectedColumn}], 'System.String') LIKE '%{keyword}%'";
                }
                else
                {
                    dv.RowFilter = $"[{selectedColumn}] LIKE '%{keyword}%'";
                }
                dataGridViewgv.DataSource = dv;
            }
            else
            {
                dt.DefaultView.RowFilter = string.Empty;
                dataGridViewgv.DataSource = dt;
            }
        }
        private void LoadComboBoxColumns()
        {
            cbCotTimKiem.Items.Clear();
            cbCotTimKiem.Items.Add("MaGV");
            cbCotTimKiem.Items.Add("HoTen");
            cbCotTimKiem.Items.Add("GioiTinh");
            cbCotTimKiem.Items.Add("SoDienThoai");
            cbCotTimKiem.Items.Add("DiaChi");
            cbCotTimKiem.Items.Add("Gmail");
            cbCotTimKiem.Items.Add("BangCap");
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
                dt.DefaultView.Sort = $"{selectedColumn} {newDirection}";
                dataGridViewgv.DataSource = dt;

                lastSortDirection = newDirection;

                cbsapxep.SelectedItem = lastSortDirection == "ASC" ? "A-Z" : "Z-A";
            }
        }
        //Thêm
        private void btnthem_Click_1(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền thêm giáo viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isEditMode)
            {
                MessageBox.Show("Đang trong quá trình sửa thông tin, không thể 'Thêm'. Vui lòng hoàn tất việc sửa hoặc hủy bỏ trước khi thêm giáo viên mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string MaGV = txtmgv.Text.Trim();
            string HoTen = txttgv.Text.Trim();
            string GioiTinh = rdonam.Checked ? "Nam" : "Nữ";
            string DiaChi = txtdc.Text.Trim();
            string SoDienThoai = txtsdt.Text.Trim();
            string Gmail = txtgmail.Text.Trim();
            string BangCap = txtbc.Text.Trim();

            if (string.IsNullOrEmpty(MaGV) || string.IsNullOrEmpty(HoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            string connectionString = "Data Source=LAPTOP-6BJ9KE33;Initial Catalog=QLSV;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                //magv trung
                string checkQuery = "SELECT COUNT(*) FROM GiaoVien WHERE MaGV = @MaGV";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@MaGV", MaGV);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Mã giáo viên đã tồn tại, vui lòng nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //sdt trung
                string checkSDT = "SELECT COUNT(*) FROM GiaoVien WHERE SoDienThoai = @SoDienThoai";
                SqlCommand cmdSDT = new SqlCommand(checkSDT, conn);
                cmdSDT.Parameters.AddWithValue("@SoDienThoai", SoDienThoai);
                int countSDT = (int)cmdSDT.ExecuteScalar();

                if (countSDT > 0)
                {
                    MessageBox.Show("Số điện thoại đã tồn tại, vui lòng nhập số khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string sql = "INSERT INTO GiaoVien (MaGV, HoTen, GioiTinh, SoDienThoai,  DiaChi, Gmail, BangCap) " + "VALUES (@MaGV, @HoTen, @GioiTinh, @SoDienThoai, @DiaChi,  @Gmail, @BangCap)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaGV", MaGV);
                cmd.Parameters.AddWithValue("@HoTen", HoTen);
                cmd.Parameters.AddWithValue("@GioiTinh", GioiTinh);
                cmd.Parameters.AddWithValue("@SoDienThoai", SoDienThoai);
                cmd.Parameters.AddWithValue("@DiaChi", DiaChi);
                cmd.Parameters.AddWithValue("@Gmail", Gmail);
                cmd.Parameters.AddWithValue("@BangCap", BangCap);

                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Thêm giáo viên thành công!");
            LoadData();
            ClearForm();
        }
        private void ClearForm()
        {
            txtmgv.Clear();
            txttgv.Clear();   
            txtsdt.Clear();
            txtdc.Clear();
            txtgmail.Clear();
            txtbc.Clear();

            rdonam.Checked = false;
            txtmgv.Focus();
        }
        //Button Sửa
        private void LoadDataToForm(int rowIndex)
        {
            try
            {
                DataGridViewRow row = dataGridViewgv.Rows[rowIndex];

                txtmgv.Text = row.Cells["MaGV"].Value?.ToString() ?? "";
                txttgv.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                txtsdt.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
                txtdc.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
                txtgmail.Text = row.Cells["Gmail"].Value?.ToString() ?? "";
                txtbc.Text = row.Cells["BangCap"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi khi load dữ liệu: {ex.Message}");
            }
        }
        private void SetMaGvReadOnly(bool readOnly)
        {
            txtmgv.ReadOnly = readOnly;
            if (readOnly)
            {
                txtmgv.BackColor = Color.LightGray;
            }
            else
            {
                txtmgv.BackColor = Color.White;
            }
        }
        private void btnsua_Click_1(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền sửa giáo viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                SetMaGvReadOnly(true);

                MessageBox.Show("Đã load thông tin lên form. MaGV không thể thay đổi. Hãy chỉnh sửa thông tin khác và nhấn 'Sửa' lần nữa để lưu thay đổi.");
                return;
            }

            string MaGV = txtmgv.Text.Trim();
            string HoTen = txttgv.Text.Trim();
            string GioiTinh = rdonam.Checked ? "Nam" : "Nữ";
            string SoDienThoai = txtsdt.Text.Trim();
            string DiaChi = txtdc.Text.Trim();
            string Gmail = txtgmail.Text.Trim();
            string BangCap = txtbc.Text.Trim();

            if (string.IsNullOrEmpty(MaGV) || string.IsNullOrEmpty(HoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE GiaoVien SET HoTen = @HoTen, SoDienThoai = @SoDienThoai, DiaChi = @DiaChi, Gmail = @Gmail, BangCap = @BangCap WHERE MaGV = @MaGV";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaGV", MaGV);
                cmd.Parameters.AddWithValue("@HoTen", HoTen);
                cmd.Parameters.AddWithValue("@GioiTinh", GioiTinh);
                cmd.Parameters.AddWithValue("@SoDienThoai", SoDienThoai);
                cmd.Parameters.AddWithValue("@DiaChi", DiaChi);
                cmd.Parameters.AddWithValue("@Gmail", Gmail);
                cmd.Parameters.AddWithValue("@BangCap", BangCap);

                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật giáo viên thành công!");
                    LoadData();
                    ResetEditMode();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy giáo viên để cập nhật!");
                }
            }
        }
        private void ResetEditMode()
        {
            isEditMode = false;
            selectedRowIndex = -1;
            SetMaGvReadOnly(false);
        }
        private void dataGridViewgv_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewgv.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;
                isEditMode = false;
            }
        }
        private void dataGridViewgv_CellClick_1(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewgv.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;

                isEditMode = false;
                dataGridViewgv.ClearSelection();
                dataGridViewgv.Rows[selectedRowIndex].Selected = true;
            }
        }
        //Xóa
        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền xóa giáo viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CheckEditModeWarning("Xóa"))
                return;

            if (selectedRowIndex == -1 || selectedRowIndex >= dataGridViewgv.Rows.Count)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataGridViewRow selectedRow = dataGridViewgv.Rows[selectedRowIndex];
                string maGV = selectedRow.Cells["MaGV"].Value?.ToString() ?? "";
                string hoTen = selectedRow.Cells["HoTen"].Value?.ToString() ?? "";

                if (string.IsNullOrEmpty(maGV))
                {
                    MessageBox.Show("Không thể xác định mã giáo viên để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa giáo viên:\nMã GV: {maGV}\nHọ tên: {hoTen}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = "DELETE FROM GiaoVien WHERE MaGV = @MaGV";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaGV", maGV);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa giáo viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadData();

                            selectedRowIndex = -1;

                            ClearForm();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy giáo viên để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi xóa giáo viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool CheckEditModeWarning(string action)
        {
            if (isEditMode)
            {
                MessageBox.Show($"Đang trong quá trình sửa thông tin, không thể '{action}'. Vui lòng hoàn tất việc sửa hoặc hủy bỏ trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }
        //Đặt lại
        private void btndatlai_Click_1(object sender, EventArgs e)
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
    }
}
