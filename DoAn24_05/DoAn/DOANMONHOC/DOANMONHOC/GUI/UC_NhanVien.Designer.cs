using System.Drawing.Printing;

namespace DOANMONHOC.GUI
{
    partial class UC_NhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_NhanVien));
            btnHuy = new Button();
            btnLuu = new Button();
            txtDiaChi = new TextBox();
            txtTenNV = new TextBox();
            txtMaNV = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            DvgNhanVien = new DataGridView();
            uiPanel1 = new Sunny.UI.UIPanel();
            btnIn = new Button();
            btnXoa = new Button();
            cboLocChucVu = new ComboBox();
            btnSua = new Button();
            button9 = new Button();
            btnThem = new Button();
            txtTimKiem = new TextBox();
            groupBox2 = new GroupBox();
            txtEmail = new TextBox();
            label12 = new Label();
            txtSDT = new TextBox();
            label11 = new Label();
            cboTinhTrang = new ComboBox();
            label1 = new Label();
            txtChucVu = new TextBox();
            groupBox3 = new GroupBox();
            label10 = new Label();
            txtMatKhau = new TextBox();
            txtTenDangNhap = new TextBox();
            label9 = new Label();
            txtLuong = new TextBox();
            label8 = new Label();
            label7 = new Label();
            dtpNgayVaoLam = new DateTimePicker();
            label4 = new Label();
            printPreviewDialog1 = new PrintPreviewDialog();
            printDocument1 = new PrintDocument();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DvgNhanVien).BeginInit();
            uiPanel1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHuy.Location = new Point(1097, 219);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(139, 40);
            btnHuy.TabIndex = 11;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLuu.Location = new Point(910, 220);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(146, 40);
            btnLuu.TabIndex = 10;
            btnLuu.Text = "Lưu thông tin";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(172, 79);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(315, 34);
            txtDiaChi.TabIndex = 8;
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(172, 32);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(253, 34);
            txtTenNV.TabIndex = 7;
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(765, 39);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(204, 34);
            txtMaNV.TabIndex = 6;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgaySinh.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(203, 124);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(143, 30);
            dtpNgaySinh.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(91, 130);
            label6.Name = "label6";
            label6.Size = new Size(89, 23);
            label6.TabIndex = 4;
            label6.Text = "Ngày sinh";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(685, 43);
            label5.Name = "label5";
            label5.Size = new Size(64, 23);
            label5.TabIndex = 3;
            label5.Text = "Mã NV";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(91, 90);
            label3.Name = "label3";
            label3.Size = new Size(65, 23);
            label3.TabIndex = 1;
            label3.Text = "Địa chỉ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(91, 43);
            label2.Name = "label2";
            label2.Size = new Size(64, 23);
            label2.TabIndex = 0;
            label2.Text = "Họ tên";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(DvgNhanVien);
            groupBox1.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(13, 139);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1485, 550);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "DANH SÁCH NHÂN VIÊN";
            // 
            // DvgNhanVien
            // 
            DvgNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DvgNhanVien.Dock = DockStyle.Fill;
            DvgNhanVien.Location = new Point(3, 30);
            DvgNhanVien.Name = "DvgNhanVien";
            DvgNhanVien.RowHeadersWidth = 51;
            DvgNhanVien.Size = new Size(1479, 517);
            DvgNhanVien.TabIndex = 0;
            // 
            // uiPanel1
            // 
            uiPanel1.Controls.Add(btnIn);
            uiPanel1.Controls.Add(btnXoa);
            uiPanel1.Controls.Add(cboLocChucVu);
            uiPanel1.Controls.Add(btnSua);
            uiPanel1.Controls.Add(button9);
            uiPanel1.Controls.Add(btnThem);
            uiPanel1.Controls.Add(txtTimKiem);
            uiPanel1.Dock = DockStyle.Top;
            uiPanel1.FillColor = Color.White;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(0, 0);
            uiPanel1.Margin = new Padding(5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 45;
            uiPanel1.RectColor = Color.Black;
            uiPanel1.Size = new Size(1510, 104);
            uiPanel1.TabIndex = 5;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnIn
            // 
            btnIn.Location = new Point(817, 3);
            btnIn.Name = "btnIn";
            btnIn.Size = new Size(79, 72);
            btnIn.TabIndex = 13;
            btnIn.Text = "In hóa đơn";
            btnIn.UseVisualStyleBackColor = true;
            
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(618, 3);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 72);
            btnXoa.TabIndex = 12;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // cboLocChucVu
            // 
            cboLocChucVu.FormattingEnabled = true;
            cboLocChucVu.Items.AddRange(new object[] { "Dược sĩ", "Quản lý", "Nhân viên kho", "Bảo vệ ", "Tất cả" });
            cboLocChucVu.Location = new Point(246, 3);
            cboLocChucVu.Name = "cboLocChucVu";
            cboLocChucVu.Size = new Size(151, 33);
            cboLocChucVu.TabIndex = 11;
            cboLocChucVu.Text = "Lọc theo chức vụ";
            // 
            // btnSua
            // 
            btnSua.Location = new Point(511, 3);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 72);
            btnSua.TabIndex = 8;
            btnSua.Text = "Cập nhật";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // button9
            // 
            button9.Location = new Point(720, 3);
            button9.Name = "button9";
            button9.Size = new Size(81, 72);
            button9.TabIndex = 9;
            button9.Text = "📊 Xuất excel";
            button9.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(407, 3);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(80, 72);
            btnThem.TabIndex = 7;
            btnThem.Text = "➕ Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(11, 20);
            txtTimKiem.Multiline = true;
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(212, 43);
            txtTimKiem.TabIndex = 6;
            txtTimKiem.Text = "🔍Tìm kiếm";
            // 
            // groupBox2
            // 
            groupBox2.AutoSize = true;
            groupBox2.Controls.Add(txtEmail);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(txtSDT);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(cboTinhTrang);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtChucVu);
            groupBox2.Controls.Add(groupBox3);
            groupBox2.Controls.Add(txtLuong);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(dtpNgayVaoLam);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(btnHuy);
            groupBox2.Controls.Add(btnLuu);
            groupBox2.Controls.Add(txtDiaChi);
            groupBox2.Controls.Add(txtTenNV);
            groupBox2.Controls.Add(txtMaNV);
            groupBox2.Controls.Add(dtpNgaySinh);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(0, 696);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1510, 304);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "THÔNG TIN CHI TIẾT";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(1224, 172);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(178, 34);
            txtEmail.TabIndex = 25;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(1146, 172);
            label12.Name = "label12";
            label12.Size = new Size(54, 23);
            label12.TabIndex = 24;
            label12.Text = "Email";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(1225, 80);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(178, 34);
            txtSDT.TabIndex = 23;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(1162, 87);
            label11.Name = "label11";
            label11.Size = new Size(38, 23);
            label11.TabIndex = 22;
            label11.Text = "Sđt";
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Items.AddRange(new object[] { "Đang làm việc ", "Đã nghĩ việc", "Tạm nghỉ / Nghỉ thai sản", "Thử việc " });
            cboTinhTrang.Location = new Point(817, 83);
            cboTinhTrang.Margin = new Padding(3, 4, 3, 4);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(138, 36);
            cboTinhTrang.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(707, 90);
            label1.Name = "label1";
            label1.Size = new Size(94, 23);
            label1.TabIndex = 20;
            label1.Text = "Tình trạng";
            // 
            // txtChucVu
            // 
            txtChucVu.Location = new Point(1247, 29);
            txtChucVu.Name = "txtChucVu";
            txtChucVu.Size = new Size(204, 34);
            txtChucVu.TabIndex = 19;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(txtMatKhau);
            groupBox3.Controls.Add(txtTenDangNhap);
            groupBox3.Controls.Add(label9);
            groupBox3.Location = new Point(47, 172);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(661, 99);
            groupBox3.TabIndex = 18;
            groupBox3.TabStop = false;
            groupBox3.Text = "Tài khoản hệ thống";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(367, 47);
            label10.Name = "label10";
            label10.Size = new Size(86, 23);
            label10.TabIndex = 21;
            label10.Text = "Mật khẩu";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(459, 39);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '*';
            txtMatKhau.Size = new Size(175, 34);
            txtMatKhau.TabIndex = 20;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(134, 39);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(217, 34);
            txtTenDangNhap.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(0, 47);
            label9.Name = "label9";
            label9.Size = new Size(128, 23);
            label9.TabIndex = 19;
            label9.Text = "Tên đăng nhập";
            // 
            // txtLuong
            // 
            txtLuong.Location = new Point(1225, 128);
            txtLuong.Name = "txtLuong";
            txtLuong.Size = new Size(178, 34);
            txtLuong.TabIndex = 16;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(1097, 135);
            label8.Name = "label8";
            label8.Size = new Size(121, 23);
            label8.TabIndex = 15;
            label8.Text = "Lương cơ bản";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(626, 130);
            label7.Name = "label7";
            label7.Size = new Size(123, 23);
            label7.TabIndex = 14;
            label7.Text = "Ngày làm việc";
            // 
            // dtpNgayVaoLam
            // 
            dtpNgayVaoLam.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgayVaoLam.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgayVaoLam.Format = DateTimePickerFormat.Short;
            dtpNgayVaoLam.Location = new Point(765, 123);
            dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            dtpNgayVaoLam.Size = new Size(143, 30);
            dtpNgayVaoLam.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(1162, 40);
            label4.Name = "label4";
            label4.Size = new Size(74, 23);
            label4.TabIndex = 12;
            label4.Text = "Chức vụ";
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += PrintDocument1_PrintPage;
            // 
            // UC_NhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(groupBox1);
            Controls.Add(uiPanel1);
            Controls.Add(groupBox2);
            Name = "UC_NhanVien";
            Size = new Size(1510, 1000);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DvgNhanVien).EndInit();
            uiPanel1.ResumeLayout(false);
            uiPanel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

      



        #endregion

        private Button btnHuy;
        private Button btnLuu;
        private TextBox txtDiaChi;
        private TextBox txtTenNV;
        private TextBox txtMaNV;
        private DateTimePicker dtpNgaySinh;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label label2;
        private GroupBox groupBox1;
        private DataGridView DvgNhanVien;
        private Sunny.UI.UIPanel uiPanel1;
        private GroupBox groupBox2;
        private TextBox txtLuong;
        private Label label8;
        private Label label7;
        private DateTimePicker dtpNgayVaoLam;
        private Label label4;
        private GroupBox groupBox3;
        private Label label10;
        private TextBox txtMatKhau;
        private TextBox txtTenDangNhap;
        private Label label9;
        private Button button9;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtTimKiem;
        private ComboBox cboLocChucVu;
        private Label label1;
        private TextBox txtChucVu;
        private ComboBox cboTinhTrang;
        private Button btnXoa;
        private TextBox txtSDT;
        private Label label11;
        private TextBox txtEmail;
        private Label label12;
        private Button btnIn;
        private PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}
