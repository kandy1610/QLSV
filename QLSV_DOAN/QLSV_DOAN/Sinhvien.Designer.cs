namespace QLSV_DOAN
{
    partial class Sinhvien
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sinhvien));
            panel1 = new Panel();
            btndx = new Button();
            giaovien = new Button();
            diem = new Button();
            mon = new Button();
            khoa = new Button();
            lop = new Button();
            sv = new Button();
            panel2 = new Panel();
            label1 = new Label();
            system = new Label();
            panel3 = new Panel();
            picuser = new PictureBox();
            lbuser = new Label();
            panel8 = new Panel();
            picmenu = new PictureBox();
            menu = new Label();
            panelevent = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picuser).BeginInit();
            panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picmenu).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Controls.Add(btndx);
            panel1.Controls.Add(giaovien);
            panel1.Controls.Add(diem);
            panel1.Controls.Add(mon);
            panel1.Controls.Add(khoa);
            panel1.Controls.Add(lop);
            panel1.Controls.Add(sv);
            panel1.Location = new Point(13, 177);
            panel1.Name = "panel1";
            panel1.Size = new Size(150, 464);
            panel1.TabIndex = 0;
            // 
            // btndx
            // 
            btndx.BackColor = Color.LightBlue;
            btndx.FlatStyle = FlatStyle.Popup;
            btndx.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btndx.Location = new Point(25, 426);
            btndx.Name = "btndx";
            btndx.Size = new Size(89, 28);
            btndx.TabIndex = 0;
            btndx.Text = "Đăng xuất";
            btndx.UseVisualStyleBackColor = false;
            btndx.Click += btndx_Click;
            // 
            // giaovien
            // 
            giaovien.BackColor = SystemColors.ButtonHighlight;
            giaovien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            giaovien.ForeColor = Color.RoyalBlue;
            giaovien.Image = (Image)resources.GetObject("giaovien.Image");
            giaovien.ImageAlign = ContentAlignment.MiddleLeft;
            giaovien.Location = new Point(10, 100);
            giaovien.Name = "giaovien";
            giaovien.Size = new Size(125, 50);
            giaovien.TabIndex = 12;
            giaovien.Text = "Giáo Viên";
            giaovien.TextAlign = ContentAlignment.MiddleRight;
            giaovien.UseVisualStyleBackColor = false;
            giaovien.Click += giaovien_Click;
            // 
            // diem
            // 
            diem.BackColor = SystemColors.ButtonHighlight;
            diem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            diem.ForeColor = Color.RoyalBlue;
            diem.Image = (Image)resources.GetObject("diem.Image");
            diem.ImageAlign = ContentAlignment.MiddleLeft;
            diem.Location = new Point(10, 344);
            diem.Name = "diem";
            diem.Size = new Size(125, 50);
            diem.TabIndex = 7;
            diem.Text = "Điểm";
            diem.TextAlign = ContentAlignment.MiddleRight;
            diem.UseVisualStyleBackColor = false;
            diem.Click += diem_Click;
            // 
            // mon
            // 
            mon.BackColor = SystemColors.ButtonHighlight;
            mon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            mon.ForeColor = Color.RoyalBlue;
            mon.Image = (Image)resources.GetObject("mon.Image");
            mon.ImageAlign = ContentAlignment.MiddleLeft;
            mon.Location = new Point(10, 283);
            mon.Name = "mon";
            mon.Size = new Size(125, 50);
            mon.TabIndex = 6;
            mon.Text = "Môn Học";
            mon.TextAlign = ContentAlignment.MiddleRight;
            mon.UseVisualStyleBackColor = false;
            mon.Click += mon_Click;
            // 
            // khoa
            // 
            khoa.BackColor = SystemColors.ButtonHighlight;
            khoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            khoa.ForeColor = Color.RoyalBlue;
            khoa.Image = (Image)resources.GetObject("khoa.Image");
            khoa.ImageAlign = ContentAlignment.MiddleLeft;
            khoa.Location = new Point(10, 222);
            khoa.Name = "khoa";
            khoa.Size = new Size(125, 50);
            khoa.TabIndex = 5;
            khoa.Text = "Khoa";
            khoa.TextAlign = ContentAlignment.MiddleRight;
            khoa.UseVisualStyleBackColor = false;
            khoa.Click += khoa_Click;
            // 
            // lop
            // 
            lop.BackColor = SystemColors.ButtonHighlight;
            lop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lop.ForeColor = Color.RoyalBlue;
            lop.Image = (Image)resources.GetObject("lop.Image");
            lop.ImageAlign = ContentAlignment.MiddleLeft;
            lop.Location = new Point(10, 161);
            lop.Name = "lop";
            lop.Size = new Size(125, 50);
            lop.TabIndex = 4;
            lop.Text = "Lớp";
            lop.TextAlign = ContentAlignment.MiddleRight;
            lop.UseVisualStyleBackColor = false;
            lop.Click += lop_Click;
            // 
            // sv
            // 
            sv.BackColor = SystemColors.ButtonHighlight;
            sv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            sv.ForeColor = Color.RoyalBlue;
            sv.Image = (Image)resources.GetObject("sv.Image");
            sv.ImageAlign = ContentAlignment.MiddleLeft;
            sv.Location = new Point(10, 39);
            sv.Name = "sv";
            sv.Size = new Size(125, 50);
            sv.TabIndex = 3;
            sv.Text = "Sinh Viên";
            sv.TextAlign = ContentAlignment.MiddleRight;
            sv.UseVisualStyleBackColor = false;
            sv.Click += sv_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DeepSkyBlue;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(label1);
            panel2.Location = new Point(168, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(1000, 85);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(306, 17);
            label1.Name = "label1";
            label1.Size = new Size(347, 46);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ SINH VIÊN";
            // 
            // system
            // 
            system.AutoSize = true;
            system.BackColor = Color.Transparent;
            system.Font = new Font("VNI-Souvir", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            system.ForeColor = Color.Tomato;
            system.Location = new Point(430, -401);
            system.Name = "system";
            system.Size = new Size(601, 53);
            system.TabIndex = 3;
            system.Text = "STUDENT SYSTEM MANAGER";
            // 
            // panel3
            // 
            panel3.BackColor = Color.MintCream;
            panel3.Controls.Add(picuser);
            panel3.Controls.Add(lbuser);
            panel3.Location = new Point(12, 12);
            panel3.Name = "panel3";
            panel3.Size = new Size(150, 85);
            panel3.TabIndex = 2;
            panel3.Paint += panel3_Paint;
            // 
            // picuser
            // 
            picuser.Image = (Image)resources.GetObject("picuser.Image");
            picuser.Location = new Point(50, 3);
            picuser.Name = "picuser";
            picuser.Size = new Size(50, 45);
            picuser.SizeMode = PictureBoxSizeMode.StretchImage;
            picuser.TabIndex = 6;
            picuser.TabStop = false;
            picuser.Click += picuser_Click;
            // 
            // lbuser
            // 
            lbuser.Dock = DockStyle.Bottom;
            lbuser.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbuser.Location = new Point(0, 45);
            lbuser.Name = "lbuser";
            lbuser.Size = new Size(150, 40);
            lbuser.TabIndex = 5;
            lbuser.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel8
            // 
            panel8.BackColor = Color.Honeydew;
            panel8.Controls.Add(picmenu);
            panel8.Controls.Add(menu);
            panel8.Location = new Point(13, 103);
            panel8.Name = "panel8";
            panel8.Size = new Size(150, 68);
            panel8.TabIndex = 1;
            // 
            // picmenu
            // 
            picmenu.BackColor = Color.Honeydew;
            picmenu.Image = (Image)resources.GetObject("picmenu.Image");
            picmenu.Location = new Point(16, 21);
            picmenu.Name = "picmenu";
            picmenu.Size = new Size(30, 28);
            picmenu.SizeMode = PictureBoxSizeMode.StretchImage;
            picmenu.TabIndex = 1;
            picmenu.TabStop = false;
            // 
            // menu
            // 
            menu.AutoSize = true;
            menu.BackColor = Color.Honeydew;
            menu.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menu.ForeColor = Color.DodgerBlue;
            menu.Location = new Point(49, 19);
            menu.Name = "menu";
            menu.Size = new Size(83, 31);
            menu.TabIndex = 0;
            menu.Text = "MENU";
            // 
            // panelevent
            // 
            panelevent.Location = new Point(168, 103);
            panelevent.Name = "panelevent";
            panelevent.Size = new Size(1000, 540);
            panelevent.TabIndex = 3;
            // 
            // Sinhvien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 653);
            Controls.Add(system);
            Controls.Add(panelevent);
            Controls.Add(panel8);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Sinhvien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Sinhvien_Load;
            Enter += lopsv_Click;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picuser).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picmenu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel8;
        private Label menu;
        private PictureBox picmenu;
        private Label system;
        private PictureBox picuser;
        private Label lbuser;
        private Button diem;
        private Button mon;
        private Button khoa;
        private Button lop;
        private Button sv;
        private Panel panelevent;
        private Label label1;
        private Button giaovien;
        private Button btndx;
    }
}
