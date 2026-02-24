using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Windows.Forms;
using Microsoft.Data.SqlClient.DataClassification;

namespace QLSV_DOAN
{

    public partial class Sinhvien : Form
    {

        private string HoTen;
        public Sinhvien(string HoTen)
        {
            InitializeComponent();
            SetupMainForm();
            UpdateWelcomeMessage();
            this.Load += Sinhvien_Load;

            this.HoTen = HoTen;
            lbuser.Text = HoTen;
        }
        private sinhvienControl? ucSinhVien;
        private lopControl? ucLop;

        private void SetupMainForm()
        {
            if (CurrentUser.IsTeacher)
            {
                MessageBox.Show($"Chào mừng {CurrentUser.FullName}!\nBạn đang đăng nhập với quyền Giáo viên (chỉ xem).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Chào mừng {CurrentUser.FullName}!\nBạn đang đăng nhập với quyền Quản trị viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateWelcomeMessage()
        {
            string roleText = CurrentUser.IsAdmin ? "Quản trị viên" : "Giáo viên";
            this.Text = $"{CurrentUser.FullName} ({roleText})";
        }
        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void menuPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void sv_Click(object sender, EventArgs e)
        {
            sinhvienControl svControl = new sinhvienControl();
            ShowControl(svControl);
        }

        private void Sinhvien_Load(object? sender, EventArgs e)
        {
            string roleText = CurrentUser.IsAdmin ? "Quản trị viên" : "Giáo viên";
            lbuser.Text = $"{CurrentUser.FullName} ({roleText})";

            ucSinhVien = new sinhvienControl();

            ShowControl(ucSinhVien);
            this.MaximizeBox = false;
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lopsv_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }
        private void ShowControl(UserControl control)
        {
            panelevent.Controls.Clear();  
            control.Dock = DockStyle.Fill;     
            panelevent.Controls.Add(control);
        }
        private void lop_Click(object sender, EventArgs e)
        {
            lopControl lopControl = new lopControl();
            ShowControl(lopControl);
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void mon_Click(object sender, EventArgs e)
        {
            monhocControl mhControl = new monhocControl();
            ShowControl(mhControl);
        }

        private void khoa_Click(object sender, EventArgs e)
        {
            khoaControl kControl = new khoaControl();
            ShowControl(kControl);
        }

        private void diem_Click(object sender, EventArgs e)
        {
            diemControl dControl = new diemControl();
            ShowControl(dControl);
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

        }

        private void giaovien_Click(object sender, EventArgs e)
        {
            giaovienControl gvControl = new giaovienControl();
            ShowControl(gvControl);
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picuser_Click(object sender, EventArgs e)
        {
            ShowAccountForm();
        }
        private void lbuser_Click(object sender, EventArgs e)
        {
            ShowAccountForm();
        }
        private void ShowAccountForm()
        {
            try
            {
                string hoTenNguoiDung = HoTen;
                Taikhoan formTaiKhoan = new Taikhoan(hoTenNguoiDung);

                if (!formTaiKhoan.IsDisposed)
                {
                    formTaiKhoan.ShowDialog();
                }

                formTaiKhoan.Dispose();
            }
            catch (ObjectDisposedException)
            {
                MessageBox.Show("");
            }
        }

        private void btndx_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                Dangnhap formDangnhap = new Dangnhap();
                formDangnhap.Show();
                this.Close();
            }
        }
    }
}
