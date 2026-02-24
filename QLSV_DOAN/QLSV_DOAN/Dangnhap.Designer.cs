namespace QLSV_DOAN
{
    partial class Dangnhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dangnhap));
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            mkm = new Label();
            tdnm = new Label();
            label1 = new Label();
            dn = new Button();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            textBoxmk = new TextBox();
            textBoxtdn = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(380, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(376, 308);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLightLight;
            panel1.Controls.Add(mkm);
            panel1.Controls.Add(tdnm);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dn);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(textBoxmk);
            panel1.Controls.Add(textBoxtdn);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(758, 339);
            panel1.TabIndex = 1;
            // 
            // mkm
            // 
            mkm.AutoSize = true;
            mkm.BackColor = Color.White;
            mkm.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            mkm.ForeColor = Color.Gray;
            mkm.Location = new Point(101, 170);
            mkm.Name = "mkm";
            mkm.Size = new Size(69, 20);
            mkm.TabIndex = 9;
            mkm.Text = "Mật khẩu";
            // 
            // tdnm
            // 
            tdnm.AutoSize = true;
            tdnm.BackColor = Color.White;
            tdnm.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            tdnm.ForeColor = Color.Gray;
            tdnm.Location = new Point(101, 127);
            tdnm.Name = "tdnm";
            tdnm.Size = new Size(104, 20);
            tdnm.TabIndex = 8;
            tdnm.Text = "Tên đăng nhập";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DodgerBlue;
            label1.Location = new Point(135, 24);
            label1.Name = "label1";
            label1.Size = new Size(124, 46);
            label1.TabIndex = 6;
            label1.Text = "LOGIN";
            // 
            // dn
            // 
            dn.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dn.Location = new Point(50, 223);
            dn.Name = "dn";
            dn.Size = new Size(281, 41);
            dn.TabIndex = 4;
            dn.Text = "Đăng nhập";
            dn.UseVisualStyleBackColor = true;
            dn.Click += dn_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(50, 156);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(45, 40);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(50, 113);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(45, 40);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // textBoxmk
            // 
            textBoxmk.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxmk.Location = new Point(95, 159);
            textBoxmk.Name = "textBoxmk";
            textBoxmk.Size = new Size(236, 37);
            textBoxmk.TabIndex = 1;
            textBoxmk.UseSystemPasswordChar = true;
            textBoxmk.TextChanged += textBoxmk_TextChanged;
            // 
            // textBoxtdn
            // 
            textBoxtdn.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxtdn.Location = new Point(95, 116);
            textBoxtdn.Name = "textBoxtdn";
            textBoxtdn.Size = new Size(236, 37);
            textBoxtdn.TabIndex = 0;
            textBoxtdn.TextChanged += textBox1_TextChanged;
            // 
            // Dangnhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 363);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Name = "Dangnhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User";
            Load += Dangnhap_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private TextBox textBoxtdn;
        private Button dn;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private TextBox textBoxmk;
        private Label label1;
        private Label mkm;
        private Label tdnm;
    }
}