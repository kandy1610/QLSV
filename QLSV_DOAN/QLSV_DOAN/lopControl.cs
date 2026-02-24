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
    public partial class lopControl : UserControl
    {
        string connectionString = ConfigurationManager.ConnectionStrings["QLSV"].ConnectionString; private DataTable admin = new DataTable();
        private DataTable dt = new DataTable();
        private bool isEditMode = false;
        private int selectedRowIndex = -1;
        public lopControl()
        {
            InitializeComponent();
            LoadData();
            LoadComboBoxColumns();
            LoadComboBoxSort();
            cbsapxep.SelectedIndexChanged += comboBoxSort;  
            dataGridViewlop.CellClick += dataGridViewlop_CellClick_1;
            txtss.Click += txtss_Click;
            txtss.Enter += txtss_Enter;
        }
        private void LoadData()
        {
            string query = "SELECT * FROM Lop";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                dt.Clear();
                adapter.Fill(dt);

            }
            txtss.ReadOnly = true;
            txtss.BackColor = Color.LightGray;
            dataGridViewlop.DataSource = dt;
            dataGridViewlop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewlop.RowHeadersVisible = false;
            dataGridViewlop.ReadOnly = true;
            LoadComboBoxKhoa();
        }

        private void panellop_Paint(object sender, PaintEventArgs e)
        {

        }
        private void txtTimKiem_TextChanged_1(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            string selectedColumn = cbCotTimKiem.SelectedItem?.ToString() ?? "";

            if (!string.IsNullOrEmpty(keyword) && !string.IsNullOrEmpty(selectedColumn))
            {
                DataView dv = dt.DefaultView;

                if (selectedColumn == "SiSo")
                {
                    if (int.TryParse(keyword, out int searchNumber))
                    {
                        dv.RowFilter = $"[{selectedColumn}] = {searchNumber}";
                    }
                    else
                    {
                        dv.RowFilter = $"Convert([{selectedColumn}], 'System.String') LIKE '%{keyword}%'";
                    }
                }
                else
                {
                    dv.RowFilter = $"[{selectedColumn}] LIKE '%{keyword}%'";
                }

                dataGridViewlop.DataSource = dv;
            }
            else
            {
                dt.DefaultView.RowFilter = string.Empty;
                dataGridViewlop.DataSource = dt;
            }
        }
        private void LoadComboBoxColumns()
        {
            cbCotTimKiem.Items.Clear();
            cbCotTimKiem.Items.Add("MaLop");
            cbCotTimKiem.Items.Add("TenLop");
            cbCotTimKiem.Items.Add("MaKhoa");
            cbCotTimKiem.Items.Add("SiSo");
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
                dataGridViewlop.DataSource = dt;

                lastSortDirection = newDirection;

                cbsapxep.SelectedItem = lastSortDirection == "ASC" ? "A-Z" : "Z-A";
            }
        }
        //Thêm
        private void btnthem_Click(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền thêm lớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isEditMode)
            {
                MessageBox.Show("Đang trong quá trình sửa thông tin, không thể 'Thêm'. Vui lòng hoàn tất việc sửa hoặc hủy bỏ trước khi thêm lớp mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string MaLop = txtml.Text.Trim();
            string TenLop = txttl.Text.Trim();
            string MaKhoa = cbmk.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(MaLop) || string.IsNullOrEmpty(TenLop))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                //mal trung
                string checkQuery = "SELECT COUNT(*) FROM Khoa WHERE MaLop = @MaLop";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@MaLop", MaLop);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Mã lớp đã tồn tại, vui lòng nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string sql = "INSERT INTO Lop (MaLop, TenLop, MaKhoa, SiSo) " + "VALUES (@MaLop, @TenLop, @MaKhoa, 0)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaLop", MaLop);
                cmd.Parameters.AddWithValue("@TenLop", TenLop);
                cmd.Parameters.AddWithValue("@MaKhoa", MaKhoa);

                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Thêm Lớp thành công!");
            LoadData();
            ClearForm();
        }
        private void ClearForm()
        {
            txtml.Clear();
            txttl.Clear();
            txtss.Clear();
            txtml.Focus();
            if (cbmk.Items.Count > 0)
            {
                cbmk.SelectedIndex = 0;
            }
        }
        private void LoadComboBoxKhoa()
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT MaKhoa FROM Khoa";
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

            if (cbmk.Items.Count > 0)
            {
                cbmk.SelectedIndex = 0;
            }
        }
        //Button Sửa
        private void LoadDataToForm(int rowIndex)
        {
            try
            {
                DataGridViewRow row = dataGridViewlop.Rows[rowIndex];

                txtml.Text = row.Cells["MaLop"].Value?.ToString() ?? "";
                txttl.Text = row.Cells["TenLop"].Value?.ToString() ?? "";
                txtss.Text = row.Cells["SiSo"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi khi load dữ liệu: {ex.Message}");
            }
        }
        private void SetMaGvReadOnly(bool readOnly)
        {
            txtml.ReadOnly = readOnly;
            if (readOnly)
            {
                txtml.BackColor = Color.LightGray;
            }
            else
            {
                txtml.BackColor = Color.White;
            }
        }
        private void btnsua_Click_1(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền sửa lớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                MessageBox.Show("Đã load thông tin lên form. MaLop không thể thay đổi. Hãy chỉnh sửa thông tin khác và nhấn 'Sửa' lần nữa để lưu thay đổi.");
                return;
            }

            string MaLop = txtml.Text.Trim();
            string TenLop = txttl.Text.Trim();

            if (string.IsNullOrEmpty(MaLop) || string.IsNullOrEmpty(TenLop))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE Lop SET TenLop = @TenLop WHERE MaLop = @MaLop";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaLop", MaLop);
                cmd.Parameters.AddWithValue("@TenLop", TenLop);

                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật lớp thành công!");
                    LoadData();
                    ResetEditMode();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy lớp để cập nhật!");
                }
            }
        }
        private void ResetEditMode()
        {
            isEditMode = false;
            selectedRowIndex = -1;
            SetMaGvReadOnly(false);
        }
        private void dataGridViewlop_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewlop.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;
                isEditMode = false;
            }
        }
        private void dataGridViewlop_CellClick_1(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewlop.Rows.Count)
            {
                selectedRowIndex = e.RowIndex;

                isEditMode = false;
                dataGridViewlop.ClearSelection();
                dataGridViewlop.Rows[selectedRowIndex].Selected = true;
            }
        }
        //Xóa
        private void btnxoa_Click_1(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền xóa lớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (CheckEditModeWarning("Xóa"))
                return;

            if (selectedRowIndex == -1 || selectedRowIndex >= dataGridViewlop.Rows.Count)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataGridViewRow selectedRow = dataGridViewlop.Rows[selectedRowIndex];
                string malop = selectedRow.Cells["MaLop"].Value?.ToString() ?? "";
                string tenlop = selectedRow.Cells["TenLop"].Value?.ToString() ?? "";

                object sisovalue = selectedRow.Cells["SiSo"].Value;
                int siso = 0;
                if (sisovalue != null && int.TryParse(sisovalue.ToString(), out siso))

                    if (string.IsNullOrEmpty(malop))
                    {
                        MessageBox.Show("Không thể xác định mã lớp để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                if (siso > 0)
                {
                    MessageBox.Show("Có sinh viên học trong lớp này, thay đổi bảng sinh viên để xóa lớp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa lớp:\nMã lớp: {malop}\nTên lớp: {tenlop}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = "DELETE FROM Lop WHERE MaLop = @MaLop";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaLop", malop);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa lớp thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            selectedRowIndex = -1;
                            ClearForm();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy lớp để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi xóa lớp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void txtss_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Sỉ số chỉ thay đổi khi \"Thêm\" \"Sửa\" \"Xóa\" ở bảng Sinh Viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtss_Enter(object? sender, EventArgs e)
        {
            MessageBox.Show("Sỉ số chỉ thay đổi khi \"Thêm\" \"Sửa\" \"Xóa\" ở bảng Sinh Viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
