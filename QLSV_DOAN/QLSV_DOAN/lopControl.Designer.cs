namespace QLSV_DOAN
{
    partial class lopControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(lopControl));
            panellop = new Panel();
            panel5 = new Panel();
            pictureBox1 = new PictureBox();
            cbsapxep = new ComboBox();
            cbCotTimKiem = new ComboBox();
            txtTimKiem = new TextBox();
            panel4 = new Panel();
            btndatlai = new Button();
            btnthem = new Button();
            btnxoa = new Button();
            btnsua = new Button();
            dataGridViewlop = new DataGridView();
            panel3 = new Panel();
            cbmk = new ComboBox();
            txtss = new TextBox();
            txttl = new TextBox();
            txtml = new TextBox();
            tenlop = new Label();
            siso = new Label();
            makhoa = new Label();
            malop = new Label();
            panel2 = new Panel();
            tieudelop = new Label();
            panellop.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewlop).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panellop
            // 
            panellop.Controls.Add(panel5);
            panellop.Controls.Add(panel4);
            panellop.Controls.Add(dataGridViewlop);
            panellop.Controls.Add(panel3);
            panellop.Controls.Add(panel2);
            panellop.Location = new Point(0, 0);
            panellop.Name = "panellop";
            panellop.Size = new Size(1000, 540);
            panellop.TabIndex = 1;
            panellop.Paint += panellop_Paint;
            // 
            // panel5
            // 
            panel5.Controls.Add(pictureBox1);
            panel5.Controls.Add(cbsapxep);
            panel5.Controls.Add(cbCotTimKiem);
            panel5.Controls.Add(txtTimKiem);
            panel5.Location = new Point(3, 8);
            panel5.Name = "panel5";
            panel5.Size = new Size(994, 60);
            panel5.TabIndex = 24;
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
            txtTimKiem.TextChanged += txtTimKiem_TextChanged_1;
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightBlue;
            panel4.Controls.Add(btndatlai);
            panel4.Controls.Add(btnthem);
            panel4.Controls.Add(btnxoa);
            panel4.Controls.Add(btnsua);
            panel4.Location = new Point(3, 388);
            panel4.Name = "panel4";
            panel4.Size = new Size(313, 149);
            panel4.TabIndex = 2;
            // 
            // btndatlai
            // 
            btndatlai.BackColor = SystemColors.ButtonHighlight;
            btndatlai.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btndatlai.ForeColor = Color.OrangeRed;
            btndatlai.Image = (Image)resources.GetObject("btndatlai.Image");
            btndatlai.ImageAlign = ContentAlignment.MiddleLeft;
            btndatlai.Location = new Point(163, 78);
            btndatlai.Name = "btndatlai";
            btndatlai.RightToLeft = RightToLeft.No;
            btndatlai.Size = new Size(110, 48);
            btndatlai.TabIndex = 21;
            btndatlai.Text = "Đặt lại";
            btndatlai.TextAlign = ContentAlignment.MiddleRight;
            btndatlai.UseVisualStyleBackColor = false;
            btndatlai.Click += btndatlai_Click;
            // 
            // btnthem
            // 
            btnthem.BackColor = SystemColors.ButtonHighlight;
            btnthem.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnthem.ForeColor = Color.OrangeRed;
            btnthem.Image = (Image)resources.GetObject("btnthem.Image");
            btnthem.ImageAlign = ContentAlignment.MiddleLeft;
            btnthem.Location = new Point(30, 24);
            btnthem.Name = "btnthem";
            btnthem.RightToLeft = RightToLeft.No;
            btnthem.Size = new Size(110, 48);
            btnthem.TabIndex = 18;
            btnthem.Text = "Thêm";
            btnthem.TextAlign = ContentAlignment.MiddleRight;
            btnthem.UseVisualStyleBackColor = false;
            btnthem.Click += btnthem_Click;
            // 
            // btnxoa
            // 
            btnxoa.BackColor = SystemColors.ButtonHighlight;
            btnxoa.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnxoa.ForeColor = Color.OrangeRed;
            btnxoa.Image = (Image)resources.GetObject("btnxoa.Image");
            btnxoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnxoa.Location = new Point(30, 78);
            btnxoa.Name = "btnxoa";
            btnxoa.RightToLeft = RightToLeft.No;
            btnxoa.Size = new Size(110, 48);
            btnxoa.TabIndex = 20;
            btnxoa.Text = "Xóa";
            btnxoa.TextAlign = ContentAlignment.MiddleRight;
            btnxoa.UseVisualStyleBackColor = false;
            btnxoa.Click += btnxoa_Click_1;
            // 
            // btnsua
            // 
            btnsua.BackColor = SystemColors.ButtonHighlight;
            btnsua.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnsua.ForeColor = Color.OrangeRed;
            btnsua.Image = (Image)resources.GetObject("btnsua.Image");
            btnsua.ImageAlign = ContentAlignment.MiddleLeft;
            btnsua.Location = new Point(163, 24);
            btnsua.Name = "btnsua";
            btnsua.RightToLeft = RightToLeft.No;
            btnsua.Size = new Size(110, 48);
            btnsua.TabIndex = 19;
            btnsua.Text = "Sửa";
            btnsua.TextAlign = ContentAlignment.MiddleRight;
            btnsua.UseVisualStyleBackColor = false;
            btnsua.Click += btnsua_Click_1;
            // 
            // dataGridViewlop
            // 
            dataGridViewlop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewlop.Location = new Point(322, 131);
            dataGridViewlop.Name = "dataGridViewlop";
            dataGridViewlop.RowHeadersWidth = 51;
            dataGridViewlop.Size = new Size(675, 406);
            dataGridViewlop.TabIndex = 2;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightBlue;
            panel3.Controls.Add(cbmk);
            panel3.Controls.Add(txtss);
            panel3.Controls.Add(txttl);
            panel3.Controls.Add(txtml);
            panel3.Controls.Add(tenlop);
            panel3.Controls.Add(siso);
            panel3.Controls.Add(makhoa);
            panel3.Controls.Add(malop);
            panel3.Location = new Point(3, 131);
            panel3.Name = "panel3";
            panel3.Size = new Size(313, 251);
            panel3.TabIndex = 1;
            // 
            // cbmk
            // 
            cbmk.FormattingEnabled = true;
            cbmk.Location = new Point(125, 137);
            cbmk.Name = "cbmk";
            cbmk.Size = new Size(167, 28);
            cbmk.TabIndex = 16;
            // 
            // txtss
            // 
            txtss.Location = new Point(125, 187);
            txtss.Name = "txtss";
            txtss.Size = new Size(167, 27);
            txtss.TabIndex = 5;
            // 
            // txttl
            // 
            txttl.Location = new Point(125, 83);
            txttl.Name = "txttl";
            txttl.Size = new Size(167, 27);
            txttl.TabIndex = 4;
            // 
            // txtml
            // 
            txtml.Location = new Point(125, 32);
            txtml.Name = "txtml";
            txtml.Size = new Size(167, 27);
            txtml.TabIndex = 1;
            // 
            // tenlop
            // 
            tenlop.AutoSize = true;
            tenlop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tenlop.Location = new Point(25, 90);
            tenlop.Name = "tenlop";
            tenlop.Size = new Size(68, 20);
            tenlop.TabIndex = 3;
            tenlop.Text = "Tên Lớp:";
            // 
            // siso
            // 
            siso.AutoSize = true;
            siso.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            siso.Location = new Point(47, 194);
            siso.Name = "siso";
            siso.Size = new Size(46, 20);
            siso.TabIndex = 2;
            siso.Text = "Sỉ Số:";
            // 
            // makhoa
            // 
            makhoa.AutoSize = true;
            makhoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            makhoa.Location = new Point(18, 137);
            makhoa.Name = "makhoa";
            makhoa.Size = new Size(75, 20);
            makhoa.TabIndex = 1;
            makhoa.Text = "Mã Khoa:";
            // 
            // malop
            // 
            malop.AutoSize = true;
            malop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            malop.Location = new Point(28, 39);
            malop.Name = "malop";
            malop.Size = new Size(65, 20);
            malop.TabIndex = 0;
            malop.Text = "Mã Lớp:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.SteelBlue;
            panel2.Controls.Add(tieudelop);
            panel2.Location = new Point(3, 74);
            panel2.Name = "panel2";
            panel2.Size = new Size(994, 51);
            panel2.TabIndex = 0;
            // 
            // tieudelop
            // 
            tieudelop.AutoSize = true;
            tieudelop.Font = new Font("Calisto MT", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tieudelop.Location = new Point(374, 10);
            tieudelop.Name = "tieudelop";
            tieudelop.Size = new Size(198, 32);
            tieudelop.TabIndex = 0;
            tieudelop.Text = "Thông Tin Lớp";
            // 
            // lopControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panellop);
            Name = "lopControl";
            Size = new Size(1000, 540);
            panellop.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewlop).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panellop;
        private Panel panel4;
        private DataGridView dataGridViewlop;
        private Panel panel3;
        private ComboBox cbmk;
        private TextBox txtss;
        private TextBox txttl;
        private TextBox txtml;
        private Label tenlop;
        private Label siso;
        private Label makhoa;
        private Label malop;
        private Panel panel2;
        private Label tieudelop;
        private Panel panel5;
        private PictureBox pictureBox1;
        private ComboBox cbsapxep;
        private ComboBox cbCotTimKiem;
        private TextBox txtTimKiem;
        private Button btndatlai;
        private Button btnthem;
        private Button btnxoa;
        private Button btnsua;
    }
}
