namespace DOANMONHOC
{
    partial class UC_KhachHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_KhachHang));
            btnIn = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnXuatExcel = new Button();
            btnThem = new Button();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            txtTimKiem = new TextBox();
            groupBox1 = new GroupBox();
            DvgKhachHang = new DataGridView();
            printPreviewDialog1 = new PrintPreviewDialog();
            uiPanel1 = new Sunny.UI.UIPanel();
            groupBox2 = new GroupBox();
            btnLuu = new Button();
            txtMaKH = new TextBox();
            label7 = new Label();
            txtDiUng = new TextBox();
            label1 = new Label();
            btnHuy = new Button();
            txtGhiChu = new TextBox();
            txtDiaChi = new TextBox();
            txtTenKH = new TextBox();
            txtSDT = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DvgKhachHang).BeginInit();
            uiPanel1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // btnIn
            // 
            btnIn.Location = new Point(1344, 13);
            btnIn.Name = "btnIn";
            btnIn.Size = new Size(107, 72);
            btnIn.TabIndex = 13;
            btnIn.Text = "In hóa đơn";
            btnIn.UseVisualStyleBackColor = true;
            btnIn.Click += btnIn_Click_1;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(938, 13);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(105, 72);
            btnXoa.TabIndex = 12;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(733, 13);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(105, 72);
            btnSua.TabIndex = 8;
            btnSua.Text = "Cập nhật";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Location = new Point(1132, 13);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(108, 72);
            btnXuatExcel.TabIndex = 9;
            btnXuatExcel.Text = "📊 Xuất excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(528, 13);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 72);
            btnThem.TabIndex = 7;
            btnThem.Text = "➕ Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage_1;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(16, 34);
            txtTimKiem.Multiline = true;
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(263, 43);
            txtTimKiem.TabIndex = 6;
            txtTimKiem.Text = "🔍Tìm kiếm";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(DvgKhachHang);
            groupBox1.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(13, 139);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1485, 550);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "DANH SÁCH KHÁCH HÀNG";
            // 
            // DvgKhachHang
            // 
            DvgKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DvgKhachHang.Dock = DockStyle.Fill;
            DvgKhachHang.Location = new Point(3, 30);
            DvgKhachHang.Name = "DvgKhachHang";
            DvgKhachHang.RowHeadersWidth = 51;
            DvgKhachHang.Size = new Size(1479, 517);
            DvgKhachHang.TabIndex = 0;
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
            // uiPanel1
            // 
            uiPanel1.Controls.Add(btnIn);
            uiPanel1.Controls.Add(btnXoa);
            uiPanel1.Controls.Add(btnSua);
            uiPanel1.Controls.Add(btnXuatExcel);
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
            uiPanel1.TabIndex = 8;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnLuu);
            groupBox2.Controls.Add(txtMaKH);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtDiUng);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(btnHuy);
            groupBox2.Controls.Add(txtGhiChu);
            groupBox2.Controls.Add(txtDiaChi);
            groupBox2.Controls.Add(txtTenKH);
            groupBox2.Controls.Add(txtSDT);
            groupBox2.Controls.Add(dtpNgaySinh);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(0, 695);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1510, 305);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(1250, 246);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(101, 35);
            btnLuu.TabIndex = 26;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // txtMaKH
            // 
            txtMaKH.Location = new Point(243, 50);
            txtMaKH.Multiline = true;
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(253, 38);
            txtMaKH.TabIndex = 31;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Enabled = false;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(60, 60);
            label7.Name = "label7";
            label7.Size = new Size(162, 28);
            label7.TabIndex = 30;
            label7.Text = "Mã Khách Hàng";
            // 
            // txtDiUng
            // 
            txtDiUng.Location = new Point(666, 114);
            txtDiUng.Multiline = true;
            txtDiUng.Name = "txtDiUng";
            txtDiUng.Size = new Size(202, 36);
            txtDiUng.TabIndex = 29;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(564, 134);
            label1.Name = "label1";
            label1.Size = new Size(76, 28);
            label1.TabIndex = 28;
            label1.Text = "Dị ứng";
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHuy.Location = new Point(1033, 243);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(140, 40);
            btnHuy.TabIndex = 27;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(1062, 50);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(367, 171);
            txtGhiChu.TabIndex = 25;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(666, 197);
            txtDiaChi.Multiline = true;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(274, 34);
            txtDiaChi.TabIndex = 24;
            // 
            // txtTenKH
            // 
            txtTenKH.Location = new Point(243, 126);
            txtTenKH.Multiline = true;
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(253, 36);
            txtTenKH.TabIndex = 23;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(664, 50);
            txtSDT.Multiline = true;
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(204, 38);
            txtSDT.TabIndex = 22;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgaySinh.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(243, 201);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(253, 30);
            dtpNgaySinh.TabIndex = 21;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(115, 203);
            label6.Name = "label6";
            label6.Size = new Size(107, 28);
            label6.TabIndex = 20;
            label6.Text = "Ngày sinh";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(591, 60);
            label5.Name = "label5";
            label5.Size = new Size(49, 28);
            label5.TabIndex = 19;
            label5.Text = "SDT";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(972, 60);
            label4.Name = "label4";
            label4.Size = new Size(84, 28);
            label4.TabIndex = 18;
            label4.Text = "Ghi chú";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(564, 203);
            label3.Name = "label3";
            label3.Size = new Size(78, 28);
            label3.TabIndex = 17;
            label3.Text = "Địa chỉ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(146, 134);
            label2.Name = "label2";
            label2.Size = new Size(76, 28);
            label2.TabIndex = 16;
            label2.Text = "Họ tên";
            // 
            // UC_KhachHang
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(uiPanel1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "UC_KhachHang";
            Size = new Size(1510, 1000);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DvgKhachHang).EndInit();
            uiPanel1.ResumeLayout(false);
            uiPanel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnIn;
        private Button btnXoa;
        private Button btnSua;
        private Button btnXuatExcel;
        private Button btnThem;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private TextBox txtTimKiem;
        private GroupBox groupBox1;
        private DataGridView DvgKhachHang;
        private PrintPreviewDialog printPreviewDialog1;
        private Sunny.UI.UIPanel uiPanel1;
        private GroupBox groupBox2;
        private Button btnLuu;
        private TextBox txtMaKH;
        private Label label7;
        private TextBox txtDiUng;
        private Label label1;
        private Button btnHuy;
        private TextBox txtGhiChu;
        private TextBox txtDiaChi;
        private TextBox txtTenKH;
        private TextBox txtSDT;
        private DateTimePicker dtpNgaySinh;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
    }
}
