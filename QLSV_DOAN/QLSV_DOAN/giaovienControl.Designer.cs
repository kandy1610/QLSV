namespace QLSV_DOAN
{
    partial class giaovienControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(giaovienControl));
            panel1 = new Panel();
            panel5 = new Panel();
            pictureBox1 = new PictureBox();
            cbsapxep = new ComboBox();
            cbCotTimKiem = new ComboBox();
            txtTimKiem = new TextBox();
            panel7 = new Panel();
            btndatlai = new Button();
            btnxoa = new Button();
            btnsua = new Button();
            btnthem = new Button();
            panel3 = new Panel();
            rdonu = new RadioButton();
            txtgmail = new TextBox();
            rdonam = new RadioButton();
            txtdc = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtsdt = new TextBox();
            txttgv = new TextBox();
            txtmgv = new TextBox();
            tengv = new Label();
            sdtgv = new Label();
            gtgv = new Label();
            magv = new Label();
            dataGridViewgv = new DataGridView();
            txtbc = new TextBox();
            label3 = new Label();
            panel1.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel7.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewgv).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(panel7);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(dataGridViewgv);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 540);
            panel1.TabIndex = 0;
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
            panel5.TabIndex = 23;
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
            // panel7
            // 
            panel7.BackColor = Color.LightBlue;
            panel7.Controls.Add(btndatlai);
            panel7.Controls.Add(btnxoa);
            panel7.Controls.Add(btnsua);
            panel7.Controls.Add(btnthem);
            panel7.Location = new Point(3, 428);
            panel7.Name = "panel7";
            panel7.Size = new Size(514, 109);
            panel7.TabIndex = 17;
            // 
            // btndatlai
            // 
            btndatlai.BackColor = SystemColors.ButtonHighlight;
            btndatlai.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btndatlai.ForeColor = Color.OrangeRed;
            btndatlai.Image = (Image)resources.GetObject("btndatlai.Image");
            btndatlai.ImageAlign = ContentAlignment.MiddleLeft;
            btndatlai.Location = new Point(372, 28);
            btndatlai.Name = "btndatlai";
            btndatlai.RightToLeft = RightToLeft.No;
            btndatlai.Size = new Size(110, 48);
            btndatlai.TabIndex = 17;
            btndatlai.Text = "Đặt lại";
            btndatlai.TextAlign = ContentAlignment.MiddleRight;
            btndatlai.UseVisualStyleBackColor = false;
            btndatlai.Click += btndatlai_Click_1;
            // 
            // btnxoa
            // 
            btnxoa.BackColor = SystemColors.ButtonHighlight;
            btnxoa.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnxoa.ForeColor = Color.OrangeRed;
            btnxoa.Image = (Image)resources.GetObject("btnxoa.Image");
            btnxoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnxoa.Location = new Point(256, 28);
            btnxoa.Name = "btnxoa";
            btnxoa.RightToLeft = RightToLeft.No;
            btnxoa.Size = new Size(110, 48);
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
            btnsua.Location = new Point(142, 28);
            btnsua.Name = "btnsua";
            btnsua.RightToLeft = RightToLeft.No;
            btnsua.Size = new Size(110, 48);
            btnsua.TabIndex = 13;
            btnsua.Text = "Sửa";
            btnsua.TextAlign = ContentAlignment.MiddleRight;
            btnsua.UseVisualStyleBackColor = false;
            btnsua.Click += btnsua_Click_1;
            // 
            // btnthem
            // 
            btnthem.BackColor = SystemColors.ButtonHighlight;
            btnthem.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnthem.ForeColor = Color.OrangeRed;
            btnthem.Image = (Image)resources.GetObject("btnthem.Image");
            btnthem.ImageAlign = ContentAlignment.MiddleLeft;
            btnthem.Location = new Point(26, 28);
            btnthem.Name = "btnthem";
            btnthem.RightToLeft = RightToLeft.No;
            btnthem.Size = new Size(110, 48);
            btnthem.TabIndex = 10;
            btnthem.Text = "Thêm";
            btnthem.TextAlign = ContentAlignment.MiddleRight;
            btnthem.UseVisualStyleBackColor = false;
            btnthem.Click += btnthem_Click_1;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightBlue;
            panel3.Controls.Add(txtbc);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(rdonu);
            panel3.Controls.Add(txtgmail);
            panel3.Controls.Add(rdonam);
            panel3.Controls.Add(txtdc);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(txtsdt);
            panel3.Controls.Add(txttgv);
            panel3.Controls.Add(txtmgv);
            panel3.Controls.Add(tengv);
            panel3.Controls.Add(sdtgv);
            panel3.Controls.Add(gtgv);
            panel3.Controls.Add(magv);
            panel3.Location = new Point(3, 69);
            panel3.Name = "panel3";
            panel3.Size = new Size(514, 353);
            panel3.TabIndex = 18;
            // 
            // rdonu
            // 
            rdonu.AutoSize = true;
            rdonu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdonu.Location = new Point(280, 116);
            rdonu.Name = "rdonu";
            rdonu.Size = new Size(52, 24);
            rdonu.TabIndex = 20;
            rdonu.TabStop = true;
            rdonu.Text = "Nữ";
            rdonu.UseVisualStyleBackColor = true;
            // 
            // txtgmail
            // 
            txtgmail.Location = new Point(165, 270);
            txtgmail.Name = "txtgmail";
            txtgmail.Size = new Size(167, 27);
            txtgmail.TabIndex = 20;
            // 
            // rdonam
            // 
            rdonam.AutoSize = true;
            rdonam.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdonam.Location = new Point(165, 116);
            rdonam.Name = "rdonam";
            rdonam.Size = new Size(64, 24);
            rdonam.TabIndex = 19;
            rdonam.TabStop = true;
            rdonam.Text = "Nam";
            rdonam.UseVisualStyleBackColor = true;
            // 
            // txtdc
            // 
            txtdc.Location = new Point(165, 219);
            txtdc.Name = "txtdc";
            txtdc.Size = new Size(167, 27);
            txtdc.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(84, 277);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 19;
            label1.Text = "Gmail:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(76, 226);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 17;
            label2.Text = "Địa Chỉ:";
            // 
            // txtsdt
            // 
            txtsdt.Location = new Point(165, 167);
            txtsdt.Name = "txtsdt";
            txtsdt.Size = new Size(167, 27);
            txtsdt.TabIndex = 5;
            // 
            // txttgv
            // 
            txttgv.Location = new Point(165, 63);
            txttgv.Name = "txttgv";
            txttgv.Size = new Size(167, 27);
            txttgv.TabIndex = 4;
            // 
            // txtmgv
            // 
            txtmgv.Location = new Point(165, 12);
            txtmgv.Name = "txtmgv";
            txtmgv.Size = new Size(167, 27);
            txtmgv.TabIndex = 1;
            // 
            // tengv
            // 
            tengv.AutoSize = true;
            tengv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tengv.Location = new Point(29, 70);
            tengv.Name = "tengv";
            tengv.Size = new Size(109, 20);
            tengv.TabIndex = 3;
            tengv.Text = "Tên Giáo Viên:";
            // 
            // sdtgv
            // 
            sdtgv.AutoSize = true;
            sdtgv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            sdtgv.Location = new Point(29, 174);
            sdtgv.Name = "sdtgv";
            sdtgv.Size = new Size(109, 20);
            sdtgv.TabIndex = 2;
            sdtgv.Text = "Số Điện Thoại:";
            // 
            // gtgv
            // 
            gtgv.AutoSize = true;
            gtgv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gtgv.Location = new Point(62, 120);
            gtgv.Name = "gtgv";
            gtgv.Size = new Size(76, 20);
            gtgv.TabIndex = 1;
            gtgv.Text = "Giới Tính:";
            // 
            // magv
            // 
            magv.AutoSize = true;
            magv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            magv.Location = new Point(32, 15);
            magv.Name = "magv";
            magv.Size = new Size(106, 20);
            magv.TabIndex = 0;
            magv.Text = "Mã Giáo Viên:";
            // 
            // dataGridViewgv
            // 
            dataGridViewgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewgv.Location = new Point(523, 69);
            dataGridViewgv.Name = "dataGridViewgv";
            dataGridViewgv.RowHeadersWidth = 51;
            dataGridViewgv.Size = new Size(474, 468);
            dataGridViewgv.TabIndex = 17;
            // 
            // txtbc
            // 
            txtbc.Location = new Point(165, 313);
            txtbc.Name = "txtbc";
            txtbc.Size = new Size(167, 27);
            txtbc.TabIndex = 22;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(57, 320);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 21;
            label3.Text = "Bằng Cấp:";
            // 
            // giaovienControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "giaovienControl";
            Size = new Size(1000, 540);
            panel1.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel7.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewgv).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dataGridViewgv;
        private Panel panel3;
        private TextBox txtsdt;
        private TextBox txttgv;
        private TextBox txtmgv;
        private Label tengv;
        private Label sdtgv;
        private Label gtgv;
        private Label magv;
        private Panel panel7;
        private Button btndatlai;
        private Button btnxoa;
        private Button btnsua;
        private Button btnthem;
        private TextBox txtgmail;
        private TextBox txtdc;
        private Label label1;
        private Label label2;
        private Panel panel5;
        private PictureBox pictureBox1;
        private ComboBox cbsapxep;
        private ComboBox cbCotTimKiem;
        private TextBox txtTimKiem;
        private RadioButton rdonu;
        private RadioButton rdonam;
        private TextBox txtbc;
        private Label label3;
    }
}
