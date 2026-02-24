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
    public partial class khoaControl : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["QLSV"].ConnectionString; private DataTable admin = new DataTable();
        private DataTable dt = new DataTable();
        private bool isEditMode = false;
        private int selectedRowIndex = -1;
        public khoaControl()
        {
            InitializeComponent();
            LoadData();
            LoadComboBoxColumns();
            LoadComboBoxSort();
            cbsapxep.SelectedIndexChanged += comboBoxSort;
            dataGridViewk.CellClick += dataGridViewk_CellClick;
        }
        private void LoadData()
        {
            string query = "SELECT * FROM Khoa";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                dt.Clear();
                adapter.Fill(dt);

            }
            dataGridViewk.DataSource = dt;
            dataGridViewk.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewk.ReadOnly = true;
            dataGridViewk.RowHeadersVisible = false;
        }
        private void khoaControl_Load(object sender, EventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtTimKiem_TextChanged_1(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            string selectedColumn = cbCotTimKiem.SelectedItem?.ToString() ?? "";

            if (!string.IsNullOrEmpty(keyword) && !string.IsNullOrEmpty(selectedColumn))
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"[{selectedColumn}] LIKE '%{keyword}%'";
                dataGridViewk.DataSource = dv;
            }
            else
            {
                dt.DefaultView.RowFilter = string.Empty;
                dataGridViewk.DataSource = dt;
            }
        }
        private void LoadComboBoxColumns()
        {
            cbCotTimKiem.Items.Clear();
            cbCotTimKiem.Items.Add("MaKhoa");
            cbCotTimKiem.Items.Add("TenKhoa");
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
                dataGridViewk.DataSource = dt;

                lastSortDirection = newDirection;

                cbsapxep.SelectedItem = lastSortDirection == "ASC" ? "A-Z" : "Z-A";
            }
        }

        //Thêm
        private void btnthem_Click_1(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền thêm khoa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (isEditMode)
            {
                MessageBox.Show("Đang trong quá trình sửa thông tin, không thể 'Thêm'. Vui lòng hoàn tất việc sửa hoặc hủy bỏ trước khi thêm khoa mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string MaKhoa = txtmk.Text.Trim();
            string TenKhoa = txttk.Text.Trim();

            if (string.IsNullOrEmpty(MaKhoa) || string.IsNullOrEmpty(TenKhoa))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                //mak trung
                string checkQuery = "SELECT COUNT(*) FROM Khoa WHERE MaKhoa = @MaKhoa";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@MaKhoa", MaKhoa);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Mã khoa đã tồn tại, vui lòng nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string sql = "INSERT INTO Khoa (MaKhoa, TenKhoa) " + "VALUES (@MaKhoa, @TenKhoa)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaKhoa", MaKhoa);
                cmd.Parameters.AddWithValue("@TenKhoa", TenKhoa);
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Thêm khoa thành công!");
            LoadData();
            ClearForm();
        }
        private void ClearForm()
        {
            txtmk.Clear();
            txttk.Clear();
            SetMaKhoaReadOnly(false);
            txtmk.Focus();
        }
        //Button Sửa
        private void LoadDataToForm(int rowIndex)
        {
            try
            {
                DataGridViewRow row = dataGridViewk.Rows[rowIndex];

                txtmk.Text = row.Cells["MaKhoa"].Value?.ToString() ?? "";
                txttk.Text = row.Cells["TenKhoa"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi khi load dữ liệu: {ex.Message}");
            }
        }
        private void SetMaKhoaReadOnly(bool readOnly)
        {
            txtmk.ReadOnly = readOnly;
            if (readOnly)
            {
                txtmk.BackColor = Color.LightGray;
            }
            else
            {
                txtmk.BackColor = Color.White;
            }
        }
        private void btnsua_Click_1(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền sửa khoa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                SetMaKhoaReadOnly(true);

                MessageBox.Show("Đã load thông tin lên form. MaKhoa không thể thay đổi. Hãy chỉnh sửa thông tin khác và nhấn 'Sửa' lần nữa để lưu thay đổi.");
                return;
            }

            string MaKhoa = txtmk.Text.Trim();
            string TenKhoa = txttk.Text.Trim();

            if (string.IsNullOrEmpty(MaKhoa) || string.IsNullOrEmpty(TenKhoa))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE Khoa SET TenKhoa = @TenKhoa WHERE MaKhoa = @MaKhoa";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaKhoa", MaKhoa);
                cmd.Parameters.AddWithValue("@TenKhoa", TenKhoa);

                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật khoa thành công!");
                    LoadData();
                    ResetEditMode();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khoa để cập nhật!");
                }
            }
        }
        private void ResetEditMode()
        {
            isEditMode = false;
            selectedRowIndex = -1;
            SetMaKhoaReadOnly(false);
        }
        private void dataGridViewk_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewk.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;
                isEditMode = false;
            }
        }
        private void dataGridViewk_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewk.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;

                isEditMode = false;
                dataGridViewk.ClearSelection();
                dataGridViewk.Rows[selectedRowIndex].Selected = true;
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
                MessageBox.Show("Bạn không có quyền xóa khoa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (CheckEditModeWarning("Xóa"))
                return;

            if (selectedRowIndex == -1 || selectedRowIndex >= dataGridViewk.Rows.Count)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataGridViewRow selectedRow = dataGridViewk.Rows[selectedRowIndex];
                string maKhoa = selectedRow.Cells["MaKhoa"].Value?.ToString() ?? "";
                string tenKhoa = selectedRow.Cells["TenKhoa"].Value?.ToString() ?? "";

                if (string.IsNullOrEmpty(maKhoa))
                {
                    MessageBox.Show("Không thể xác định mã khoa để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirmResult = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa khoa:\nMã Khoa: {maKhoa}\nTên Khoa: {tenKhoa}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = "DELETE FROM Khoa WHERE MaKhoa = @MaKhoa";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaKhoa", maKhoa);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa khoa thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadData();

                            selectedRowIndex = -1;

                            ClearForm();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy khoa để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi xóa khoa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
