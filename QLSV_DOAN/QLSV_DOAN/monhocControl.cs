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
    public partial class monhocControl : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["QLSV"].ConnectionString; private DataTable admin = new DataTable();
        private DataTable dt = new DataTable();
        private bool isEditMode = false;
        private int selectedRowIndex = -1;
        public monhocControl()
        {
            InitializeComponent();
            LoadData();
            LoadComboBoxColumns();
            LoadComboBoxSort();
            cbsapxep.SelectedIndexChanged += comboBoxSort;
            dataGridViewmh.CellClick += dataGridViewmh_CellClick;
        }
        private void LoadData()
        {
            string query = "SELECT * FROM MonHoc";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                dt.Clear();
                adapter.Fill(dt);

            }
            dataGridViewmh.ReadOnly = true;
            dataGridViewmh.DataSource = dt;
            dataGridViewmh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewmh.RowHeadersVisible = false;
            LoadComboBoxGV();
            LoadComboBoxKhoa();

        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            string selectedColumn = cbCotTimKiem.SelectedItem?.ToString() ?? "";

            if (!string.IsNullOrEmpty(keyword) && !string.IsNullOrEmpty(selectedColumn))
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"[{selectedColumn}] LIKE '%{keyword}%'";
                dataGridViewmh.DataSource = dv;
            }
            else
            {
                dt.DefaultView.RowFilter = string.Empty;
                dataGridViewmh.DataSource = dt;
            }
        }
        private void LoadComboBoxColumns()
        {
            cbCotTimKiem.Items.Clear();
            cbCotTimKiem.Items.Add("MaMH");
            cbCotTimKiem.Items.Add("TenMH");
            cbCotTimKiem.Items.Add("SoTinChi");
            cbCotTimKiem.Items.Add("MaGV");
            cbCotTimKiem.Items.Add("MaKhoa");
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
                dataGridViewmh.DataSource = dt;
                lastSortDirection = newDirection;
                cbsapxep.SelectedItem = lastSortDirection == "ASC" ? "A-Z" : "Z-A";
            }
        }
        //Thêm
        private void btnthem_Click_1(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền thêm môn học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (isEditMode)
            {
                MessageBox.Show("Đang trong quá trình sửa thông tin, không thể 'Thêm'. Vui lòng hoàn tất việc sửa hoặc hủy bỏ trước khi thêm môn học mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string MaMH = txtmmh.Text.Trim();
            string TenMH = txttmh.Text.Trim();
            string SoTinChi = txtstc.Text.Trim();
            string MaGV = cbmgv.SelectedItem?.ToString() ?? "";
            string MaKhoa = cbmk.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(MaMH) || string.IsNullOrEmpty(TenMH))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                //mamh trung
                string checkQuery = "SELECT COUNT(*) FROM MonHoc WHERE MaMH = @MaMH";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@MaMH", MaMH);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Mã môn học đã tồn tại, vui lòng nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string sql = "INSERT INTO MonHoc (MaMH, TenMH, SoTinChi, MaGV, MaKhoa) " + "VALUES (@MaMH, @TenMH, @SoTinChi, @MaGV, @MaKhoa)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaMH", MaMH);
                cmd.Parameters.AddWithValue("@TenMH", TenMH);
                cmd.Parameters.AddWithValue("@SoTinChi", SoTinChi);
                cmd.Parameters.AddWithValue("@MaGV", MaGV);
                cmd.Parameters.AddWithValue("@MaKhoa", MaKhoa);

                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Thêm môn học thành công!");
            LoadData();
            ClearForm();
        }
        private void LoadComboBoxGV()
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT MaGV FROM GiaoVien";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                cbmgv.Items.Clear();
                while (reader.Read())
                {
                    cbmgv.Items.Add(reader["MaGV"].ToString() ?? "");
                }
                reader.Close();
                conn.Close();
            }
        }
        private void LoadComboBoxKhoa()
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT MaKHoa FROM Khoa";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                cbmk.Items.Clear();
                while (reader.Read())
                {
                    cbmk.Items.Add(reader["MaKhoa"].ToString() ?? "");
                }
                reader.Close();
                conn.Close();
            }
        }
        private void ClearForm()
        {
            txtmmh.Clear();
            txttmh.Clear();
            txtstc.Clear();
            if (cbmgv.Items.Count > 0)
            {
                cbmgv.SelectedIndex = 0;
            }
            if (cbmk.Items.Count > 0)
            {
                cbmk.SelectedIndex = 0;
            }
            SetMaMHReadOnly(false);
            txtmmh.Focus();
        }
        //Button Sửa
        private void LoadDataToForm(int rowIndex)
        {
            try
            {
                DataGridViewRow row = dataGridViewmh.Rows[rowIndex];

                txtmmh.Text = row.Cells["MaMH"].Value?.ToString() ?? "";
                txttmh.Text = row.Cells["TenMH"].Value?.ToString() ?? "";
                txtstc.Text = row.Cells["SoTinChi"].Value?.ToString() ?? "";
                string maGV = row.Cells["MaGV"].Value?.ToString() ?? "";
                if (cbmgv.Items.Contains(maGV))
                {
                    cbmgv.SelectedItem = maGV;
                }
                string maKhoa = row.Cells["MaKhoa"].Value?.ToString() ?? "";
                if (cbmk.Items.Contains(maKhoa))
                {
                    cbmk.SelectedItem = maKhoa;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi khi load dữ liệu: {ex.Message}");
            }
        }
        private void SetMaMHReadOnly(bool readOnly)
        {
            txtmmh.ReadOnly = readOnly;
            if (readOnly)
            {
                txtmmh.BackColor = Color.LightGray;
            }
            else
            {
                txtmmh.BackColor = Color.White;
            }
        }
        private void btnsua_Click_1(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền sửa môn học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                SetMaMHReadOnly(true);

                MessageBox.Show("Đã load thông tin lên form. MaMH không thể thay đổi. Hãy chỉnh sửa thông tin khác và nhấn 'Sửa' lần nữa để lưu thay đổi.");
                return;
            }

            string MaMH = txtmmh.Text.Trim();
            string TenMH = txttmh.Text.Trim();
            string SoTinChi = txtstc.Text.Trim();
            string MaGV = cbmgv.SelectedItem?.ToString() ?? "";
            string MaKhoa = cbmk.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(MaMH) || string.IsNullOrEmpty(TenMH))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE MonHoc SET TenMH = @TenMH, MaKhoa = @MaKhoa, MaGV = @MaGV, SoTinChi = @SoTinChi WHERE MaMH = @MaMH";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaMH", MaMH);
                cmd.Parameters.AddWithValue("@TenMH", TenMH);
                cmd.Parameters.AddWithValue("@SoTinChi", SoTinChi);
                cmd.Parameters.AddWithValue("@MaGV", MaGV);
                cmd.Parameters.AddWithValue("@MaKhoa", MaKhoa);

                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật môn học thành công!");
                    LoadData();
                    ResetEditMode();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy môn học để cập nhật!");
                }
            }
        }
        private void ResetEditMode()
        {
            isEditMode = false;
            selectedRowIndex = -1;
            SetMaMHReadOnly(false);
        }
        private void dataGridViewmh_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewmh.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;
                isEditMode = false;
            }
        }
        private void dataGridViewmh_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewmh.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;

                isEditMode = false;
                dataGridViewmh.ClearSelection();
                dataGridViewmh.Rows[selectedRowIndex].Selected = true;
            }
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
        //Xóa
        private void btnxoa_Click_1(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền xóa môn học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (CheckEditModeWarning("Xóa"))
                return;

            if (selectedRowIndex == -1 || selectedRowIndex >= dataGridViewmh.Rows.Count)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataGridViewRow selectedRow = dataGridViewmh.Rows[selectedRowIndex];
                string maMonHoc = selectedRow.Cells["MaMH"].Value?.ToString() ?? "";
                string tenMonHoc = selectedRow.Cells["TenMH"].Value?.ToString() ?? "";

                if (string.IsNullOrEmpty(maMonHoc))
                {
                    MessageBox.Show("Không thể xác định mã môn học để xóa!", "Lỗi",  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirmResult = MessageBox.Show(  $"Bạn có chắc chắn muốn xóa sinh viên:\nMã MH: {maMonHoc}\nTên MH: {tenMonHoc}?", "Xác nhận xóa", MessageBoxButtons.YesNo,  MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = "DELETE FROM MonHoc WHERE MaMH = @MaMH";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaMH", maMonHoc);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa môn học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            selectedRowIndex = -1;
                            ClearForm();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy môn học để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi xóa môn học: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    }
}
