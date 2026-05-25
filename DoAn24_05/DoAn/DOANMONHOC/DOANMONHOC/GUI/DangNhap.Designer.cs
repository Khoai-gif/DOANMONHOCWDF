namespace DOANMONHOC
{
    partial class DangNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DangNhap));
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            panel3 = new Panel();
            LblStatus = new Label();
            label4 = new Label();
            BtnDangKy = new Button();
            BtnXacNhan = new Button();
            chkXacNhan = new CheckBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            TxtMatKhau = new MaterialSkin.Controls.MaterialTextBox2();
            TxtTaiKhoan = new MaterialSkin.Controls.MaterialTextBox2();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel2, 1, 0);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1316, 805);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlLight;
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(661, 2);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(652, 801);
            panel2.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlLightLight;
            panel3.Controls.Add(LblStatus);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(BtnDangKy);
            panel3.Controls.Add(BtnXacNhan);
            panel3.Controls.Add(chkXacNhan);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(iconPictureBox1);
            panel3.Controls.Add(TxtMatKhau);
            panel3.Controls.Add(TxtTaiKhoan);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 0);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(652, 801);
            panel3.TabIndex = 0;
            // 
            // LblStatus
            // 
            LblStatus.Anchor = AnchorStyles.None;
            LblStatus.AutoSize = true;
            LblStatus.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblStatus.Location = new Point(225, 294);
            LblStatus.Name = "LblStatus";
            LblStatus.Size = new Size(50, 20);
            LblStatus.TabIndex = 10;
            LblStatus.Text = "label5";
            LblStatus.Visible = false;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.Desktop;
            label4.Location = new Point(140, 553);
            label4.Name = "label4";
            label4.Size = new Size(336, 15);
            label4.TabIndex = 9;
            label4.Text = "-----------------------------HOẶC------------------------------";
            // 
            // BtnDangKy
            // 
            BtnDangKy.Anchor = AnchorStyles.None;
            BtnDangKy.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnDangKy.ForeColor = Color.Blue;
            BtnDangKy.Location = new Point(142, 596);
            BtnDangKy.Margin = new Padding(3, 2, 3, 2);
            BtnDangKy.Name = "BtnDangKy";
            BtnDangKy.Size = new Size(351, 38);
            BtnDangKy.TabIndex = 8;
            BtnDangKy.Text = "👤 QUÊN MẬT KHẨU";
            BtnDangKy.UseVisualStyleBackColor = true;
            BtnDangKy.Click += BtnDangKy_Click;
            // 
            // BtnXacNhan
            // 
            BtnXacNhan.Anchor = AnchorStyles.None;
            BtnXacNhan.BackColor = SystemColors.HotTrack;
            BtnXacNhan.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnXacNhan.ForeColor = SystemColors.ButtonHighlight;
            BtnXacNhan.Location = new Point(142, 487);
            BtnXacNhan.Margin = new Padding(3, 2, 3, 2);
            BtnXacNhan.Name = "BtnXacNhan";
            BtnXacNhan.Size = new Size(351, 38);
            BtnXacNhan.TabIndex = 7;
            BtnXacNhan.Text = "🛡️XÁC NHẬN";
            BtnXacNhan.UseVisualStyleBackColor = false;
            BtnXacNhan.Click += BtnXacNhan_Click;
            // 
            // chkXacNhan
            // 
            chkXacNhan.Anchor = AnchorStyles.None;
            chkXacNhan.AutoSize = true;
            chkXacNhan.Location = new Point(142, 446);
            chkXacNhan.Margin = new Padding(3, 2, 3, 2);
            chkXacNhan.Name = "chkXacNhan";
            chkXacNhan.Size = new Size(210, 19);
            chkXacNhan.TabIndex = 6;
            chkXacNhan.Text = "Xác nhận đúng thông tin vừa nhập";
            chkXacNhan.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.HotTrack;
            label3.Location = new Point(292, 279);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 5;
            label3.Text = "-------------";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(225, 260);
            label2.Name = "label2";
            label2.Size = new Size(198, 20);
            label2.TabIndex = 4;
            label2.Text = "Chào mừng bạn quay trở lại!";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(247, 230);
            label1.Name = "label1";
            label1.Size = new Size(161, 32);
            label1.TabIndex = 3;
            label1.Text = "ĐĂNG NHẬP";
            // 
            // iconPictureBox1
            // 
            iconPictureBox1.Anchor = AnchorStyles.None;
            iconPictureBox1.BackColor = SystemColors.ControlLightLight;
            iconPictureBox1.ForeColor = Color.DodgerBlue;
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.User;
            iconPictureBox1.IconColor = Color.DodgerBlue;
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.IconSize = 62;
            iconPictureBox1.Location = new Point(295, 165);
            iconPictureBox1.Margin = new Padding(3, 2, 3, 2);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(73, 62);
            iconPictureBox1.TabIndex = 2;
            iconPictureBox1.TabStop = false;
            // 
            // TxtMatKhau
            // 
            TxtMatKhau.Anchor = AnchorStyles.None;
            TxtMatKhau.AnimateReadOnly = false;
            TxtMatKhau.BackgroundImageLayout = ImageLayout.None;
            TxtMatKhau.CharacterCasing = CharacterCasing.Normal;
            TxtMatKhau.Depth = 0;
            TxtMatKhau.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            TxtMatKhau.HideSelection = true;
            TxtMatKhau.LeadingIcon = null;
            TxtMatKhau.Location = new Point(142, 386);
            TxtMatKhau.Margin = new Padding(3, 2, 3, 2);
            TxtMatKhau.MaxLength = 32767;
            TxtMatKhau.MouseState = MaterialSkin.MouseState.OUT;
            TxtMatKhau.Name = "TxtMatKhau";
            TxtMatKhau.PasswordChar = '\0';
            TxtMatKhau.PrefixSuffixText = null;
            TxtMatKhau.ReadOnly = false;
            TxtMatKhau.RightToLeft = RightToLeft.No;
            TxtMatKhau.SelectedText = "";
            TxtMatKhau.SelectionLength = 0;
            TxtMatKhau.SelectionStart = 0;
            TxtMatKhau.ShortcutsEnabled = true;
            TxtMatKhau.Size = new Size(351, 48);
            TxtMatKhau.TabIndex = 1;
            TxtMatKhau.TabStop = false;
            TxtMatKhau.Text = "🔒 Mật khẩu";
            TxtMatKhau.TextAlign = HorizontalAlignment.Left;
            TxtMatKhau.TrailingIcon = null;
            TxtMatKhau.UseSystemPasswordChar = false;
            TxtMatKhau.UseWaitCursor = true;
            TxtMatKhau.Click += TxtMatKhau_Leave;
            // 
            // TxtTaiKhoan
            // 
            TxtTaiKhoan.Anchor = AnchorStyles.None;
            TxtTaiKhoan.AnimateReadOnly = false;
            TxtTaiKhoan.BackgroundImageLayout = ImageLayout.None;
            TxtTaiKhoan.CharacterCasing = CharacterCasing.Normal;
            TxtTaiKhoan.Depth = 0;
            TxtTaiKhoan.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            TxtTaiKhoan.HideSelection = true;
            TxtTaiKhoan.LeadingIcon = null;
            TxtTaiKhoan.Location = new Point(142, 321);
            TxtTaiKhoan.Margin = new Padding(3, 2, 3, 2);
            TxtTaiKhoan.MaxLength = 32767;
            TxtTaiKhoan.MouseState = MaterialSkin.MouseState.OUT;
            TxtTaiKhoan.Name = "TxtTaiKhoan";
            TxtTaiKhoan.PasswordChar = '\0';
            TxtTaiKhoan.PrefixSuffixText = null;
            TxtTaiKhoan.ReadOnly = false;
            TxtTaiKhoan.RightToLeft = RightToLeft.No;
            TxtTaiKhoan.SelectedText = "";
            TxtTaiKhoan.SelectionLength = 0;
            TxtTaiKhoan.SelectionStart = 0;
            TxtTaiKhoan.ShortcutsEnabled = true;
            TxtTaiKhoan.Size = new Size(351, 48);
            TxtTaiKhoan.TabIndex = 0;
            TxtTaiKhoan.TabStop = false;
            TxtTaiKhoan.Text = "👤 Tài khoản";
            TxtTaiKhoan.TextAlign = HorizontalAlignment.Left;
            TxtTaiKhoan.TrailingIcon = null;
            TxtTaiKhoan.UseSystemPasswordChar = false;
            TxtTaiKhoan.Click += TxtTaiKhoan_Enter;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 2);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(652, 801);
            panel1.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(652, 801);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // DangNhap
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1316, 805);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "DangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel2;
        private Panel panel3;
        private Label LblStatus;
        private Label label4;
        private Button BtnDangKy;
        private Button BtnXacNhan;
        private CheckBox chkXacNhan;
        private Label label3;
        private Label label2;
        private Label label1;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private MaterialSkin.Controls.MaterialTextBox2 TxtMatKhau;
        private MaterialSkin.Controls.MaterialTextBox2 TxtTaiKhoan;
        private Panel panel1;
        private PictureBox pictureBox1;
    }
}
