namespace DOANMONHOC
{
    partial class frmHoaDon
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHoaDon));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            tableLayoutPanel1 = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblHeader = new Label();
            panel3 = new Panel();
            panel6 = new Panel();
            lblTongTien = new Label();
            lblTrangThai = new Label();
            btnThanhToan = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            pnlRight = new Panel();
            lblTimThuoc = new Label();
            lblGiaBan = new Label();
            lblTonKho = new Label();
            lblHanDung = new Label();
            lblSoLuong = new Label();
            cboTimThuoc = new ComboBox();
            txtSoLuong = new TextBox();
            btnPlus = new Button();
            btnMinus = new Button();
            BtnThemHang = new Button();
            pnlLeft = new Panel();
            lblGioHang = new Label();
            lblSoMon = new Label();
            dgvGioHang = new DataGridView();
            MaThuoc = new DataGridViewTextBoxColumn();
            TenThuoc = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            HanDung = new DataGridViewTextBoxColumn();
            btnXoaHang = new Button();
            btnLamMoi = new Button();
            btnXuatPDF = new Button();
            pnlKho = new Panel();
            lblKho = new Label();
            dgvKho = new DataGridView();
            MaLo = new DataGridViewTextBoxColumn();
            SoLuongTon = new DataGridViewTextBoxColumn();
            SoLuongCanhBao = new DataGridViewTextBoxColumn();
            GiaNhap = new DataGridViewTextBoxColumn();
            NgaySanXuat = new DataGridViewTextBoxColumn();
            NgayHetHan = new DataGridViewTextBoxColumn();
            ViTri = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            tabInfo = new TabControl();
            tabLS = new TabPage();
            lstLichSu = new ListBox();
            tabCanhBao = new TabPage();
            dgvCanhBao = new DataGridView();
            tableLayoutPanel1.SuspendLayout();
            pnlHeader.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
            pnlKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKho).BeginInit();
            groupBox1.SuspendLayout();
            tabInfo.SuspendLayout();
            tabLS.SuspendLayout();
            tabCanhBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCanhBao).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(pnlHeader, 0, 0);
            tableLayoutPanel1.Controls.Add(panel3, 0, 2);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 13.3869705F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 76.30512F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10.3079062F));
            tableLayoutPanel1.Size = new Size(1174, 773);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.Navy;
            pnlHeader.BackgroundImage = (Image)resources.GetObject("pnlHeader.BackgroundImage");
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(3, 3);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1168, 97);
            pnlHeader.TabIndex = 20;
            // 
            // lblHeader
            // 
            lblHeader.Anchor = AnchorStyles.None;
            lblHeader.AutoSize = true;
            lblHeader.BackColor = Color.Teal;
            lblHeader.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.ForeColor = SystemColors.ButtonHighlight;
            lblHeader.Location = new Point(379, 18);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(661, 81);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "HÓA ĐƠN BÁN HÀNG";
            // 
            // panel3
            // 
            panel3.Controls.Add(panel6);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 695);
            panel3.Name = "panel3";
            panel3.Size = new Size(1168, 75);
            panel3.TabIndex = 2;
            // 
            // panel6
            // 
            panel6.BackColor = Color.Teal;
            panel6.BackgroundImage = Properties.Resources._397f1c801ac7eb6f3ba8cc55d3fd4382;
            panel6.Controls.Add(lblTongTien);
            panel6.Controls.Add(lblTrangThai);
            panel6.Controls.Add(btnThanhToan);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(1168, 75);
            panel6.TabIndex = 26;
            // 
            // lblTongTien
            // 
            lblTongTien.Anchor = AnchorStyles.None;
            lblTongTien.AutoSize = true;
            lblTongTien.BackColor = Color.Teal;
            lblTongTien.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongTien.ForeColor = Color.White;
            lblTongTien.Location = new Point(39, 22);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(202, 46);
            lblTongTien.TabIndex = 3;
            lblTongTien.Text = "TỔNG TIỀN";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Anchor = AnchorStyles.None;
            lblTrangThai.AutoSize = true;
            lblTrangThai.BackColor = Color.Navy;
            lblTrangThai.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = Color.White;
            lblTrangThai.Location = new Point(587, 22);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(153, 46);
            lblTrangThai.TabIndex = 4;
            lblTrangThai.Text = "Sẵn sàng";
            // 
            // btnThanhToan
            // 
            btnThanhToan.Anchor = AnchorStyles.None;
            btnThanhToan.BackColor = Color.Teal;
            btnThanhToan.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(797, 20);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(267, 46);
            btnThanhToan.TabIndex = 5;
            btnThanhToan.Text = "THANH TOÁN";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += BtnThanhToan_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(pnlRight, 1, 0);
            tableLayoutPanel2.Controls.Add(pnlLeft, 0, 0);
            tableLayoutPanel2.Controls.Add(pnlKho, 0, 1);
            tableLayoutPanel2.Controls.Add(groupBox1, 1, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 106);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 56.5217361F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 43.4782639F));
            tableLayoutPanel2.Size = new Size(1168, 583);
            tableLayoutPanel2.TabIndex = 21;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.Navy;
            pnlRight.BackgroundImage = Properties.Resources._397f1c801ac7eb6f3ba8cc55d3fd4382;
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Controls.Add(lblTimThuoc);
            pnlRight.Controls.Add(lblGiaBan);
            pnlRight.Controls.Add(lblTonKho);
            pnlRight.Controls.Add(lblHanDung);
            pnlRight.Controls.Add(lblSoLuong);
            pnlRight.Controls.Add(cboTimThuoc);
            pnlRight.Controls.Add(txtSoLuong);
            pnlRight.Controls.Add(btnPlus);
            pnlRight.Controls.Add(btnMinus);
            pnlRight.Controls.Add(BtnThemHang);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(587, 3);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(578, 323);
            pnlRight.TabIndex = 22;
            // 
            // lblTimThuoc
            // 
            lblTimThuoc.AutoSize = true;
            lblTimThuoc.BackColor = Color.SteelBlue;
            lblTimThuoc.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTimThuoc.ForeColor = Color.White;
            lblTimThuoc.Location = new Point(3, 134);
            lblTimThuoc.Name = "lblTimThuoc";
            lblTimThuoc.Size = new Size(177, 25);
            lblTimThuoc.TabIndex = 0;
            lblTimThuoc.Text = "TÌM THÊM THUỐC";
            // 
            // lblGiaBan
            // 
            lblGiaBan.AutoSize = true;
            lblGiaBan.Font = new Font("Segoe UI", 14.25F);
            lblGiaBan.ForeColor = Color.White;
            lblGiaBan.Location = new Point(48, 64);
            lblGiaBan.Name = "lblGiaBan";
            lblGiaBan.Size = new Size(95, 32);
            lblGiaBan.TabIndex = 1;
            lblGiaBan.Text = "Giá bán";
            // 
            // lblTonKho
            // 
            lblTonKho.AutoSize = true;
            lblTonKho.Font = new Font("Segoe UI", 14.25F);
            lblTonKho.ForeColor = Color.White;
            lblTonKho.Location = new Point(446, 65);
            lblTonKho.Name = "lblTonKho";
            lblTonKho.Size = new Size(102, 32);
            lblTonKho.TabIndex = 2;
            lblTonKho.Text = "Tồn kho";
            // 
            // lblHanDung
            // 
            lblHanDung.AutoSize = true;
            lblHanDung.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHanDung.ForeColor = Color.Transparent;
            lblHanDung.Location = new Point(325, 69);
            lblHanDung.Name = "lblHanDung";
            lblHanDung.Size = new Size(95, 25);
            lblHanDung.TabIndex = 3;
            lblHanDung.Text = "Hạn dùng";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 14.25F);
            lblSoLuong.ForeColor = Color.White;
            lblSoLuong.Location = new Point(42, 205);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(110, 32);
            lblSoLuong.TabIndex = 4;
            lblSoLuong.Text = "Số lượng";
            // 
            // cboTimThuoc
            // 
            cboTimThuoc.Location = new Point(193, 131);
            cboTimThuoc.Name = "cboTimThuoc";
            cboTimThuoc.Size = new Size(209, 28);
            cboTimThuoc.TabIndex = 5;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(165, 212);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(165, 27);
            txtSoLuong.TabIndex = 6;
            // 
            // btnPlus
            // 
            btnPlus.BackColor = Color.SteelBlue;
            btnPlus.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPlus.ForeColor = Color.White;
            btnPlus.Location = new Point(368, 202);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(57, 41);
            btnPlus.TabIndex = 7;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = false;
            btnPlus.Click += btnPlus_Click;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = Color.SteelBlue;
            btnMinus.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMinus.ForeColor = Color.White;
            btnMinus.Location = new Point(480, 202);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(57, 41);
            btnMinus.TabIndex = 8;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = false;
            btnMinus.Click += btnMinus_Click;
            // 
            // BtnThemHang
            // 
            BtnThemHang.BackColor = Color.SteelBlue;
            BtnThemHang.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnThemHang.ForeColor = Color.White;
            BtnThemHang.Location = new Point(405, 122);
            BtnThemHang.Name = "BtnThemHang";
            BtnThemHang.Size = new Size(166, 42);
            BtnThemHang.TabIndex = 9;
            BtnThemHang.Text = "Thêm Vào Giỏ";
            BtnThemHang.UseVisualStyleBackColor = false;
            BtnThemHang.Click += BtnThemHang_Click;
            // 
            // pnlLeft
            // 
            pnlLeft.AllowDrop = true;
            pnlLeft.AutoSize = true;
            pnlLeft.BackColor = Color.Navy;
            pnlLeft.BackgroundImage = Properties.Resources._397f1c801ac7eb6f3ba8cc55d3fd4382;
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlLeft.Controls.Add(lblGioHang);
            pnlLeft.Controls.Add(lblSoMon);
            pnlLeft.Controls.Add(dgvGioHang);
            pnlLeft.Controls.Add(btnXoaHang);
            pnlLeft.Controls.Add(btnLamMoi);
            pnlLeft.Controls.Add(btnXuatPDF);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(3, 3);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(578, 323);
            pnlLeft.TabIndex = 15;
            // 
            // lblGioHang
            // 
            lblGioHang.AutoSize = true;
            lblGioHang.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGioHang.ForeColor = SystemColors.ButtonHighlight;
            lblGioHang.Location = new Point(35, -4);
            lblGioHang.Name = "lblGioHang";
            lblGioHang.Size = new Size(191, 46);
            lblGioHang.TabIndex = 0;
            lblGioHang.Text = "GIỎ HÀNG";
            // 
            // lblSoMon
            // 
            lblSoMon.Anchor = AnchorStyles.None;
            lblSoMon.AutoSize = true;
            lblSoMon.BackColor = Color.FromArgb(0, 192, 192);
            lblSoMon.BorderStyle = BorderStyle.FixedSingle;
            lblSoMon.Font = new Font("Segoe UI", 13F);
            lblSoMon.ForeColor = Color.White;
            lblSoMon.Location = new Point(46, 52);
            lblSoMon.Name = "lblSoMon";
            lblSoMon.Size = new Size(126, 32);
            lblSoMon.TabIndex = 1;
            lblSoMon.Text = "0 sản phẩm";
            // 
            // dgvGioHang
            // 
            dgvGioHang.AllowUserToAddRows = false;
            dgvGioHang.Anchor = AnchorStyles.None;
            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Teal;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvGioHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvGioHang.ColumnHeadersHeight = 29;
            dgvGioHang.Columns.AddRange(new DataGridViewColumn[] { MaThuoc, TenThuoc, SoLuong, DonGia, ThanhTien, HanDung });
            dgvGioHang.EnableHeadersVisualStyles = false;
            dgvGioHang.Location = new Point(34, 100);
            dgvGioHang.Name = "dgvGioHang";
            dgvGioHang.RowHeadersWidth = 51;
            dataGridViewCellStyle2.BackColor = Color.White;
            dgvGioHang.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGioHang.Size = new Size(531, 156);
            dgvGioHang.TabIndex = 2;
            dgvGioHang.CellClick += dgvGioHang_CellContentClick;
            // 
            // MaThuoc
            // 
            MaThuoc.HeaderText = "Mã Thuốc";
            MaThuoc.MinimumWidth = 6;
            MaThuoc.Name = "MaThuoc";
            // 
            // TenThuoc
            // 
            TenThuoc.HeaderText = "Tên Thuốc";
            TenThuoc.MinimumWidth = 6;
            TenThuoc.Name = "TenThuoc";
            // 
            // SoLuong
            // 
            SoLuong.HeaderText = "SL";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            // 
            // DonGia
            // 
            DonGia.HeaderText = "Đơn Giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            // 
            // ThanhTien
            // 
            ThanhTien.HeaderText = "Thành Tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            // 
            // HanDung
            // 
            HanDung.HeaderText = "Hạn Dùng";
            HanDung.MinimumWidth = 6;
            HanDung.Name = "HanDung";
            // 
            // btnXoaHang
            // 
            btnXoaHang.Anchor = AnchorStyles.None;
            btnXoaHang.ForeColor = Color.White;
            btnXoaHang.Location = new Point(151, 262);
            btnXoaHang.Name = "btnXoaHang";
            btnXoaHang.Size = new Size(75, 33);
            btnXoaHang.TabIndex = 4;
            btnXoaHang.Text = "Xóa";
            btnXoaHang.Click += BtnXoaHang_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.None;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(324, 262);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(75, 33);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm Mới";
            btnLamMoi.Click += BtnLamMoi_Click;
            // 
            // btnXuatPDF
            // 
            btnXuatPDF.Anchor = AnchorStyles.None;
            btnXuatPDF.ForeColor = Color.White;
            btnXuatPDF.Location = new Point(441, 262);
            btnXuatPDF.Name = "btnXuatPDF";
            btnXuatPDF.Size = new Size(108, 33);
            btnXuatPDF.TabIndex = 6;
            btnXuatPDF.Text = "Xuất PDF";
            btnXuatPDF.Click += BtnXuatPDF_Click_1;
            // 
            // pnlKho
            // 
            pnlKho.AllowDrop = true;
            pnlKho.BackColor = Color.Navy;
            pnlKho.BackgroundImage = Properties.Resources._397f1c801ac7eb6f3ba8cc55d3fd4382;
            pnlKho.BorderStyle = BorderStyle.FixedSingle;
            pnlKho.Controls.Add(lblKho);
            pnlKho.Controls.Add(dgvKho);
            pnlKho.Dock = DockStyle.Fill;
            pnlKho.Location = new Point(3, 332);
            pnlKho.Name = "pnlKho";
            pnlKho.Size = new Size(578, 248);
            pnlKho.TabIndex = 21;
            // 
            // lblKho
            // 
            lblKho.AutoSize = true;
            lblKho.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKho.ForeColor = SystemColors.ButtonHighlight;
            lblKho.Location = new Point(35, 12);
            lblKho.Name = "lblKho";
            lblKho.Size = new Size(212, 30);
            lblKho.TabIndex = 0;
            lblKho.Text = "TỒN KHO THEO LÔ";
            // 
            // dgvKho
            // 
            dgvKho.AllowUserToAddRows = false;
            dgvKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKho.BackgroundColor = Color.White;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.Teal;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvKho.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvKho.ColumnHeadersHeight = 29;
            dgvKho.Columns.AddRange(new DataGridViewColumn[] { MaLo, SoLuongTon, SoLuongCanhBao, GiaNhap, NgaySanXuat, NgayHetHan, ViTri });
            dgvKho.EnableHeadersVisualStyles = false;
            dgvKho.GridColor = Color.White;
            dgvKho.Location = new Point(5, 41);
            dgvKho.Name = "dgvKho";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvKho.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvKho.RowHeadersWidth = 51;
            dataGridViewCellStyle5.BackColor = Color.White;
            dgvKho.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvKho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKho.Size = new Size(544, 229);
            dgvKho.TabIndex = 1;
            // 
            // MaLo
            // 
            MaLo.HeaderText = "Mã Lô";
            MaLo.MinimumWidth = 6;
            MaLo.Name = "MaLo";
            // 
            // SoLuongTon
            // 
            SoLuongTon.HeaderText = "SL Tồn";
            SoLuongTon.MinimumWidth = 6;
            SoLuongTon.Name = "SoLuongTon";
            // 
            // SoLuongCanhBao
            // 
            SoLuongCanhBao.HeaderText = "SL Cảnh Báo";
            SoLuongCanhBao.MinimumWidth = 6;
            SoLuongCanhBao.Name = "SoLuongCanhBao";
            // 
            // GiaNhap
            // 
            GiaNhap.HeaderText = "Giá Nhập";
            GiaNhap.MinimumWidth = 6;
            GiaNhap.Name = "GiaNhap";
            // 
            // NgaySanXuat
            // 
            NgaySanXuat.HeaderText = "NSX";
            NgaySanXuat.MinimumWidth = 6;
            NgaySanXuat.Name = "NgaySanXuat";
            // 
            // NgayHetHan
            // 
            NgayHetHan.HeaderText = "HSD";
            NgayHetHan.MinimumWidth = 6;
            NgayHetHan.Name = "NgayHetHan";
            // 
            // ViTri
            // 
            ViTri.HeaderText = "Vị Trí";
            ViTri.MinimumWidth = 6;
            ViTri.Name = "ViTri";
            // 
            // groupBox1
            // 
            groupBox1.BackgroundImage = Properties.Resources._397f1c801ac7eb6f3ba8cc55d3fd4382;
            groupBox1.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox1.Controls.Add(tabInfo);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(587, 332);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(578, 248);
            groupBox1.TabIndex = 27;
            groupBox1.TabStop = false;
            // 
            // tabInfo
            // 
            tabInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabInfo.Controls.Add(tabLS);
            tabInfo.Controls.Add(tabCanhBao);
            tabInfo.Font = new Font("Segoe UI", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            tabInfo.Location = new Point(73, 13);
            tabInfo.Name = "tabInfo";
            tabInfo.SelectedIndex = 0;
            tabInfo.Size = new Size(480, 222);
            tabInfo.TabIndex = 4;
            // 
            // tabLS
            // 
            tabLS.Controls.Add(lstLichSu);
            tabLS.Location = new Point(4, 34);
            tabLS.Name = "tabLS";
            tabLS.Size = new Size(472, 184);
            tabLS.TabIndex = 0;
            tabLS.Text = "Lịch Sử HD";
            // 
            // lstLichSu
            // 
            lstLichSu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            lstLichSu.BackColor = Color.White;
            lstLichSu.ForeColor = Color.Navy;
            lstLichSu.Location = new Point(932, 0);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(420, 754);
            lstLichSu.TabIndex = 0;
            // 
            // tabCanhBao
            // 
            tabCanhBao.Controls.Add(dgvCanhBao);
            tabCanhBao.Location = new Point(4, 34);
            tabCanhBao.Name = "tabCanhBao";
            tabCanhBao.Size = new Size(472, 184);
            tabCanhBao.TabIndex = 1;
            tabCanhBao.Text = "Tồn Kho Thấp";
            // 
            // dgvCanhBao
            // 
            dgvCanhBao.BackgroundColor = Color.White;
            dgvCanhBao.ColumnHeadersHeight = 29;
            dgvCanhBao.Dock = DockStyle.Fill;
            dgvCanhBao.Location = new Point(0, 0);
            dgvCanhBao.Name = "dgvCanhBao";
            dgvCanhBao.RowHeadersWidth = 51;
            dgvCanhBao.Size = new Size(472, 184);
            dgvCanhBao.TabIndex = 0;
            // 
            // frmHoaDon
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = Properties.Resources._888888888;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1174, 773);
            Controls.Add(tableLayoutPanel1);
            DoubleBuffered = true;
            Name = "frmHoaDon";
            Text = "frmHoaDon";
            Load += frmHoaDon_Load;
            Click += frmHoaDon_Load;
            tableLayoutPanel1.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            panel3.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
            pnlKho.ResumeLayout(false);
            pnlKho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKho).EndInit();
            groupBox1.ResumeLayout(false);
            tabInfo.ResumeLayout(false);
            tabLS.ResumeLayout(false);
            tabCanhBao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCanhBao).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label lblHeader;
        private Panel panel7;
        private Panel panel3;
        private Panel pnlHeader;
        private Panel panel6;
        private Label lblTongTien;
        private Label lblTrangThai;
        private Button btnThanhToan;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel pnlRight;
        private Label lblTimThuoc;
        private Label lblGiaBan;
        private Label lblTonKho;
        private Label lblHanDung;
        private Label lblSoLuong;
        private ComboBox cboTimThuoc;
        private TextBox txtSoLuong;
        private Button btnPlus;
        private Button btnMinus;
        private Button BtnThemHang;
        private Panel pnlLeft;
        private Label lblGioHang;
        private Label lblSoMon;
        private DataGridView dgvGioHang;
        private DataGridViewTextBoxColumn MaThuoc;
        private DataGridViewTextBoxColumn TenThuoc;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn ThanhTien;
        private DataGridViewTextBoxColumn HanDung;
        private Button btnXoaHang;
        private Button btnLamMoi;
        private Button btnXuatPDF;
        private Panel pnlKho;
        private Label lblKho;
        private DataGridView dgvKho;
        private DataGridViewTextBoxColumn MaLo;
        private DataGridViewTextBoxColumn SoLuongTon;
        private DataGridViewTextBoxColumn SoLuongCanhBao;
        private DataGridViewTextBoxColumn GiaNhap;
        private DataGridViewTextBoxColumn NgaySanXuat;
        private DataGridViewTextBoxColumn NgayHetHan;
        private DataGridViewTextBoxColumn ViTri;
        private GroupBox groupBox1;
        private TabControl tabInfo;
        private TabPage tabLS;
        private ListBox lstLichSu;
        private TabPage tabCanhBao;
        private DataGridView dgvCanhBao;
    }
}