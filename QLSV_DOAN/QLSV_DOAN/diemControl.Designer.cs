namespace QLSV_DOAN
{
    partial class diemControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(diemControl));
            panel1 = new Panel();
            panel2 = new Panel();
            cbmsv = new ComboBox();
            cbmmh = new ComboBox();
            txthk2 = new TextBox();
            txthk1 = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel7 = new Panel();
            btndatlai = new Button();
            btntt = new Button();
            btnthem = new Button();
            btnxoa = new Button();
            btnsua = new Button();
            panel3 = new Panel();
            pictureBox1 = new PictureBox();
            cbsapxep = new ComboBox();
            cbCotTimKiem = new ComboBox();
            txtTimKiem = new TextBox();
            dataGridViewd = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel7.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewd).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel7);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(dataGridViewd);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 540);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightBlue;
            panel2.Controls.Add(cbmsv);
            panel2.Controls.Add(cbmmh);
            panel2.Controls.Add(txthk2);
            panel2.Controls.Add(txthk1);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(3, 349);
            panel2.Name = "panel2";
            panel2.Size = new Size(818, 188);
            panel2.TabIndex = 28;
            // 
            // cbmsv
            // 
            cbmsv.FormattingEnabled = true;
            cbmsv.Location = new Point(168, 52);
            cbmsv.Name = "cbmsv";
            cbmsv.Size = new Size(212, 28);
            cbmsv.TabIndex = 9;
            // 
            // cbmmh
            // 
            cbmmh.FormattingEnabled = true;
            cbmmh.Location = new Point(168, 105);
            cbmmh.Name = "cbmmh";
            cbmmh.Size = new Size(212, 28);
            cbmmh.TabIndex = 8;
            // 
            // txthk2
            // 
            txthk2.Location = new Point(548, 104);
            txthk2.Name = "txthk2";
            txthk2.Size = new Size(212, 27);
            txthk2.TabIndex = 7;
            // 
            // txthk1
            // 
            txthk1.Location = new Point(548, 52);
            txthk1.Name = "txthk1";
            txthk1.Size = new Size(212, 27);
            txthk1.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(430, 108);
            label3.Name = "label3";
            label3.Size = new Size(112, 20);
            label3.TabIndex = 3;
            label3.Text = "Điểm học kỳ 2:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(430, 56);
            label4.Name = "label4";
            label4.Size = new Size(112, 20);
            label4.TabIndex = 2;
            label4.Text = "Điểm học kỳ 1:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(61, 107);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 1;
            label2.Text = "Mã môn học:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(61, 55);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã sinh viên:";
            // 
            // panel7
            // 
            panel7.BackColor = Color.LightBlue;
            panel7.Controls.Add(btndatlai);
            panel7.Controls.Add(btntt);
            panel7.Controls.Add(btnthem);
            panel7.Controls.Add(btnxoa);
            panel7.Controls.Add(btnsua);
            panel7.Location = new Point(827, 70);
            panel7.Name = "panel7";
            panel7.Size = new Size(170, 467);
            panel7.TabIndex = 27;
            // 
            // btndatlai
            // 
            btndatlai.BackColor = SystemColors.ButtonHighlight;
            btndatlai.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btndatlai.ForeColor = Color.OrangeRed;
            btndatlai.Image = (Image)resources.GetObject("btndatlai.Image");
            btndatlai.ImageAlign = ContentAlignment.MiddleLeft;
            btndatlai.Location = new Point(30, 383);
            btndatlai.Name = "btndatlai";
            btndatlai.RightToLeft = RightToLeft.No;
            btndatlai.Size = new Size(110, 48);
            btndatlai.TabIndex = 25;
            btndatlai.Text = "Đặt lại";
            btndatlai.TextAlign = ContentAlignment.MiddleRight;
            btndatlai.UseVisualStyleBackColor = false;
            btndatlai.Click += btndatlai_Click;
            // 
            // btntt
            // 
            btntt.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btntt.Location = new Point(19, 37);
            btntt.Name = "btntt";
            btntt.Size = new Size(133, 48);
            btntt.TabIndex = 26;
            btntt.Text = "Xem Thông Tin";
            btntt.Click += btntt_Click;
            // 
            // btnthem
            // 
            btnthem.BackColor = SystemColors.ButtonHighlight;
            btnthem.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnthem.ForeColor = Color.OrangeRed;
            btnthem.Image = (Image)resources.GetObject("btnthem.Image");
            btnthem.ImageAlign = ContentAlignment.MiddleLeft;
            btnthem.Location = new Point(30, 149);
            btnthem.Name = "btnthem";
            btnthem.RightToLeft = RightToLeft.No;
            btnthem.Size = new Size(110, 48);
            btnthem.TabIndex = 22;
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
            btnxoa.Location = new Point(30, 303);
            btnxoa.Name = "btnxoa";
            btnxoa.RightToLeft = RightToLeft.No;
            btnxoa.Size = new Size(110, 48);
            btnxoa.TabIndex = 24;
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
            btnsua.Location = new Point(30, 224);
            btnsua.Name = "btnsua";
            btnsua.RightToLeft = RightToLeft.No;
            btnsua.Size = new Size(110, 48);
            btnsua.TabIndex = 23;
            btnsua.Text = "Sửa";
            btnsua.TextAlign = ContentAlignment.MiddleRight;
            btnsua.UseVisualStyleBackColor = false;
            btnsua.Click += btnsua_Click_1;
            // 
            // panel3
            // 
            panel3.Controls.Add(pictureBox1);
            panel3.Controls.Add(cbsapxep);
            panel3.Controls.Add(cbCotTimKiem);
            panel3.Controls.Add(txtTimKiem);
            panel3.Location = new Point(3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(994, 60);
            panel3.TabIndex = 26;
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
            // dataGridViewd
            // 
            dataGridViewd.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewd.Location = new Point(3, 70);
            dataGridViewd.Name = "dataGridViewd";
            dataGridViewd.RowHeadersWidth = 51;
            dataGridViewd.Size = new Size(818, 273);
            dataGridViewd.TabIndex = 0;
            // 
            // diemControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "diemControl";
            Size = new Size(1000, 540);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel7.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewd).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dataGridViewd;
        private TextBox txthk2;
        private Panel panel3;
        private PictureBox pictureBox1;
        private ComboBox cbsapxep;
        private ComboBox cbCotTimKiem;
        private TextBox txtTimKiem;
        private Panel panel7;
        private Button btntt;
        private Panel panel2;
        private Label label3;
        private Label label4;
        private Label label2;
        private Label label1;
        private Button btndatlai;
        private Button btnthem;
        private Button btnxoa;
        private Button btnsua;
        private TextBox txthk1;
        private ComboBox cbmmh;
        private ComboBox cbmsv;
    }
}
