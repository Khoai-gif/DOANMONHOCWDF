namespace DOANMONHOC.GUI
{
    partial class UC_BaoCao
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
            tableLayoutPanel1 = new TableLayoutPanel();
            dgvBaoCao = new DataGridView();
            panel1 = new Panel();
            txtTimKiem = new TextBox();
            btnXoa = new Button();
            btnCapNhat = new Button();
            btnThem = new Button();
            btnXuatExcel = new Button();
            panel2 = new Panel();
            txtMaBC = new TextBox();
            label9 = new Label();
            txtSLKhach = new TextBox();
            label8 = new Label();
            txtSLThuoc = new TextBox();
            label7 = new Label();
            txtDoanhThu = new TextBox();
            label1 = new Label();
            txtNguoiTao = new TextBox();
            dtpNgayBaoCao = new DateTimePicker();
            cboLoaiBC = new ComboBox();
            txtNoiDung = new TextBox();
            label4 = new Label();
            btnHuyBo = new Button();
            btnLuu = new Button();
            txtTenBC = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(dgvBaoCao, 0, 1);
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
            tableLayoutPanel1.TabIndex = 0;
            // 
            // dgvBaoCao
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBaoCao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBaoCao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBaoCao.Dock = DockStyle.Fill;
            dgvBaoCao.Location = new Point(3, 126);
            dgvBaoCao.Name = "dgvBaoCao";
            dgvBaoCao.RowHeadersWidth = 51;
            dgvBaoCao.Size = new Size(1504, 558);
            dgvBaoCao.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtTimKiem);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnCapNhat);
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(btnXuatExcel);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1504, 117);
            panel1.TabIndex = 0;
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
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(782, 18);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(180, 83);
            btnCapNhat.TabIndex = 15;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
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
            // panel2
            // 
            panel2.Controls.Add(txtMaBC);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(txtSLKhach);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(txtSLThuoc);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(txtDoanhThu);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(txtNguoiTao);
            panel2.Controls.Add(dtpNgayBaoCao);
            panel2.Controls.Add(cboLoaiBC);
            panel2.Controls.Add(txtNoiDung);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(btnHuyBo);
            panel2.Controls.Add(btnLuu);
            panel2.Controls.Add(txtTenBC);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 690);
            panel2.Name = "panel2";
            panel2.Size = new Size(1504, 307);
            panel2.TabIndex = 3;
            // 
            // txtMaBC
            // 
            txtMaBC.Location = new Point(339, 138);
            txtMaBC.Multiline = true;
            txtMaBC.Name = "txtMaBC";
            txtMaBC.Size = new Size(255, 32);
            txtMaBC.TabIndex = 70;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.Location = new Point(138, 138);
            label9.Name = "label9";
            label9.Size = new Size(128, 28);
            label9.TabIndex = 69;
            label9.Text = "Mã báo cáo ";
            // 
            // txtSLKhach
            // 
            txtSLKhach.Location = new Point(991, 186);
            txtSLKhach.Multiline = true;
            txtSLKhach.Name = "txtSLKhach";
            txtSLKhach.Size = new Size(250, 29);
            txtSLKhach.TabIndex = 68;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.Location = new Point(754, 187);
            label8.Name = "label8";
            label8.Size = new Size(159, 28);
            label8.TabIndex = 67;
            label8.Text = "Số lượng khách";
            // 
            // txtSLThuoc
            // 
            txtSLThuoc.Location = new Point(991, 137);
            txtSLThuoc.Multiline = true;
            txtSLThuoc.Name = "txtSLThuoc";
            txtSLThuoc.Size = new Size(250, 29);
            txtSLThuoc.TabIndex = 66;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(756, 142);
            label7.Name = "label7";
            label7.Size = new Size(157, 28);
            label7.TabIndex = 65;
            label7.Text = "Số lượng thuốc";
            // 
            // txtDoanhThu
            // 
            txtDoanhThu.Location = new Point(339, 241);
            txtDoanhThu.Multiline = true;
            txtDoanhThu.Name = "txtDoanhThu";
            txtDoanhThu.Size = new Size(255, 29);
            txtDoanhThu.TabIndex = 64;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(121, 237);
            label1.Name = "label1";
            label1.Size = new Size(195, 28);
            label1.TabIndex = 63;
            label1.Text = "Doanh thu dự kiến ";
            // 
            // txtNguoiTao
            // 
            txtNguoiTao.Location = new Point(339, 191);
            txtNguoiTao.Multiline = true;
            txtNguoiTao.Name = "txtNguoiTao";
            txtNguoiTao.Size = new Size(255, 27);
            txtNguoiTao.TabIndex = 62;
            // 
            // dtpNgayBaoCao
            // 
            dtpNgayBaoCao.Font = new Font("Segoe UI", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            dtpNgayBaoCao.Format = DateTimePickerFormat.Short;
            dtpNgayBaoCao.Location = new Point(991, 42);
            dtpNgayBaoCao.Name = "dtpNgayBaoCao";
            dtpNgayBaoCao.Size = new Size(250, 30);
            dtpNgayBaoCao.TabIndex = 61;
            // 
            // cboLoaiBC
            // 
            cboLoaiBC.FormattingEnabled = true;
            cboLoaiBC.Items.AddRange(new object[] { "Doanh thu", "Tồn kho ", "Dịch vụ", "Đã hoàn thành" });
            cboLoaiBC.Location = new Point(339, 42);
            cboLoaiBC.Name = "cboLoaiBC";
            cboLoaiBC.Size = new Size(255, 28);
            cboLoaiBC.TabIndex = 59;
            cboLoaiBC.Text = "Loại";
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(991, 86);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(250, 29);
            txtNoiDung.TabIndex = 60;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(736, 93);
            label4.Name = "label4";
            label4.Size = new Size(177, 28);
            label4.TabIndex = 58;
            label4.Text = "Nội dung tóm tắt";
            // 
            // btnHuyBo
            // 
            btnHuyBo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHuyBo.Location = new Point(1224, 241);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(139, 40);
            btnHuyBo.TabIndex = 57;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLuu.Location = new Point(991, 241);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(146, 40);
            btnLuu.TabIndex = 56;
            btnLuu.Text = "Lưu thông tin";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // txtTenBC
            // 
            txtTenBC.Location = new Point(339, 88);
            txtTenBC.Name = "txtTenBC";
            txtTenBC.Size = new Size(255, 27);
            txtTenBC.TabIndex = 55;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(141, 187);
            label6.Name = "label6";
            label6.Size = new Size(109, 28);
            label6.TabIndex = 54;
            label6.Text = "Người tạo";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(771, 42);
            label5.Name = "label5";
            label5.Size = new Size(142, 28);
            label5.TabIndex = 53;
            label5.Text = "Ngày báo cáo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(141, 87);
            label3.Name = "label3";
            label3.Size = new Size(125, 28);
            label3.TabIndex = 52;
            label3.Text = "Tên báo cáo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(141, 42);
            label2.Name = "label2";
            label2.Size = new Size(131, 28);
            label2.TabIndex = 51;
            label2.Text = "Loại báo cáo";
            // 
            // UC_BaoCao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(tableLayoutPanel1);
            Name = "UC_BaoCao";
            Size = new Size(1510, 1000);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private TextBox txtTimKiem;
        private DataGridView dgvBaoCao;
        private Panel panel2;
        private TextBox txtMaBC;
        private Label label9;
        private TextBox txtSLKhach;
        private Label label8;
        private TextBox txtSLThuoc;
        private Label label7;
        private TextBox txtDoanhThu;
        private Label label1;
        private TextBox txtNguoiTao;
        private DateTimePicker dtpNgayBaoCao;
        private ComboBox cboLoaiBC;
        private TextBox txtNoiDung;
        private Label label4;
        private Button btnHuyBo;
        private Button btnLuu;
        private TextBox txtTenBC;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label label2;
        private Button btnXoa;
        private Button btnCapNhat;
        private Button btnThem;
        private Button btnXuatExcel;
    }
}
