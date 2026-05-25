namespace DOANMONHOC.GUI
{
    partial class UC_Kho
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
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            uiPanel1 = new Sunny.UI.UIPanel();
            btnXoa = new Button();
            btnSua = new Button();
            btnLamMoi = new Button();
            btnLoc = new Button();
            btnKiemKho = new Button();
            btnThem = new Button();
            txtTimKiem = new TextBox();
            label1 = new Label();
            panel2 = new Panel();
            groupBox1 = new GroupBox();
            dgvKho = new DataGridView();
            panel3 = new Panel();
            label8 = new Label();
            txtGiaNhap = new TextBox();
            btnThoat = new Button();
            btnXuatExcel = new Button();
            btnXuatKho = new Button();
            label13 = new Label();
            txtSoLuong = new TextBox();
            cboNCC = new ComboBox();
            label12 = new Label();
            txtSoLuongCanhBao = new TextBox();
            label11 = new Label();
            txtSoLuongHienTai = new TextBox();
            btnLichSu = new Button();
            label7 = new Label();
            dtpHSD = new DateTimePicker();
            label4 = new Label();
            textBox4 = new TextBox();
            txtMaLo = new TextBox();
            cboThuoc = new ComboBox();
            dtpNSX = new DateTimePicker();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            uiPanel1.SuspendLayout();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKho).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel2, 0, 1);
            tableLayoutPanel1.Controls.Add(panel3, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 17.9087486F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 48.41509F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.6761665F));
            tableLayoutPanel1.Size = new Size(1251, 1052);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(uiPanel1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 4);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1245, 180);
            panel1.TabIndex = 16;
            // 
            // uiPanel1
            // 
            uiPanel1.Controls.Add(btnXoa);
            uiPanel1.Controls.Add(btnSua);
            uiPanel1.Controls.Add(btnLamMoi);
            uiPanel1.Controls.Add(btnLoc);
            uiPanel1.Controls.Add(btnKiemKho);
            uiPanel1.Controls.Add(btnThem);
            uiPanel1.Controls.Add(txtTimKiem);
            uiPanel1.Dock = DockStyle.Bottom;
            uiPanel1.FillColor = Color.White;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(0, 63);
            uiPanel1.Margin = new Padding(5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 15;
            uiPanel1.RectColor = Color.Black;
            uiPanel1.Size = new Size(1245, 117);
            uiPanel1.TabIndex = 14;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(255, 224, 192);
            btnXoa.ForeColor = Color.FromArgb(0, 0, 64);
            btnXoa.Location = new Point(676, 6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(87, 72);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(255, 224, 192);
            btnSua.ForeColor = Color.FromArgb(0, 0, 64);
            btnSua.Location = new Point(530, 6);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(87, 72);
            btnSua.TabIndex = 14;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(192, 192, 255);
            btnLamMoi.Location = new Point(256, 46);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(93, 29);
            btnLamMoi.TabIndex = 13;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnLoc
            // 
            btnLoc.BackColor = Color.FromArgb(192, 192, 255);
            btnLoc.Location = new Point(256, 3);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(93, 37);
            btnLoc.TabIndex = 12;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = false;
            btnLoc.Click += btnLoc_Click;
            // 
            // btnKiemKho
            // 
            btnKiemKho.BackColor = Color.FromArgb(255, 224, 192);
            btnKiemKho.ForeColor = Color.FromArgb(0, 0, 64);
            btnKiemKho.Location = new Point(786, 7);
            btnKiemKho.Name = "btnKiemKho";
            btnKiemKho.Size = new Size(87, 72);
            btnKiemKho.TabIndex = 10;
            btnKiemKho.Text = "Kiểm kho ";
            btnKiemKho.UseVisualStyleBackColor = false;
            btnKiemKho.Click += btnKiemKho_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(255, 224, 192);
            btnThem.ForeColor = Color.FromArgb(0, 0, 64);
            btnThem.Location = new Point(423, 6);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(87, 72);
            btnThem.TabIndex = 7;
            btnThem.Text = "➕ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(16, 26);
            txtTimKiem.Multiline = true;
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(220, 43);
            txtTimKiem.TabIndex = 6;
            txtTimKiem.Text = "🔍Tìm kiếm";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(169, 31);
            label1.TabIndex = 13;
            label1.Text = "QUẢN LÝ KHO";
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBox1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 192);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1245, 501);
            panel2.TabIndex = 18;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvKho);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1245, 501);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "KHO";
            // 
            // dgvKho
            // 
            dgvKho.BackgroundColor = Color.White;
            dgvKho.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKho.Dock = DockStyle.Fill;
            dgvKho.Location = new Point(3, 30);
            dgvKho.Name = "dgvKho";
            dgvKho.RowHeadersWidth = 51;
            dgvKho.Size = new Size(1239, 468);
            dgvKho.TabIndex = 0;
            dgvKho.CellClick += dgvKho_CellClick;
            dgvKho.CellFormatting += dgvKho_CellFormatting;
            // 
            // panel3
            // 
            panel3.Controls.Add(label8);
            panel3.Controls.Add(txtGiaNhap);
            panel3.Controls.Add(btnThoat);
            panel3.Controls.Add(btnXuatExcel);
            panel3.Controls.Add(btnXuatKho);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(txtSoLuong);
            panel3.Controls.Add(cboNCC);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(txtSoLuongCanhBao);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(txtSoLuongHienTai);
            panel3.Controls.Add(btnLichSu);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(dtpHSD);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(textBox4);
            panel3.Controls.Add(txtMaLo);
            panel3.Controls.Add(cboThuoc);
            panel3.Controls.Add(dtpNSX);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 701);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(1245, 347);
            panel3.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(0, 0, 64);
            label8.Location = new Point(426, 244);
            label8.Name = "label8";
            label8.Size = new Size(81, 23);
            label8.TabIndex = 54;
            label8.Text = "Giá nhập";
            // 
            // txtGiaNhap
            // 
            txtGiaNhap.BackColor = Color.FromArgb(192, 192, 255);
            txtGiaNhap.Location = new Point(511, 239);
            txtGiaNhap.Name = "txtGiaNhap";
            txtGiaNhap.Size = new Size(206, 27);
            txtGiaNhap.TabIndex = 53;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(255, 224, 192);
            btnThoat.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThoat.ForeColor = Color.FromArgb(0, 0, 64);
            btnThoat.Location = new Point(974, 227);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(199, 97);
            btnThoat.TabIndex = 52;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.BackColor = Color.FromArgb(255, 224, 192);
            btnXuatExcel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXuatExcel.ForeColor = Color.FromArgb(0, 0, 64);
            btnXuatExcel.Location = new Point(974, 156);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(169, 65);
            btnXuatExcel.TabIndex = 51;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = false;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnXuatKho
            // 
            btnXuatKho.BackColor = Color.FromArgb(255, 224, 192);
            btnXuatKho.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXuatKho.ForeColor = Color.FromArgb(0, 0, 64);
            btnXuatKho.Location = new Point(798, 179);
            btnXuatKho.Name = "btnXuatKho";
            btnXuatKho.Size = new Size(169, 65);
            btnXuatKho.TabIndex = 50;
            btnXuatKho.Text = "Xuất Kho";
            btnXuatKho.UseVisualStyleBackColor = false;
            btnXuatKho.Click += btnXuatKho_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.FromArgb(0, 0, 64);
            label13.Location = new Point(37, 244);
            label13.Name = "label13";
            label13.Size = new Size(119, 23);
            label13.TabIndex = 49;
            label13.Text = "Nhà cung cấp";
            // 
            // txtSoLuong
            // 
            txtSoLuong.BackColor = Color.FromArgb(192, 192, 255);
            txtSoLuong.Location = new Point(449, 112);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(253, 27);
            txtSoLuong.TabIndex = 48;
            // 
            // cboNCC
            // 
            cboNCC.BackColor = Color.FromArgb(192, 192, 255);
            cboNCC.FormattingEnabled = true;
            cboNCC.Items.AddRange(new object[] { "Thuốc kháng sinh", "Thực phẩm bổ sung", "Dụng cụ y tế", "Vật tư y tế" });
            cboNCC.Location = new Point(189, 244);
            cboNCC.Margin = new Padding(3, 4, 3, 4);
            cboNCC.Name = "cboNCC";
            cboNCC.Size = new Size(211, 28);
            cboNCC.TabIndex = 39;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(0, 0, 64);
            label12.Location = new Point(363, 115);
            label12.Name = "label12";
            label12.Size = new Size(83, 23);
            label12.TabIndex = 47;
            label12.Text = "Số lượng";
            // 
            // txtSoLuongCanhBao
            // 
            txtSoLuongCanhBao.BackColor = Color.FromArgb(192, 192, 255);
            txtSoLuongCanhBao.Location = new Point(899, 105);
            txtSoLuongCanhBao.Name = "txtSoLuongCanhBao";
            txtSoLuongCanhBao.Size = new Size(146, 27);
            txtSoLuongCanhBao.TabIndex = 46;
            txtSoLuongCanhBao.Click += txtSoLuongCanhBao_TextChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(0, 0, 64);
            label11.Location = new Point(736, 105);
            label11.Name = "label11";
            label11.Size = new Size(160, 23);
            label11.TabIndex = 45;
            label11.Text = "Số lượng cảnh báo";
            // 
            // txtSoLuongHienTai
            // 
            txtSoLuongHienTai.BackColor = Color.FromArgb(192, 192, 255);
            txtSoLuongHienTai.Location = new Point(913, 60);
            txtSoLuongHienTai.Name = "txtSoLuongHienTai";
            txtSoLuongHienTai.Size = new Size(146, 27);
            txtSoLuongHienTai.TabIndex = 44;
            // 
            // btnLichSu
            // 
            btnLichSu.BackColor = Color.FromArgb(255, 224, 192);
            btnLichSu.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLichSu.ForeColor = Color.FromArgb(0, 0, 64);
            btnLichSu.Location = new Point(774, 259);
            btnLichSu.Name = "btnLichSu";
            btnLichSu.Size = new Size(169, 65);
            btnLichSu.TabIndex = 43;
            btnLichSu.Text = "Lịch Sử Xuất";
            btnLichSu.UseVisualStyleBackColor = false;
            btnLichSu.Click += btnLichSu_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(0, 0, 64);
            label7.Location = new Point(398, 179);
            label7.Name = "label7";
            label7.Size = new Size(112, 23);
            label7.TabIndex = 42;
            label7.Text = "Hạn sử dụng";
            // 
            // dtpHSD
            // 
            dtpHSD.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpHSD.CalendarMonthBackground = Color.White;
            dtpHSD.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpHSD.Format = DateTimePickerFormat.Short;
            dtpHSD.Location = new Point(529, 179);
            dtpHSD.Name = "dtpHSD";
            dtpHSD.Size = new Size(188, 30);
            dtpHSD.TabIndex = 41;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 0, 64);
            label4.Location = new Point(750, 61);
            label4.Name = "label4";
            label4.Size = new Size(148, 23);
            label4.TabIndex = 40;
            label4.Text = "Số lượng hiện tại";
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.FromArgb(192, 192, 255);
            textBox4.Location = new Point(135, 109);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(231, 27);
            textBox4.TabIndex = 38;
            // 
            // txtMaLo
            // 
            txtMaLo.BackColor = Color.FromArgb(192, 192, 255);
            txtMaLo.Location = new Point(127, 63);
            txtMaLo.Name = "txtMaLo";
            txtMaLo.Size = new Size(161, 27);
            txtMaLo.TabIndex = 37;
            // 
            // cboThuoc
            // 
            cboThuoc.BackColor = Color.FromArgb(192, 192, 255);
            cboThuoc.FormattingEnabled = true;
            cboThuoc.Location = new Point(426, 61);
            cboThuoc.Name = "cboThuoc";
            cboThuoc.Size = new Size(277, 28);
            cboThuoc.TabIndex = 36;
            // 
            // dtpNSX
            // 
            dtpNSX.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNSX.CalendarMonthBackground = Color.White;
            dtpNSX.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNSX.Format = DateTimePickerFormat.Short;
            dtpNSX.Location = new Point(178, 187);
            dtpNSX.Name = "dtpNSX";
            dtpNSX.Size = new Size(188, 30);
            dtpNSX.TabIndex = 35;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(0, 0, 64);
            label6.Location = new Point(37, 187);
            label6.Name = "label6";
            label6.Size = new Size(123, 23);
            label6.TabIndex = 34;
            label6.Text = "Ngày sản xuất";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 0, 64);
            label5.Location = new Point(334, 65);
            label5.Name = "label5";
            label5.Size = new Size(87, 23);
            label5.TabIndex = 33;
            label5.Text = "Tên thuốc";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(37, 116);
            label3.Name = "label3";
            label3.Size = new Size(93, 23);
            label3.TabIndex = 32;
            label3.Text = "Loại thuốc";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 0, 64);
            label2.Location = new Point(37, 69);
            label2.Name = "label2";
            label2.Size = new Size(55, 23);
            label2.TabIndex = 31;
            label2.Text = "Mã lô";
            // 
            // UC_Kho
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(tableLayoutPanel1);
            Name = "UC_Kho";
            Size = new Size(1251, 1052);
            Load += UC_Kho_Load;
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            uiPanel1.ResumeLayout(false);
            uiPanel1.PerformLayout();
            panel2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKho).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Sunny.UI.UIPanel uiPanel1;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLamMoi;
        private Button btnLoc;
        private Button btnKiemKho;
        private Button btnThem;
        private TextBox txtTimKiem;
        private Label label1;
        private Panel panel2;
        private GroupBox groupBox1;
        private DataGridView dgvKho;
        private Panel panel3;
        private Label label8;
        private TextBox txtGiaNhap;
        private Button btnThoat;
        private Button btnXuatExcel;
        private Button btnXuatKho;
        private Label label13;
        private TextBox txtSoLuong;
        private ComboBox cboNCC;
        private Label label12;
        private TextBox txtSoLuongCanhBao;
        private Label label11;
        private TextBox txtSoLuongHienTai;
        private Button btnLichSu;
        private Label label7;
        private DateTimePicker dtpHSD;
        private Label label4;
        private TextBox textBox4;
        private TextBox txtMaLo;
        private ComboBox cboThuoc;
        private DateTimePicker dtpNSX;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label label2;
    }
}
