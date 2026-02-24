namespace QLSV_DOAN
{
    partial class monhocControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(monhocControl));
            panel1 = new Panel();
            panel3 = new Panel();
            pictureBox1 = new PictureBox();
            cbsapxep = new ComboBox();
            cbCotTimKiem = new ComboBox();
            txtTimKiem = new TextBox();
            dataGridViewmh = new DataGridView();
            panel2 = new Panel();
            btndatlai = new Button();
            btnsua = new Button();
            btnxoa = new Button();
            btnthem = new Button();
            panel4 = new Panel();
            label5 = new Label();
            label6 = new Label();
            txtstc = new TextBox();
            label4 = new Label();
            txttmh = new TextBox();
            txtmmh = new TextBox();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            cbmgv = new ComboBox();
            cbmk = new ComboBox();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewmh).BeginInit();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(dataGridViewmh);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel4);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 540);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(pictureBox1);
            panel3.Controls.Add(cbsapxep);
            panel3.Controls.Add(cbCotTimKiem);
            panel3.Controls.Add(txtTimKiem);
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(994, 60);
            panel3.TabIndex = 25;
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
            // dataGridViewmh
            // 
            dataGridViewmh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewmh.Location = new Point(544, 69);
            dataGridViewmh.Name = "dataGridViewmh";
            dataGridViewmh.RowHeadersWidth = 51;
            dataGridViewmh.Size = new Size(453, 468);
            dataGridViewmh.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.BackColor = Color.SkyBlue;
            panel2.Controls.Add(btndatlai);
            panel2.Controls.Add(btnsua);
            panel2.Controls.Add(btnxoa);
            panel2.Controls.Add(btnthem);
            panel2.Location = new Point(3, 416);
            panel2.Name = "panel2";
            panel2.Size = new Size(535, 121);
            panel2.TabIndex = 0;
            // 
            // btndatlai
            // 
            btndatlai.BackColor = SystemColors.ButtonHighlight;
            btndatlai.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btndatlai.ForeColor = Color.OrangeRed;
            btndatlai.Image = (Image)resources.GetObject("btndatlai.Image");
            btndatlai.ImageAlign = ContentAlignment.MiddleLeft;
            btndatlai.Location = new Point(383, 37);
            btndatlai.Name = "btndatlai";
            btndatlai.RightToLeft = RightToLeft.No;
            btndatlai.Size = new Size(110, 48);
            btndatlai.TabIndex = 21;
            btndatlai.Text = "Đặt lại";
            btndatlai.TextAlign = ContentAlignment.MiddleRight;
            btndatlai.UseVisualStyleBackColor = false;
            btndatlai.Click += btndatlai_Click_1;
            // 
            // btnsua
            // 
            btnsua.BackColor = SystemColors.ButtonHighlight;
            btnsua.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnsua.ForeColor = Color.OrangeRed;
            btnsua.Image = (Image)resources.GetObject("btnsua.Image");
            btnsua.ImageAlign = ContentAlignment.MiddleLeft;
            btnsua.Location = new Point(153, 37);
            btnsua.Name = "btnsua";
            btnsua.RightToLeft = RightToLeft.No;
            btnsua.Size = new Size(110, 48);
            btnsua.TabIndex = 19;
            btnsua.Text = "Sửa";
            btnsua.TextAlign = ContentAlignment.MiddleRight;
            btnsua.UseVisualStyleBackColor = false;
            btnsua.Click += btnsua_Click_1;
            // 
            // btnxoa
            // 
            btnxoa.BackColor = SystemColors.ButtonHighlight;
            btnxoa.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnxoa.ForeColor = Color.OrangeRed;
            btnxoa.Image = (Image)resources.GetObject("btnxoa.Image");
            btnxoa.ImageAlign = ContentAlignment.MiddleLeft;
            btnxoa.Location = new Point(267, 37);
            btnxoa.Name = "btnxoa";
            btnxoa.RightToLeft = RightToLeft.No;
            btnxoa.Size = new Size(110, 48);
            btnxoa.TabIndex = 20;
            btnxoa.Text = "Xóa";
            btnxoa.TextAlign = ContentAlignment.MiddleRight;
            btnxoa.UseVisualStyleBackColor = false;
            btnxoa.Click += btnxoa_Click_1;
            // 
            // btnthem
            // 
            btnthem.BackColor = SystemColors.ButtonHighlight;
            btnthem.Font = new Font("Calisto MT", 10.2F, FontStyle.Bold);
            btnthem.ForeColor = Color.OrangeRed;
            btnthem.Image = (Image)resources.GetObject("btnthem.Image");
            btnthem.ImageAlign = ContentAlignment.MiddleLeft;
            btnthem.Location = new Point(37, 37);
            btnthem.Name = "btnthem";
            btnthem.RightToLeft = RightToLeft.No;
            btnthem.Size = new Size(110, 48);
            btnthem.TabIndex = 18;
            btnthem.Text = "Thêm";
            btnthem.TextAlign = ContentAlignment.MiddleRight;
            btnthem.UseVisualStyleBackColor = false;
            btnthem.Click += btnthem_Click_1;
            // 
            // panel4
            // 
            panel4.BackColor = Color.SkyBlue;
            panel4.Controls.Add(cbmk);
            panel4.Controls.Add(cbmgv);
            panel4.Controls.Add(label5);
            panel4.Controls.Add(label6);
            panel4.Controls.Add(txtstc);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(txttmh);
            panel4.Controls.Add(txtmmh);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(label2);
            panel4.Location = new Point(3, 69);
            panel4.Name = "panel4";
            panel4.Size = new Size(535, 341);
            panel4.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label5.Location = new Point(71, 275);
            label5.Name = "label5";
            label5.Size = new Size(91, 25);
            label5.TabIndex = 8;
            label5.Text = "Mã khoa:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label6.Location = new Point(39, 224);
            label6.Name = "label6";
            label6.Size = new Size(127, 25);
            label6.TabIndex = 7;
            label6.Text = "Mã giáo viên:";
            // 
            // txtstc
            // 
            txtstc.Location = new Point(183, 174);
            txtstc.Name = "txtstc";
            txtstc.Size = new Size(252, 27);
            txtstc.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkViolet;
            label4.Location = new Point(133, 12);
            label4.Name = "label4";
            label4.Size = new Size(278, 38);
            label4.TabIndex = 6;
            label4.Text = "Thông Tin Môn Học";
            // 
            // txttmh
            // 
            txttmh.Location = new Point(183, 123);
            txttmh.Name = "txttmh";
            txttmh.Size = new Size(252, 27);
            txttmh.TabIndex = 4;
            // 
            // txtmmh
            // 
            txtmmh.Location = new Point(183, 74);
            txtmmh.Name = "txtmmh";
            txtmmh.Size = new Size(252, 27);
            txtmmh.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label1.Location = new Point(39, 74);
            label1.Name = "label1";
            label1.Size = new Size(123, 25);
            label1.TabIndex = 0;
            label1.Text = "Mã môn học:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label3.Location = new Point(57, 176);
            label3.Name = "label3";
            label3.Size = new Size(107, 25);
            label3.TabIndex = 2;
            label3.Text = "Số tính chỉ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label2.Location = new Point(39, 125);
            label2.Name = "label2";
            label2.Size = new Size(126, 25);
            label2.TabIndex = 1;
            label2.Text = "Tên môn học:";
            // 
            // cbmgv
            // 
            cbmgv.FormattingEnabled = true;
            cbmgv.Location = new Point(183, 221);
            cbmgv.Name = "cbmgv";
            cbmgv.Size = new Size(252, 28);
            cbmgv.TabIndex = 9;
            // 
            // cbmk
            // 
            cbmk.FormattingEnabled = true;
            cbmk.Location = new Point(183, 272);
            cbmk.Name = "cbmk";
            cbmk.Size = new Size(252, 28);
            cbmk.TabIndex = 10;
            // 
            // monhocControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "monhocControl";
            Size = new Size(1000, 540);
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewmh).EndInit();
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private DataGridView dataGridViewmh;
        private Panel panel4;
        private TextBox txtstc;
        private Label label4;
        private TextBox txttmh;
        private TextBox txtmmh;
        private Label label1;
        private Label label3;
        private Label label2;
        private Panel panel3;
        private PictureBox pictureBox1;
        private ComboBox cbsapxep;
        private ComboBox cbCotTimKiem;
        private TextBox txtTimKiem;
        private Label label5;
        private Label label6;
        private Button btndatlai;
        private Button btnsua;
        private Button btnxoa;
        private Button btnthem;
        private ComboBox cbmk;
        private ComboBox cbmgv;
    }
}
