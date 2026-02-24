namespace QLSV_DOAN
{
    partial class sinhvienControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sinhvienControl));
            panelsinhvien = new Panel();
            panel5 = new Panel();
            pictureBox1 = new PictureBox();
            cbsapxep = new ComboBox();
            cbCotTimKiem = new ComboBox();
            txtTimKiem = new TextBox();
            label1 = new Label();
            panel7 = new Panel();
            btndatlai = new Button();
            btnxoa = new Button();
            btnsua = new Button();
            btnthem = new Button();
            panel6 = new Panel();
            rdonu = new RadioButton();
            rdonam = new RadioButton();
            txtdc = new TextBox();
            cblop = new ComboBox();
            txtns = new TextBox();
            txtsdt = new TextBox();
            txtht = new TextBox();
            txtmsv = new TextBox();
            ct = new Label();
            sex = new Label();
            diachi = new Label();
            date = new Label();
            lopsv = new Label();
            sdt = new Label();
            name = new Label();
            id = new Label();
            dataGridViewsv = new DataGridView();
            panel2 = new Panel();
            panelsinhvien.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewsv).BeginInit();
            SuspendLayout();
            // 
            // panelsinhvien
            // 
            panelsinhvien.Anchor = AnchorStyles.None;
            panelsinhvien.Controls.Add(panel5);
            panelsinhvien.Controls.Add(label1);
            panelsinhvien.Controls.Add(panel7);
            panelsinhvien.Controls.Add(panel6);
            panelsinhvien.Controls.Add(dataGridViewsv);
            panelsinhvien.Controls.Add(panel2);
            panelsinhvien.Location = new Point(0, 0);
            panelsinhvien.Name = "panelsinhvien";
            panelsinhvien.Size = new Size(1000, 540);
            panelsinhvien.TabIndex = 4;
            // 
            // panel5
            // 
            panel5.Controls.Add(pictureBox1);
            panel5.Controls.Add(cbsapxep);
            panel5.Controls.Add(cbCotTimKiem);
            panel5.Controls.Add(txtTimKiem);
            panel5.Location = new Point(3, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(994, 60);
            panel5.TabIndex = 15;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(22, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(37, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // cbsapxep
            // 
            cbsapxep.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbsapxep.FormattingEnabled = true;
            cbsapxep.Location = new Point(827, 15);
            cbsapxep.Name = "cbsapxep";
            cbsapxep.Size = new Size(151, 33);
            cbsapxep.TabIndex = 3;
            // 
            // cbCotTimKiem
            // 
            cbCotTimKiem.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbCotTimKiem.FormattingEnabled = true;
            cbCotTimKiem.Location = new Point(645, 14);
            cbCotTimKiem.Name = "cbCotTimKiem";
            cbCotTimKiem.Size = new Size(151, 33);
            cbCotTimKiem.TabIndex = 2;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimKiem.Location = new Point(65, 14);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(551, 34);
            txtTimKiem.TabIndex = 0;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.SteelBlue;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(336, 72);
            label1.Name = "label1";
            label1.Size = new Size(283, 38);
            label1.TabIndex = 12;
            label1.Text = "Thông Tin Sinh Viên";
            // 
            // panel7
            // 
            panel7.BackColor = Color.LightBlue;
            panel7.Controls.Add(btndatlai);
            panel7.Controls.Add(btnxoa);
            panel7.Controls.Add(btnsua);
            panel7.Controls.Add(btnthem);
            panel7.Location = new Point(827, 338);
            panel7.Name = "panel7";
            panel7.Size = new Size(170, 199);
            panel7.TabIndex = 4;
            // 
            // btndatlai
            // 
            btndatlai.BackColor = SystemColors.ButtonHighlight;
            btndatlai.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btndatlai.ForeColor = Color.OrangeRed;
            btndatlai.Image = (Image)resources.GetObject("btndatlai.Image");
            btndatlai.ImageAlign = ContentAlignment.MiddleLeft;
            btndatlai.Location = new Point(33, 149);
            btndatlai.Name = "btndatlai";
            btndatlai.RightToLeft = RightToLeft.No;
            btndatlai.Size = new Size(110, 40);
            btndatlai.TabIndex = 17;
            btndatlai.Text = "Đặt lại";
            btndatlai.TextAlign = ContentAlignment.MiddleRight;
            btndatlai.UseVisualStyleBackColor = false;
            btndatlai.Click += btndatlai_Click;
            // 
            // btnxoa
            // 
            btnxoa.BackColor = SystemColors.ButtonHighlight;
            btnxoa.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnxoa.ForeColor = Color.OrangeRed;
            btnxoa.Image = (Image)resources.GetObject("btnxoa.Image");
            btnxoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnxoa.Location = new Point(33, 103);
            btnxoa.Name = "btnxoa";
            btnxoa.RightToLeft = RightToLeft.No;
            btnxoa.Size = new Size(110, 40);
            btnxoa.TabIndex = 15;
            btnxoa.Text = "Xóa";
            btnxoa.TextAlign = ContentAlignment.MiddleRight;
            btnxoa.UseVisualStyleBackColor = false;
            btnxoa.Click += btnxoa_Click;
            // 
            // btnsua
            // 
            btnsua.BackColor = SystemColors.ButtonHighlight;
            btnsua.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnsua.ForeColor = Color.OrangeRed;
            btnsua.Image = (Image)resources.GetObject("btnsua.Image");
            btnsua.ImageAlign = ContentAlignment.MiddleLeft;
            btnsua.Location = new Point(33, 57);
            btnsua.Name = "btnsua";
            btnsua.RightToLeft = RightToLeft.No;
            btnsua.Size = new Size(110, 40);
            btnsua.TabIndex = 13;
            btnsua.Text = "Sửa";
            btnsua.TextAlign = ContentAlignment.MiddleRight;
            btnsua.UseVisualStyleBackColor = false;
            btnsua.Click += btnsua_Click;
            // 
            // btnthem
            // 
            btnthem.BackColor = SystemColors.ButtonHighlight;
            btnthem.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnthem.ForeColor = Color.OrangeRed;
            btnthem.Image = (Image)resources.GetObject("btnthem.Image");
            btnthem.ImageAlign = ContentAlignment.MiddleLeft;
            btnthem.Location = new Point(33, 11);
            btnthem.Name = "btnthem";
            btnthem.RightToLeft = RightToLeft.No;
            btnthem.Size = new Size(110, 40);
            btnthem.TabIndex = 10;
            btnthem.Text = "Thêm";
            btnthem.TextAlign = ContentAlignment.MiddleRight;
            btnthem.UseVisualStyleBackColor = false;
            btnthem.Click += btnthem_Click;
            // 
            // panel6
            // 
            panel6.BackColor = Color.LightBlue;
            panel6.Controls.Add(rdonu);
            panel6.Controls.Add(rdonam);
            panel6.Controls.Add(txtdc);
            panel6.Controls.Add(cblop);
            panel6.Controls.Add(txtns);
            panel6.Controls.Add(txtsdt);
            panel6.Controls.Add(txtht);
            panel6.Controls.Add(txtmsv);
            panel6.Controls.Add(ct);
            panel6.Controls.Add(sex);
            panel6.Controls.Add(diachi);
            panel6.Controls.Add(date);
            panel6.Controls.Add(lopsv);
            panel6.Controls.Add(sdt);
            panel6.Controls.Add(name);
            panel6.Controls.Add(id);
            panel6.Location = new Point(3, 338);
            panel6.Name = "panel6";
            panel6.Size = new Size(818, 199);
            panel6.TabIndex = 3;
            // 
            // rdonu
            // 
            rdonu.AutoSize = true;
            rdonu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdonu.Location = new Point(643, 139);
            rdonu.Name = "rdonu";
            rdonu.Size = new Size(52, 24);
            rdonu.TabIndex = 18;
            rdonu.TabStop = true;
            rdonu.Text = "Nữ";
            rdonu.UseVisualStyleBackColor = true;
            // 
            // rdonam
            // 
            rdonam.AutoSize = true;
            rdonam.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdonam.Location = new Point(527, 138);
            rdonam.Name = "rdonam";
            rdonam.Size = new Size(64, 24);
            rdonam.TabIndex = 17;
            rdonam.TabStop = true;
            rdonam.Text = "Nam";
            rdonam.UseVisualStyleBackColor = true;
            // 
            // txtdc
            // 
            txtdc.Location = new Point(527, 79);
            txtdc.Name = "txtdc";
            txtdc.Size = new Size(180, 27);
            txtdc.TabIndex = 16;
            // 
            // cblop
            // 
            cblop.FormattingEnabled = true;
            cblop.Location = new Point(129, 134);
            cblop.Name = "cblop";
            cblop.Size = new Size(180, 28);
            cblop.TabIndex = 15;
            // 
            // txtns
            // 
            txtns.Location = new Point(527, 23);
            txtns.Name = "txtns";
            txtns.Size = new Size(112, 27);
            txtns.TabIndex = 11;
            // 
            // txtsdt
            // 
            txtsdt.Location = new Point(129, 96);
            txtsdt.Name = "txtsdt";
            txtsdt.Size = new Size(180, 27);
            txtsdt.TabIndex = 10;
            // 
            // txtht
            // 
            txtht.Location = new Point(129, 58);
            txtht.Name = "txtht";
            txtht.Size = new Size(180, 27);
            txtht.TabIndex = 9;
            // 
            // txtmsv
            // 
            txtmsv.Location = new Point(129, 20);
            txtmsv.Name = "txtmsv";
            txtmsv.Size = new Size(180, 27);
            txtmsv.TabIndex = 8;
            // 
            // ct
            // 
            ct.AutoSize = true;
            ct.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ct.Location = new Point(645, 28);
            ct.Name = "ct";
            ct.Size = new Size(94, 17);
            ct.TabIndex = 7;
            ct.Text = "(dd/mm/yyyy)";
            // 
            // sex
            // 
            sex.AutoSize = true;
            sex.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            sex.Location = new Point(448, 139);
            sex.Name = "sex";
            sex.Size = new Size(73, 20);
            sex.TabIndex = 6;
            sex.Text = "Giới tính:";
            // 
            // diachi
            // 
            diachi.AutoSize = true;
            diachi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            diachi.Location = new Point(461, 86);
            diachi.Name = "diachi";
            diachi.Size = new Size(60, 20);
            diachi.TabIndex = 5;
            diachi.Text = "Địa chỉ:";
            // 
            // date
            // 
            date.AutoSize = true;
            date.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            date.Location = new Point(438, 26);
            date.Name = "date";
            date.Size = new Size(83, 20);
            date.TabIndex = 4;
            date.Text = "Ngày sinh:";
            // 
            // lopsv
            // 
            lopsv.AutoSize = true;
            lopsv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lopsv.Location = new Point(84, 137);
            lopsv.Name = "lopsv";
            lopsv.Size = new Size(39, 20);
            lopsv.TabIndex = 3;
            lopsv.Text = "Lớp:";
            // 
            // sdt
            // 
            sdt.AutoSize = true;
            sdt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            sdt.Location = new Point(19, 99);
            sdt.Name = "sdt";
            sdt.Size = new Size(104, 20);
            sdt.TabIndex = 2;
            sdt.Text = "Số điện thoại:";
            // 
            // name
            // 
            name.AutoSize = true;
            name.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            name.Location = new Point(43, 61);
            name.Name = "name";
            name.Size = new Size(80, 20);
            name.TabIndex = 1;
            name.Text = "Họ và tên:";
            // 
            // id
            // 
            id.AutoSize = true;
            id.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            id.Location = new Point(22, 23);
            id.Name = "id";
            id.Size = new Size(101, 20);
            id.TabIndex = 0;
            id.Text = "Mã sinh viên:";
            // 
            // dataGridViewsv
            // 
            dataGridViewsv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewsv.Location = new Point(3, 119);
            dataGridViewsv.Name = "dataGridViewsv";
            dataGridViewsv.RowHeadersWidth = 51;
            dataGridViewsv.Size = new Size(994, 213);
            dataGridViewsv.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.BackColor = Color.SteelBlue;
            panel2.Location = new Point(3, 69);
            panel2.Name = "panel2";
            panel2.Size = new Size(994, 44);
            panel2.TabIndex = 14;
            // 
            // sinhvienControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelsinhvien);
            Name = "sinhvienControl";
            Size = new Size(1000, 540);
            panelsinhvien.ResumeLayout(false);
            panelsinhvien.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel7.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewsv).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelsinhvien;
        private Label label1;
        private Panel panel7;
        private Button btndatlai;
        private Button btnxoa;
        private Button btnsua;
        private Button btnthem;
        private Panel panel6;
        private TextBox txtdc;
        private ComboBox cblop;
        private TextBox txtns;
        private TextBox txtsdt;
        private TextBox txtht;
        private TextBox txtmsv;
        private Label ct;
        private Label sex;
        private Label diachi;
        private Label date;
        private Label lopsv;
        private Label sdt;
        private Label name;
        private Label id;
        private DataGridView dataGridViewsv;
        private Panel panel2;
        private Panel panel5;
        private ComboBox cbsapxep;
        private ComboBox cbCotTimKiem;
        private TextBox txtTimKiem;
        private PictureBox pictureBox1;
        private RadioButton rdonu;
        private RadioButton rdonam;
    }
}
