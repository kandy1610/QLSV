namespace QLSV_DOAN
{
    partial class Taikhoan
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Taikhoan));
            panel1 = new Panel();
            label1 = new Label();
            tab = new TabControl();
            tabad = new TabPage();
            dataGridViewadmin = new DataGridView();
            panel7 = new Panel();
            txthtad = new TextBox();
            label7 = new Label();
            txtmkad = new TextBox();
            txtmk = new Label();
            txttdnad = new TextBox();
            label3 = new Label();
            txtid = new TextBox();
            label2 = new Label();
            btndl = new Button();
            btnxoa = new Button();
            btnsua = new Button();
            btnthem = new Button();
            tabgv = new TabPage();
            panel3 = new Panel();
            cbidgv = new ComboBox();
            txttengv = new TextBox();
            label4 = new Label();
            btnsuagv = new Button();
            txtmatkhaugv = new TextBox();
            label5 = new Label();
            txttdn = new TextBox();
            label6 = new Label();
            label8 = new Label();
            btndlgv = new Button();
            btnxoagv = new Button();
            btnthemgv = new Button();
            dataGridViewtkgv = new DataGridView();
            panel2 = new Panel();
            picuser = new PictureBox();
            lbluser = new Label();
            panel1.SuspendLayout();
            tab.SuspendLayout();
            tabad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewadmin).BeginInit();
            panel7.SuspendLayout();
            tabgv.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewtkgv).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picuser).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumTurquoise;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(273, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(593, 70);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(230, 15);
            label1.Name = "label1";
            label1.Size = new Size(146, 38);
            label1.TabIndex = 0;
            label1.Text = "Tài Khoản";
            // 
            // tab
            // 
            tab.Controls.Add(tabad);
            tab.Controls.Add(tabgv);
            tab.Location = new Point(12, 78);
            tab.Name = "tab";
            tab.SelectedIndex = 0;
            tab.Size = new Size(858, 318);
            tab.TabIndex = 1;
            // 
            // tabad
            // 
            tabad.Controls.Add(dataGridViewadmin);
            tabad.Controls.Add(panel7);
            tabad.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabad.Location = new Point(4, 29);
            tabad.Name = "tabad";
            tabad.Padding = new Padding(3);
            tabad.Size = new Size(850, 285);
            tabad.TabIndex = 1;
            tabad.Text = "Admin";
            tabad.UseVisualStyleBackColor = true;
            // 
            // dataGridViewadmin
            // 
            dataGridViewadmin.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewadmin.Location = new Point(6, 6);
            dataGridViewadmin.Name = "dataGridViewadmin";
            dataGridViewadmin.RowHeadersWidth = 51;
            dataGridViewadmin.Size = new Size(838, 147);
            dataGridViewadmin.TabIndex = 7;
            // 
            // panel7
            // 
            panel7.BackColor = Color.LightBlue;
            panel7.Controls.Add(txthtad);
            panel7.Controls.Add(label7);
            panel7.Controls.Add(txtmkad);
            panel7.Controls.Add(txtmk);
            panel7.Controls.Add(txttdnad);
            panel7.Controls.Add(label3);
            panel7.Controls.Add(txtid);
            panel7.Controls.Add(label2);
            panel7.Controls.Add(btndl);
            panel7.Controls.Add(btnxoa);
            panel7.Controls.Add(btnsua);
            panel7.Controls.Add(btnthem);
            panel7.Location = new Point(5, 159);
            panel7.Name = "panel7";
            panel7.Size = new Size(839, 120);
            panel7.TabIndex = 6;
            panel7.Paint += panel7_Paint;
            // 
            // txthtad
            // 
            txthtad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txthtad.Location = new Point(117, 65);
            txthtad.Name = "txthtad";
            txthtad.Size = new Size(157, 27);
            txthtad.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(47, 68);
            label7.Name = "label7";
            label7.Size = new Size(62, 20);
            label7.TabIndex = 12;
            label7.Text = "Họ Tên:";
            // 
            // txtmkad
            // 
            txtmkad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtmkad.Location = new Point(403, 69);
            txtmkad.Name = "txtmkad";
            txtmkad.Size = new Size(162, 27);
            txtmkad.TabIndex = 11;
            // 
            // txtmk
            // 
            txtmk.AutoSize = true;
            txtmk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtmk.Location = new Point(316, 72);
            txtmk.Name = "txtmk";
            txtmk.Size = new Size(81, 20);
            txtmk.TabIndex = 10;
            txtmk.Text = "Mật Khẩu:";
            // 
            // txttdnad
            // 
            txttdnad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txttdnad.Location = new Point(403, 16);
            txttdnad.Name = "txttdnad";
            txttdnad.Size = new Size(162, 27);
            txttdnad.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(280, 19);
            label3.Name = "label3";
            label3.Size = new Size(121, 20);
            label3.TabIndex = 8;
            label3.Text = "Tên Đăng Nhập:";
            // 
            // txtid
            // 
            txtid.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtid.Location = new Point(117, 16);
            txtid.Name = "txtid";
            txtid.Size = new Size(157, 27);
            txtid.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(29, 19);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 4;
            label2.Text = "ID Admin:";
            // 
            // btndl
            // 
            btndl.ForeColor = Color.Black;
            btndl.Location = new Point(720, 72);
            btndl.Name = "btndl";
            btndl.Size = new Size(94, 29);
            btndl.TabIndex = 3;
            btndl.Text = "Đặt lại";
            btndl.UseVisualStyleBackColor = true;
            btndl.Click += btndl_Click;
            // 
            // btnxoa
            // 
            btnxoa.ForeColor = Color.Black;
            btnxoa.Location = new Point(601, 72);
            btnxoa.Name = "btnxoa";
            btnxoa.Size = new Size(94, 29);
            btnxoa.TabIndex = 2;
            btnxoa.Text = "Xóa";
            btnxoa.UseVisualStyleBackColor = true;
            btnxoa.Click += btnxoa_Click;
            // 
            // btnsua
            // 
            btnsua.ForeColor = Color.Black;
            btnsua.Location = new Point(720, 16);
            btnsua.Name = "btnsua";
            btnsua.Size = new Size(94, 29);
            btnsua.TabIndex = 1;
            btnsua.Text = "Sửa";
            btnsua.UseVisualStyleBackColor = true;
            btnsua.Click += btnsua_Click;
            // 
            // btnthem
            // 
            btnthem.ForeColor = Color.Black;
            btnthem.Location = new Point(601, 16);
            btnthem.Name = "btnthem";
            btnthem.Size = new Size(94, 29);
            btnthem.TabIndex = 0;
            btnthem.Text = "Thêm";
            btnthem.UseVisualStyleBackColor = true;
            btnthem.Click += btnthem_Click;
            // 
            // tabgv
            // 
            tabgv.Controls.Add(panel3);
            tabgv.Controls.Add(dataGridViewtkgv);
            tabgv.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabgv.Location = new Point(4, 29);
            tabgv.Name = "tabgv";
            tabgv.Padding = new Padding(3);
            tabgv.Size = new Size(850, 285);
            tabgv.TabIndex = 2;
            tabgv.Text = "Giáo Viên";
            tabgv.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightBlue;
            panel3.Controls.Add(cbidgv);
            panel3.Controls.Add(txttengv);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(btnsuagv);
            panel3.Controls.Add(txtmatkhaugv);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(txttdn);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(btndlgv);
            panel3.Controls.Add(btnxoagv);
            panel3.Controls.Add(btnthemgv);
            panel3.Location = new Point(6, 159);
            panel3.Name = "panel3";
            panel3.Size = new Size(838, 120);
            panel3.TabIndex = 9;
            // 
            // cbidgv
            // 
            cbidgv.FormattingEnabled = true;
            cbidgv.Location = new Point(117, 14);
            cbidgv.Name = "cbidgv";
            cbidgv.Size = new Size(157, 31);
            cbidgv.TabIndex = 14;
            // 
            // txttengv
            // 
            txttengv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txttengv.Location = new Point(117, 65);
            txttengv.Name = "txttengv";
            txttengv.Size = new Size(157, 27);
            txttengv.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(49, 72);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 12;
            label4.Text = "Họ Tên:";
            // 
            // btnsuagv
            // 
            btnsuagv.ForeColor = Color.Black;
            btnsuagv.Location = new Point(730, 16);
            btnsuagv.Name = "btnsuagv";
            btnsuagv.Size = new Size(94, 29);
            btnsuagv.TabIndex = 1;
            btnsuagv.Text = "Sửa";
            btnsuagv.UseVisualStyleBackColor = true;
            btnsuagv.Click += btnsuagv_Click;
            // 
            // txtmatkhaugv
            // 
            txtmatkhaugv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtmatkhaugv.Location = new Point(403, 69);
            txtmatkhaugv.Name = "txtmatkhaugv";
            txtmatkhaugv.Size = new Size(162, 27);
            txtmatkhaugv.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(316, 72);
            label5.Name = "label5";
            label5.Size = new Size(81, 20);
            label5.TabIndex = 10;
            label5.Text = "Mật Khẩu:";
            // 
            // txttdn
            // 
            txttdn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txttdn.Location = new Point(403, 16);
            txttdn.Name = "txttdn";
            txttdn.Size = new Size(162, 27);
            txttdn.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(280, 19);
            label6.Name = "label6";
            label6.Size = new Size(121, 20);
            label6.TabIndex = 8;
            label6.Text = "Tên Đăng Nhập:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(11, 19);
            label8.Name = "label8";
            label8.Size = new Size(100, 20);
            label8.TabIndex = 4;
            label8.Text = "ID Giáo Viên:";
            // 
            // btndlgv
            // 
            btndlgv.ForeColor = Color.Black;
            btndlgv.Location = new Point(730, 69);
            btndlgv.Name = "btndlgv";
            btndlgv.Size = new Size(94, 29);
            btndlgv.TabIndex = 3;
            btndlgv.Text = "Đặt lại";
            btndlgv.UseVisualStyleBackColor = true;
            btndlgv.Click += btndlgv_Click;
            // 
            // btnxoagv
            // 
            btnxoagv.ForeColor = Color.Black;
            btnxoagv.Location = new Point(601, 69);
            btnxoagv.Name = "btnxoagv";
            btnxoagv.Size = new Size(94, 29);
            btnxoagv.TabIndex = 2;
            btnxoagv.Text = "Xóa";
            btnxoagv.UseVisualStyleBackColor = true;
            btnxoagv.Click += btnxoagv_Click;
            // 
            // btnthemgv
            // 
            btnthemgv.ForeColor = Color.Black;
            btnthemgv.Location = new Point(601, 16);
            btnthemgv.Name = "btnthemgv";
            btnthemgv.Size = new Size(94, 29);
            btnthemgv.TabIndex = 0;
            btnthemgv.Text = "Thêm";
            btnthemgv.UseVisualStyleBackColor = true;
            btnthemgv.Click += btnthemgv_Click;
            // 
            // dataGridViewtkgv
            // 
            dataGridViewtkgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewtkgv.Location = new Point(5, 6);
            dataGridViewtkgv.Name = "dataGridViewtkgv";
            dataGridViewtkgv.RowHeadersWidth = 51;
            dataGridViewtkgv.Size = new Size(839, 147);
            dataGridViewtkgv.TabIndex = 8;
            // 
            // panel2
            // 
            panel2.BackColor = Color.MediumTurquoise;
            panel2.Controls.Add(picuser);
            panel2.Controls.Add(lbluser);
            panel2.Location = new Point(7, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(260, 70);
            panel2.TabIndex = 1;
            // 
            // picuser
            // 
            picuser.Image = (Image)resources.GetObject("picuser.Image");
            picuser.Location = new Point(103, 0);
            picuser.Name = "picuser";
            picuser.Size = new Size(46, 39);
            picuser.SizeMode = PictureBoxSizeMode.StretchImage;
            picuser.TabIndex = 7;
            picuser.TabStop = false;
            // 
            // lbluser
            // 
            lbluser.Dock = DockStyle.Bottom;
            lbluser.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbluser.Location = new Point(0, 45);
            lbluser.Name = "lbluser";
            lbluser.Size = new Size(260, 25);
            lbluser.TabIndex = 1;
            lbluser.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Taikhoan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 403);
            Controls.Add(panel2);
            Controls.Add(tab);
            Controls.Add(panel1);
            Name = "Taikhoan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taikhoan";
            Load += taikhoan_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tab.ResumeLayout(false);
            tabad.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewadmin).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            tabgv.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewtkgv).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picuser).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TabControl tab;
        private TabPage tabad;
        private TabPage tabgv;
        private Panel panel2;
        private Label lbluser;
        private PictureBox picuser;
        private Panel panel7;
        private DataGridView dataGridViewadmin;
        private TextBox txtmkad;
        private Label txtmk;
        private TextBox txttdnad;
        private Label label3;
        private TextBox txtid;
        private Label label2;
        private Button btndl;
        private Button btnxoa;
        private Button btnsua;
        private Button btnthem;
        private DataGridView dataGridViewtkgv;
        private TextBox txthtad;
        private Label label7;
        private Panel panel3;
        private TextBox txttengv;
        private Label label4;
        private TextBox txtmatkhaugv;
        private Label label5;
        private TextBox txttdn;
        private Label label6;
        private Label label8;
        private Button btndlgv;
        private Button btnxoagv;
        private Button btnsuagv;
        private Button btnthemgv;
        private ComboBox cbidgv;
    }
}