namespace DOANMONHOC.GUI
{
    partial class frmChiTietKho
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
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBox1 = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dtpHSD = new DateTimePicker();
            dtpNSX = new DateTimePicker();
            cboNCC = new ComboBox();
            txtGiaNhap = new TextBox();
            txtSoLuong = new TextBox();
            cboThuoc = new ComboBox();
            txtMaLo = new TextBox();
            panel1 = new Panel();
            btnHuy = new Button();
            btnLuu = new Button();
            btnNhapLai = new Button();
            tableLayoutPanel1.SuspendLayout();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(groupBox1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel1, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 267F));
            tableLayoutPanel1.Size = new Size(1135, 913);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(0, 0, 64);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dtpHSD);
            groupBox1.Controls.Add(dtpNSX);
            groupBox1.Controls.Add(cboNCC);
            groupBox1.Controls.Add(txtGiaNhap);
            groupBox1.Controls.Add(txtSoLuong);
            groupBox1.Controls.Add(cboThuoc);
            groupBox1.Controls.Add(txtMaLo);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(3, 4);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(1129, 638);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "THÊM VÀO KHO";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.None;
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(547, 331);
            label7.Name = "label7";
            label7.Size = new Size(123, 28);
            label7.TabIndex = 13;
            label7.Text = "Hạn sử dụng";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(114, 331);
            label6.Name = "label6";
            label6.Size = new Size(135, 28);
            label6.TabIndex = 12;
            label6.Text = "Ngày sản xuất";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(129, 418);
            label5.Name = "label5";
            label5.Size = new Size(183, 28);
            label5.TabIndex = 11;
            label5.Text = "Chọn Nhà cung cấp";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(534, 248);
            label4.Name = "label4";
            label4.Size = new Size(92, 28);
            label4.TabIndex = 10;
            label4.Text = "Nhập giá";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(121, 248);
            label3.Name = "label3";
            label3.Size = new Size(142, 28);
            label3.TabIndex = 9;
            label3.Text = "Nhập số lượng";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(496, 143);
            label2.Name = "label2";
            label2.Size = new Size(65, 28);
            label2.TabIndex = 8;
            label2.Text = "Thuốc";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(129, 148);
            label1.Name = "label1";
            label1.Size = new Size(66, 28);
            label1.TabIndex = 7;
            label1.Text = "Mã Lô";
            // 
            // dtpHSD
            // 
            dtpHSD.Anchor = AnchorStyles.None;
            dtpHSD.Font = new Font("Segoe UI", 12F);
            dtpHSD.Location = new Point(688, 323);
            dtpHSD.Margin = new Padding(3, 4, 3, 4);
            dtpHSD.Name = "dtpHSD";
            dtpHSD.Size = new Size(233, 34);
            dtpHSD.TabIndex = 6;
            // 
            // dtpNSX
            // 
            dtpNSX.Anchor = AnchorStyles.None;
            dtpNSX.Font = new Font("Segoe UI", 12F);
            dtpNSX.Location = new Point(271, 323);
            dtpNSX.Margin = new Padding(3, 4, 3, 4);
            dtpNSX.Name = "dtpNSX";
            dtpNSX.Size = new Size(223, 34);
            dtpNSX.TabIndex = 5;
            // 
            // cboNCC
            // 
            cboNCC.Anchor = AnchorStyles.None;
            cboNCC.FormattingEnabled = true;
            cboNCC.Location = new Point(342, 410);
            cboNCC.Margin = new Padding(3, 4, 3, 4);
            cboNCC.Name = "cboNCC";
            cboNCC.Size = new Size(138, 36);
            cboNCC.TabIndex = 4;
            // 
            // txtGiaNhap
            // 
            txtGiaNhap.Anchor = AnchorStyles.None;
            txtGiaNhap.Location = new Point(640, 238);
            txtGiaNhap.Margin = new Padding(3, 4, 3, 4);
            txtGiaNhap.Name = "txtGiaNhap";
            txtGiaNhap.Size = new Size(211, 34);
            txtGiaNhap.TabIndex = 3;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Anchor = AnchorStyles.None;
            txtSoLuong.Location = new Point(269, 242);
            txtSoLuong.Margin = new Padding(3, 4, 3, 4);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(143, 34);
            txtSoLuong.TabIndex = 2;
            // 
            // cboThuoc
            // 
            cboThuoc.Anchor = AnchorStyles.None;
            cboThuoc.FormattingEnabled = true;
            cboThuoc.Location = new Point(603, 143);
            cboThuoc.Margin = new Padding(3, 4, 3, 4);
            cboThuoc.Name = "cboThuoc";
            cboThuoc.Size = new Size(175, 36);
            cboThuoc.TabIndex = 1;
            // 
            // txtMaLo
            // 
            txtMaLo.Anchor = AnchorStyles.None;
            txtMaLo.Location = new Point(200, 139);
            txtMaLo.Margin = new Padding(3, 4, 3, 4);
            txtMaLo.Name = "txtMaLo";
            txtMaLo.Size = new Size(165, 34);
            txtMaLo.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 0, 64);
            panel1.Controls.Add(btnHuy);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(btnNhapLai);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 650);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1129, 259);
            panel1.TabIndex = 18;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = AnchorStyles.None;
            btnHuy.BackColor = Color.FromArgb(0, 0, 192);
            btnHuy.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(697, 101);
            btnHuy.Margin = new Padding(3, 4, 3, 4);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(154, 60);
            btnHuy.TabIndex = 21;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.None;
            btnLuu.BackColor = Color.FromArgb(0, 0, 192);
            btnLuu.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(257, 99);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(128, 60);
            btnLuu.TabIndex = 20;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnNhapLai
            // 
            btnNhapLai.Anchor = AnchorStyles.None;
            btnNhapLai.BackColor = Color.FromArgb(0, 0, 192);
            btnNhapLai.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnNhapLai.ForeColor = Color.White;
            btnNhapLai.Location = new Point(472, 99);
            btnNhapLai.Margin = new Padding(3, 4, 3, 4);
            btnNhapLai.Name = "btnNhapLai";
            btnNhapLai.Size = new Size(128, 65);
            btnNhapLai.TabIndex = 19;
            btnNhapLai.Text = "Nhập lại";
            btnNhapLai.UseVisualStyleBackColor = false;
            btnNhapLai.Click += btnNhapLai_Click;
            // 
            // frmChiTietKho
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1135, 913);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmChiTietKho";
            Text = "frmChiTietKho";
            WindowState = FormWindowState.Maximized;
            Load += frmChiTietKho_Load;
            tableLayoutPanel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox groupBox1;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpHSD;
        private DateTimePicker dtpNSX;
        private ComboBox cboNCC;
        private TextBox txtGiaNhap;
        private TextBox txtSoLuong;
        private ComboBox cboThuoc;
        private TextBox txtMaLo;
        private Panel panel1;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnNhapLai;
    }
}