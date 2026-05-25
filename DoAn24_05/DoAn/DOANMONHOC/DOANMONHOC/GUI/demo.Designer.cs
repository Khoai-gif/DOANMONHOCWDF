namespace DOANMONHOC.GUI
{
    partial class demo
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
            PnlHome = new Panel();
            tableLayoutMain = new TableLayoutPanel();
            panel1 = new Panel();
            BtnDuDoan = new Button();
            BtnHoaDon = new Button();
            label1 = new Label();
            BtnDangXuat = new Button();
            BtnKho = new Button();
            BtnCaLamViec = new Button();
            BtnBaoCao = new Button();
            BtnNhanVien = new Button();
            BtnDonThuoc = new Button();
            BtnKhachHang = new Button();
            BtnTrangChu = new Button();
            tableLayoutMain.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // PnlHome
            // 
            PnlHome.Dock = DockStyle.Fill;
            PnlHome.Location = new Point(300, 4);
            PnlHome.Margin = new Padding(3, 4, 3, 4);
            PnlHome.Name = "PnlHome";
            PnlHome.Size = new Size(1207, 992);
            PnlHome.TabIndex = 10;
            // 
            // tableLayoutMain
            // 
            tableLayoutMain.ColumnCount = 2;
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 297F));
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutMain.Controls.Add(panel1, 0, 0);
            tableLayoutMain.Controls.Add(PnlHome, 1, 0);
            tableLayoutMain.Dock = DockStyle.Fill;
            tableLayoutMain.Location = new Point(0, 0);
            tableLayoutMain.Margin = new Padding(3, 4, 3, 4);
            tableLayoutMain.Name = "tableLayoutMain";
            tableLayoutMain.RowCount = 1;
            tableLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutMain.Size = new Size(1510, 1000);
            tableLayoutMain.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(32, 74, 93);
            panel1.Controls.Add(BtnDuDoan);
            panel1.Controls.Add(BtnHoaDon);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(BtnDangXuat);
            panel1.Controls.Add(BtnKho);
            panel1.Controls.Add(BtnCaLamViec);
            panel1.Controls.Add(BtnBaoCao);
            panel1.Controls.Add(BtnNhanVien);
            panel1.Controls.Add(BtnDonThuoc);
            panel1.Controls.Add(BtnKhachHang);
            panel1.Controls.Add(BtnTrangChu);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(291, 994);
            panel1.TabIndex = 9;
            // 
            // BtnDuDoan
            // 
            BtnDuDoan.BackColor = Color.FromArgb(70, 130, 180);
            BtnDuDoan.FlatAppearance.BorderSize = 0;
            BtnDuDoan.FlatStyle = FlatStyle.Flat;
            BtnDuDoan.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnDuDoan.ForeColor = Color.White;
            BtnDuDoan.Location = new Point(38, 803);
            BtnDuDoan.Name = "BtnDuDoan";
            BtnDuDoan.Size = new Size(229, 67);
            BtnDuDoan.TabIndex = 19;
            BtnDuDoan.Text = "🔮 Dự đoán";
            BtnDuDoan.UseVisualStyleBackColor = false;
            // 
            // BtnHoaDon
            // 
            BtnHoaDon.BackColor = Color.FromArgb(70, 130, 180);
            BtnHoaDon.FlatAppearance.BorderSize = 0;
            BtnHoaDon.FlatStyle = FlatStyle.Flat;
            BtnHoaDon.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnHoaDon.ForeColor = Color.White;
            BtnHoaDon.Location = new Point(38, 712);
            BtnHoaDon.Name = "BtnHoaDon";
            BtnHoaDon.Size = new Size(229, 67);
            BtnHoaDon.TabIndex = 18;
            BtnHoaDon.Text = "\U0001f9fe Hóa đơn";
            BtnHoaDon.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(14, 27);
            label1.Name = "label1";
            label1.Size = new Size(286, 37);
            label1.TabIndex = 17;
            label1.Text = "🏥 NHÀ THUỐC TKN";
            // 
            // BtnDangXuat
            // 
            BtnDangXuat.BackColor = Color.FromArgb(220, 20, 60);
            BtnDangXuat.FlatAppearance.BorderSize = 0;
            BtnDangXuat.FlatStyle = FlatStyle.Flat;
            BtnDangXuat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnDangXuat.ForeColor = Color.White;
            BtnDangXuat.Location = new Point(38, 901);
            BtnDangXuat.Name = "BtnDangXuat";
            BtnDangXuat.Size = new Size(229, 67);
            BtnDangXuat.TabIndex = 9;
            BtnDangXuat.Text = "🚪 Đăng xuất";
            BtnDangXuat.UseVisualStyleBackColor = false;
            // 
            // BtnKho
            // 
            BtnKho.BackColor = Color.FromArgb(70, 130, 180);
            BtnKho.FlatAppearance.BorderSize = 0;
            BtnKho.FlatStyle = FlatStyle.Flat;
            BtnKho.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnKho.ForeColor = Color.White;
            BtnKho.Location = new Point(38, 620);
            BtnKho.Name = "BtnKho";
            BtnKho.Size = new Size(229, 67);
            BtnKho.TabIndex = 8;
            BtnKho.Text = "📂 Kho";
            BtnKho.UseVisualStyleBackColor = false;
            // 
            // BtnCaLamViec
            // 
            BtnCaLamViec.BackColor = Color.FromArgb(70, 130, 180);
            BtnCaLamViec.FlatAppearance.BorderSize = 0;
            BtnCaLamViec.FlatStyle = FlatStyle.Flat;
            BtnCaLamViec.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnCaLamViec.ForeColor = Color.White;
            BtnCaLamViec.Location = new Point(38, 533);
            BtnCaLamViec.Name = "BtnCaLamViec";
            BtnCaLamViec.Size = new Size(229, 67);
            BtnCaLamViec.TabIndex = 6;
            BtnCaLamViec.Text = "⏰ Ca làm việc";
            BtnCaLamViec.UseVisualStyleBackColor = false;
            // 
            // BtnBaoCao
            // 
            BtnBaoCao.BackColor = Color.FromArgb(70, 130, 180);
            BtnBaoCao.FlatAppearance.BorderSize = 0;
            BtnBaoCao.FlatStyle = FlatStyle.Flat;
            BtnBaoCao.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnBaoCao.ForeColor = Color.White;
            BtnBaoCao.Location = new Point(38, 451);
            BtnBaoCao.Name = "BtnBaoCao";
            BtnBaoCao.Size = new Size(229, 67);
            BtnBaoCao.TabIndex = 5;
            BtnBaoCao.Text = "📊 Báo cáo";
            BtnBaoCao.UseVisualStyleBackColor = false;
            // 
            // BtnNhanVien
            // 
            BtnNhanVien.BackColor = Color.FromArgb(70, 130, 180);
            BtnNhanVien.FlatAppearance.BorderSize = 0;
            BtnNhanVien.FlatStyle = FlatStyle.Flat;
            BtnNhanVien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnNhanVien.ForeColor = Color.White;
            BtnNhanVien.Location = new Point(38, 360);
            BtnNhanVien.Name = "BtnNhanVien";
            BtnNhanVien.Size = new Size(229, 67);
            BtnNhanVien.TabIndex = 4;
            BtnNhanVien.Text = "👥 Nhân viên";
            BtnNhanVien.UseVisualStyleBackColor = false;
            // 
            // BtnDonThuoc
            // 
            BtnDonThuoc.BackColor = Color.FromArgb(70, 130, 180);
            BtnDonThuoc.FlatAppearance.BorderSize = 0;
            BtnDonThuoc.FlatStyle = FlatStyle.Flat;
            BtnDonThuoc.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnDonThuoc.ForeColor = Color.White;
            BtnDonThuoc.Location = new Point(38, 269);
            BtnDonThuoc.Name = "BtnDonThuoc";
            BtnDonThuoc.Size = new Size(229, 67);
            BtnDonThuoc.TabIndex = 3;
            BtnDonThuoc.Text = "📋 Đơn thuốc";
            BtnDonThuoc.UseVisualStyleBackColor = false;
            // 
            // BtnKhachHang
            // 
            BtnKhachHang.BackColor = Color.FromArgb(70, 130, 180);
            BtnKhachHang.FlatAppearance.BorderSize = 0;
            BtnKhachHang.FlatStyle = FlatStyle.Flat;
            BtnKhachHang.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnKhachHang.ForeColor = Color.White;
            BtnKhachHang.Location = new Point(38, 180);
            BtnKhachHang.Name = "BtnKhachHang";
            BtnKhachHang.Size = new Size(229, 67);
            BtnKhachHang.TabIndex = 2;
            BtnKhachHang.Text = "👤 Khách hàng";
            BtnKhachHang.UseVisualStyleBackColor = false;
            // 
            // BtnTrangChu
            // 
            BtnTrangChu.BackColor = Color.FromArgb(70, 130, 180);
            BtnTrangChu.FlatAppearance.BorderSize = 0;
            BtnTrangChu.FlatStyle = FlatStyle.Flat;
            BtnTrangChu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnTrangChu.ForeColor = Color.White;
            BtnTrangChu.Location = new Point(38, 89);
            BtnTrangChu.Name = "BtnTrangChu";
            BtnTrangChu.Size = new Size(229, 67);
            BtnTrangChu.TabIndex = 1;
            BtnTrangChu.Text = "🏠 Trang chủ";
            BtnTrangChu.UseVisualStyleBackColor = false;
            // 
            // demo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutMain);
            Name = "demo";
            Size = new Size(1510, 1000);
            tableLayoutMain.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel PnlHome;
        private TableLayoutPanel tableLayoutMain;
        private Panel panel1;
        private Button BtnDuDoan;
        private Button BtnHoaDon;
        private Label label1;
        private Button BtnDangXuat;
        private Button BtnKho;
        private Button BtnCaLamViec;
        private Button BtnBaoCao;
        private Button BtnNhanVien;
        private Button BtnDonThuoc;
        private Button BtnKhachHang;
        private Button BtnTrangChu;
    }
}
