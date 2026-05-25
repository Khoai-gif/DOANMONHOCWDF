namespace DOANMONHOC
{
    partial class TrangChu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tableLayoutMain = new TableLayoutPanel();
            PnlHome = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            label1 = new Label();
            BtnTrangChu = new Button();
            BtnKhachHang = new Button();
            BtnDonThuoc = new Button();
            BtnNhanVien = new Button();
            BtnBaoCao = new Button();
            BtnCaLamViec = new Button();
            BtnKho = new Button();
            BtnHoaDon = new Button();
            BtnDuDoan = new Button();
            BtnDangXuat = new Button();
            tableLayoutMain.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutMain
            // 
            tableLayoutMain.ColumnCount = 2;
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 297F));
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutMain.Controls.Add(PnlHome, 1, 0);
            tableLayoutMain.Controls.Add(flowLayoutPanel1, 0, 0);
            tableLayoutMain.Dock = DockStyle.Fill;
            tableLayoutMain.Location = new Point(0, 0);
            tableLayoutMain.Margin = new Padding(3, 4, 3, 4);
            tableLayoutMain.Name = "tableLayoutMain";
            tableLayoutMain.RowCount = 1;
            tableLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutMain.Size = new Size(1336, 1055);
            tableLayoutMain.TabIndex = 0;
            // 
            // PnlHome
            // 
            PnlHome.Dock = DockStyle.Fill;
            PnlHome.Location = new Point(300, 4);
            PnlHome.Margin = new Padding(3, 4, 3, 4);
            PnlHome.Name = "PnlHome";
            PnlHome.Size = new Size(1033, 1047);
            PnlHome.TabIndex = 10;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.BackColor = Color.FromArgb(32, 74, 93);
            flowLayoutPanel1.Controls.Add(label1);
            flowLayoutPanel1.Controls.Add(BtnTrangChu);
            flowLayoutPanel1.Controls.Add(BtnKhachHang);
            flowLayoutPanel1.Controls.Add(BtnDonThuoc);
            flowLayoutPanel1.Controls.Add(BtnNhanVien);
            flowLayoutPanel1.Controls.Add(BtnBaoCao);
            flowLayoutPanel1.Controls.Add(BtnCaLamViec);
            flowLayoutPanel1.Controls.Add(BtnKho);
            flowLayoutPanel1.Controls.Add(BtnHoaDon);
            flowLayoutPanel1.Controls.Add(BtnDuDoan);
            flowLayoutPanel1.Controls.Add(BtnDangXuat);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(291, 1049);
            flowLayoutPanel1.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(15, 10);
            label1.Margin = new Padding(15, 10, 3, 0);
            label1.Name = "label1";
            label1.Size = new Size(266, 35);
            label1.TabIndex = 30;
            label1.Text = "🏥 NHÀ THUỐC TKN";
            // 
            // BtnTrangChu
            // 
            BtnTrangChu.BackColor = Color.FromArgb(70, 130, 180);
            BtnTrangChu.FlatAppearance.BorderSize = 0;
            BtnTrangChu.FlatStyle = FlatStyle.Flat;
            BtnTrangChu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnTrangChu.ForeColor = Color.White;
            BtnTrangChu.Location = new Point(35, 65);
            BtnTrangChu.Margin = new Padding(35, 20, 10, 10);
            BtnTrangChu.Name = "BtnTrangChu";
            BtnTrangChu.Size = new Size(229, 67);
            BtnTrangChu.TabIndex = 20;
            BtnTrangChu.Text = "🏠 Trang chủ";
            BtnTrangChu.UseVisualStyleBackColor = false;
            BtnTrangChu.Click += BtnTrangChu_Click;
            // 
            // BtnKhachHang
            // 
            BtnKhachHang.BackColor = Color.FromArgb(70, 130, 180);
            BtnKhachHang.FlatAppearance.BorderSize = 0;
            BtnKhachHang.FlatStyle = FlatStyle.Flat;
            BtnKhachHang.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnKhachHang.ForeColor = Color.White;
            BtnKhachHang.Location = new Point(35, 152);
            BtnKhachHang.Margin = new Padding(35, 10, 3, 3);
            BtnKhachHang.Name = "BtnKhachHang";
            BtnKhachHang.Size = new Size(229, 67);
            BtnKhachHang.TabIndex = 21;
            BtnKhachHang.Text = "👤 Khách hàng";
            BtnKhachHang.UseVisualStyleBackColor = false;
            BtnKhachHang.Click += BtnKhachHang_Click;
            // 
            // BtnDonThuoc
            // 
            BtnDonThuoc.BackColor = Color.FromArgb(70, 130, 180);
            BtnDonThuoc.FlatAppearance.BorderSize = 0;
            BtnDonThuoc.FlatStyle = FlatStyle.Flat;
            BtnDonThuoc.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnDonThuoc.ForeColor = Color.White;
            BtnDonThuoc.Location = new Point(35, 237);
            BtnDonThuoc.Margin = new Padding(35, 15, 3, 3);
            BtnDonThuoc.Name = "BtnDonThuoc";
            BtnDonThuoc.Size = new Size(229, 67);
            BtnDonThuoc.TabIndex = 22;
            BtnDonThuoc.Text = "📋 Đơn thuốc";
            BtnDonThuoc.UseVisualStyleBackColor = false;
            BtnDonThuoc.Click += BtnDonThuoc_Click;
            // 
            // BtnNhanVien
            // 
            BtnNhanVien.BackColor = Color.FromArgb(70, 130, 180);
            BtnNhanVien.FlatAppearance.BorderSize = 0;
            BtnNhanVien.FlatStyle = FlatStyle.Flat;
            BtnNhanVien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnNhanVien.ForeColor = Color.White;
            BtnNhanVien.Location = new Point(35, 322);
            BtnNhanVien.Margin = new Padding(35, 15, 3, 3);
            BtnNhanVien.Name = "BtnNhanVien";
            BtnNhanVien.Size = new Size(229, 67);
            BtnNhanVien.TabIndex = 23;
            BtnNhanVien.Text = "👥 Nhân viên";
            BtnNhanVien.UseVisualStyleBackColor = false;
            BtnNhanVien.Click += BtnNhanVien_Click;
            // 
            // BtnBaoCao
            // 
            BtnBaoCao.BackColor = Color.FromArgb(70, 130, 180);
            BtnBaoCao.FlatAppearance.BorderSize = 0;
            BtnBaoCao.FlatStyle = FlatStyle.Flat;
            BtnBaoCao.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnBaoCao.ForeColor = Color.White;
            BtnBaoCao.Location = new Point(35, 407);
            BtnBaoCao.Margin = new Padding(35, 15, 3, 3);
            BtnBaoCao.Name = "BtnBaoCao";
            BtnBaoCao.Size = new Size(229, 67);
            BtnBaoCao.TabIndex = 24;
            BtnBaoCao.Text = "📊 Báo cáo";
            BtnBaoCao.UseVisualStyleBackColor = false;
            BtnBaoCao.Click += BtnBaoCao_Click;
            // 
            // BtnCaLamViec
            // 
            BtnCaLamViec.BackColor = Color.FromArgb(70, 130, 180);
            BtnCaLamViec.FlatAppearance.BorderSize = 0;
            BtnCaLamViec.FlatStyle = FlatStyle.Flat;
            BtnCaLamViec.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnCaLamViec.ForeColor = Color.White;
            BtnCaLamViec.Location = new Point(35, 492);
            BtnCaLamViec.Margin = new Padding(35, 15, 3, 3);
            BtnCaLamViec.Name = "BtnCaLamViec";
            BtnCaLamViec.Size = new Size(229, 67);
            BtnCaLamViec.TabIndex = 25;
            BtnCaLamViec.Text = "⏰ Ca làm việc";
            BtnCaLamViec.UseVisualStyleBackColor = false;
            BtnCaLamViec.Click += BtnCaLamViec_Click;
            // 
            // BtnKho
            // 
            BtnKho.BackColor = Color.FromArgb(70, 130, 180);
            BtnKho.FlatAppearance.BorderSize = 0;
            BtnKho.FlatStyle = FlatStyle.Flat;
            BtnKho.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnKho.ForeColor = Color.White;
            BtnKho.Location = new Point(35, 577);
            BtnKho.Margin = new Padding(35, 15, 3, 3);
            BtnKho.Name = "BtnKho";
            BtnKho.Size = new Size(229, 67);
            BtnKho.TabIndex = 26;
            BtnKho.Text = "📂 Kho";
            BtnKho.UseVisualStyleBackColor = false;
            BtnKho.Click += BtnKho_Click;
            // 
            // BtnHoaDon
            // 
            BtnHoaDon.BackColor = Color.FromArgb(70, 130, 180);
            BtnHoaDon.FlatAppearance.BorderSize = 0;
            BtnHoaDon.FlatStyle = FlatStyle.Flat;
            BtnHoaDon.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnHoaDon.ForeColor = Color.White;
            BtnHoaDon.Location = new Point(35, 662);
            BtnHoaDon.Margin = new Padding(35, 15, 3, 3);
            BtnHoaDon.Name = "BtnHoaDon";
            BtnHoaDon.Size = new Size(229, 67);
            BtnHoaDon.TabIndex = 28;
            BtnHoaDon.Text = "\U0001f9fe Hóa đơn";
            BtnHoaDon.UseVisualStyleBackColor = false;
            BtnHoaDon.Click += BtnHoaDon_Click;
            // 
            // BtnDuDoan
            // 
            BtnDuDoan.BackColor = Color.FromArgb(70, 130, 180);
            BtnDuDoan.FlatAppearance.BorderSize = 0;
            BtnDuDoan.FlatStyle = FlatStyle.Flat;
            BtnDuDoan.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnDuDoan.ForeColor = Color.White;
            BtnDuDoan.Location = new Point(35, 747);
            BtnDuDoan.Margin = new Padding(35, 15, 3, 3);
            BtnDuDoan.Name = "BtnDuDoan";
            BtnDuDoan.Size = new Size(229, 67);
            BtnDuDoan.TabIndex = 29;
            BtnDuDoan.Text = "🔮 Dự đoán";
            BtnDuDoan.UseVisualStyleBackColor = false;
            BtnDuDoan.Click += BtnDuDoan_Click;
            // 
            // BtnDangXuat
            // 
            BtnDangXuat.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            BtnDangXuat.BackColor = Color.FromArgb(220, 20, 60);
            BtnDangXuat.FlatAppearance.BorderSize = 0;
            BtnDangXuat.FlatStyle = FlatStyle.Flat;
            BtnDangXuat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnDangXuat.ForeColor = Color.White;
            BtnDangXuat.Location = new Point(30, 832);
            BtnDangXuat.Margin = new Padding(30, 15, 20, 0);
            BtnDangXuat.Name = "BtnDangXuat";
            BtnDangXuat.Size = new Size(234, 67);
            BtnDangXuat.TabIndex = 27;
            BtnDangXuat.Text = "🚪 Đăng xuất";
            BtnDangXuat.UseVisualStyleBackColor = false;
            BtnDangXuat.Click += BtnDangXuat_Click;
            // 
            // TrangChu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 248, 255);
            ClientSize = new Size(1336, 1055);
            Controls.Add(tableLayoutMain);
            Name = "TrangChu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhà Thuốc TKN - Hệ Thống Quản Lý";
            WindowState = FormWindowState.Maximized;
            Load += TrangChu_Load;
            tableLayoutMain.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutMain;
        private Panel PnlHome;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button BtnDuDoan;
        private Button BtnKho;
        private Button BtnDangXuat;
        private Button BtnHoaDon;
        private Button BtnCaLamViec;
        private Button BtnBaoCao;
        private Button BtnNhanVien;
        private Button BtnDonThuoc;
        private Button BtnKhachHang;
        private Button BtnTrangChu;
        private Label label1;
    }
}