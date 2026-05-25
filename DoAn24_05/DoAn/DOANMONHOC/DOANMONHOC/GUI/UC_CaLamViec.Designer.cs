namespace DOANMONHOC.GUI
{
    partial class UC_CaLamViec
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            txtTimKiem = new TextBox();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            btnXuatExcel = new Button();
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            DvgCaLamViec = new DataGridView();
            panel2 = new Panel();
            txtGioKT = new TextBox();
            label16 = new Label();
            txtGioBD = new TextBox();
            label15 = new Label();
            label14 = new Label();
            txtSoNhanVien = new TextBox();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label1 = new Label();
            btnHuyBo = new Button();
            btnLuu = new Button();
            dtpNgayApDung = new DateTimePicker();
            cboDinhKy = new ComboBox();
            cboLoaiCa = new ComboBox();
            txtTanSuat = new TextBox();
            txtTrangThai = new TextBox();
            txtTenCa = new TextBox();
            txtMaCa = new TextBox();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DvgCaLamViec).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(38, 29);
            txtTimKiem.Multiline = true;
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(304, 53);
            txtTimKiem.TabIndex = 12;
            txtTimKiem.Text = "🔍Tìm kiếm";
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(1021, 18);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(189, 83);
            btnXoa.TabIndex = 17;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(782, 18);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(180, 83);
            btnSua.TabIndex = 15;
            btnSua.Text = "Cập nhật";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(507, 18);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(195, 83);
            btnThem.TabIndex = 14;
            btnThem.Text = "➕ Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Location = new Point(1282, 18);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(183, 83);
            btnXuatExcel.TabIndex = 16;
            btnXuatExcel.Text = "📊 Xuất excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtTimKiem);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(btnXuatExcel);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1504, 117);
            panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(DvgCaLamViec, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel2, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 17.9020977F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 82.0979F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 312F));
            tableLayoutPanel1.Size = new Size(1510, 1000);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // DvgCaLamViec
            // 
            DvgCaLamViec.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            DvgCaLamViec.DefaultCellStyle = dataGridViewCellStyle1;
            DvgCaLamViec.Dock = DockStyle.Fill;
            DvgCaLamViec.Location = new Point(3, 126);
            DvgCaLamViec.Name = "DvgCaLamViec";
            DvgCaLamViec.RowHeadersWidth = 51;
            DvgCaLamViec.Size = new Size(1504, 558);
            DvgCaLamViec.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtGioKT);
            panel2.Controls.Add(label16);
            panel2.Controls.Add(txtGioBD);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(txtSoNhanVien);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(btnHuyBo);
            panel2.Controls.Add(btnLuu);
            panel2.Controls.Add(dtpNgayApDung);
            panel2.Controls.Add(cboDinhKy);
            panel2.Controls.Add(cboLoaiCa);
            panel2.Controls.Add(txtTanSuat);
            panel2.Controls.Add(txtTrangThai);
            panel2.Controls.Add(txtTenCa);
            panel2.Controls.Add(txtMaCa);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 690);
            panel2.Name = "panel2";
            panel2.Size = new Size(1504, 307);
            panel2.TabIndex = 3;
            // 
            // txtGioKT
            // 
            txtGioKT.Location = new Point(1203, 172);
            txtGioKT.Margin = new Padding(3, 4, 3, 4);
            txtGioKT.Name = "txtGioKT";
            txtGioKT.Size = new Size(204, 27);
            txtGioKT.TabIndex = 45;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label16.Location = new Point(1037, 170);
            label16.Name = "label16";
            label16.Size = new Size(129, 28);
            label16.TabIndex = 44;
            label16.Text = "Giờ kết thúc";
            // 
            // txtGioBD
            // 
            txtGioBD.Location = new Point(693, 184);
            txtGioBD.Margin = new Padding(3, 4, 3, 4);
            txtGioBD.Multiline = true;
            txtGioBD.Name = "txtGioBD";
            txtGioBD.Size = new Size(214, 38);
            txtGioBD.TabIndex = 43;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label15.Location = new Point(516, 194);
            label15.Name = "label15";
            label15.Size = new Size(130, 28);
            label15.TabIndex = 42;
            label15.Text = "Giờ bắt đầu ";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label14.Location = new Point(59, 258);
            label14.Name = "label14";
            label14.Size = new Size(148, 28);
            label14.TabIndex = 41;
            label14.Text = "Ngày Áp dụng";
            // 
            // txtSoNhanVien
            // 
            txtSoNhanVien.Location = new Point(220, 194);
            txtSoNhanVien.Margin = new Padding(3, 4, 3, 4);
            txtSoNhanVien.Multiline = true;
            txtSoNhanVien.Name = "txtSoNhanVien";
            txtSoNhanVien.Size = new Size(205, 38);
            txtSoNhanVien.TabIndex = 40;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label13.Location = new Point(59, 194);
            label13.Name = "label13";
            label13.Size = new Size(134, 28);
            label13.TabIndex = 39;
            label13.Text = "Số nhân viên";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label12.Location = new Point(520, 123);
            label12.Name = "label12";
            label12.Size = new Size(99, 28);
            label12.TabIndex = 38;
            label12.Text = "Tần suất ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label11.Location = new Point(92, 123);
            label11.Name = "label11";
            label11.Size = new Size(72, 28);
            label11.TabIndex = 37;
            label11.Text = "Tên ca";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label10.Location = new Point(520, 59);
            label10.Name = "label10";
            label10.Size = new Size(108, 28);
            label10.TabIndex = 36;
            label10.Text = "Trạng thái";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.Location = new Point(1047, 39);
            label9.Name = "label9";
            label9.Size = new Size(78, 28);
            label9.TabIndex = 35;
            label9.Text = "Loại ca";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.Location = new Point(1050, 99);
            label8.Name = "label8";
            label8.Size = new Size(91, 28);
            label8.TabIndex = 34;
            label8.Text = "Định kỳ ";
            label8.Click += label8_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(92, 59);
            label1.Name = "label1";
            label1.Size = new Size(69, 28);
            label1.TabIndex = 33;
            label1.Text = "Mã ca";
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(1047, 233);
            btnHuyBo.Margin = new Padding(3, 4, 3, 4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(106, 53);
            btnHuyBo.TabIndex = 32;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(1222, 233);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 53);
            btnLuu.TabIndex = 31;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // dtpNgayApDung
            // 
            dtpNgayApDung.Format = DateTimePickerFormat.Short;
            dtpNgayApDung.Location = new Point(220, 260);
            dtpNgayApDung.Margin = new Padding(3, 4, 3, 4);
            dtpNgayApDung.Name = "dtpNgayApDung";
            dtpNgayApDung.Size = new Size(205, 27);
            dtpNgayApDung.TabIndex = 30;
            // 
            // cboDinhKy
            // 
            cboDinhKy.FormattingEnabled = true;
            cboDinhKy.Items.AddRange(new object[] { "Hàng ngày", "Hàng tuần", "Hàng tháng" });
            cboDinhKy.Location = new Point(1203, 103);
            cboDinhKy.Margin = new Padding(3, 4, 3, 4);
            cboDinhKy.Name = "cboDinhKy";
            cboDinhKy.Size = new Size(204, 28);
            cboDinhKy.TabIndex = 29;
            // 
            // cboLoaiCa
            // 
            cboLoaiCa.FormattingEnabled = true;
            cboLoaiCa.Items.AddRange(new object[] { "Ca cố định", "Ca xoay vòng ", "Tăng ca " });
            cboLoaiCa.Location = new Point(1203, 39);
            cboLoaiCa.Margin = new Padding(3, 4, 3, 4);
            cboLoaiCa.Name = "cboLoaiCa";
            cboLoaiCa.Size = new Size(204, 28);
            cboLoaiCa.TabIndex = 28;
            // 
            // txtTanSuat
            // 
            txtTanSuat.Location = new Point(693, 118);
            txtTanSuat.Margin = new Padding(3, 4, 3, 4);
            txtTanSuat.Multiline = true;
            txtTanSuat.Name = "txtTanSuat";
            txtTanSuat.Size = new Size(214, 38);
            txtTanSuat.TabIndex = 27;
            // 
            // txtTrangThai
            // 
            txtTrangThai.Location = new Point(693, 40);
            txtTrangThai.Margin = new Padding(3, 4, 3, 4);
            txtTrangThai.Multiline = true;
            txtTrangThai.Name = "txtTrangThai";
            txtTrangThai.Size = new Size(214, 38);
            txtTrangThai.TabIndex = 26;
            // 
            // txtTenCa
            // 
            txtTenCa.Location = new Point(220, 118);
            txtTenCa.Margin = new Padding(3, 4, 3, 4);
            txtTenCa.Multiline = true;
            txtTenCa.Name = "txtTenCa";
            txtTenCa.Size = new Size(205, 38);
            txtTenCa.TabIndex = 25;
            // 
            // txtMaCa
            // 
            txtMaCa.Location = new Point(220, 49);
            txtMaCa.Margin = new Padding(3, 4, 3, 4);
            txtMaCa.Multiline = true;
            txtMaCa.Name = "txtMaCa";
            txtMaCa.Size = new Size(205, 38);
            txtMaCa.TabIndex = 24;
            // 
            // UC_CaLamViec
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "UC_CaLamViec";
            Size = new Size(1510, 1000);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DvgCaLamViec).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private TextBox txtTimKiem;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button btnXuatExcel;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView DvgCaLamViec;
        private Panel panel2;
        private TextBox txtGioKT;
        private Label label16;
        private TextBox txtGioBD;
        private Label label15;
        private Label label14;
        private TextBox txtSoNhanVien;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label1;
        private Button btnHuyBo;
        private Button btnLuu;
        private DateTimePicker dtpNgayApDung;
        private ComboBox cboDinhKy;
        private ComboBox cboLoaiCa;
        private TextBox txtTanSuat;
        private TextBox txtTrangThai;
        private TextBox txtTenCa;
        private TextBox txtMaCa;
    }
}
