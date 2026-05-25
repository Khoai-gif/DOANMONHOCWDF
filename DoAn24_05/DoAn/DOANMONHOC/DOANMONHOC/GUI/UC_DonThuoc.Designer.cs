namespace DOANMONHOC.GUI
{
    partial class UC_DonThuoc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_DonThuoc));
            GrpTTT = new GroupBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            BtnNhanDien = new Button();
            BtnIn = new Button();
            BtnThem = new Button();
            BtnXuatExcel = new Button();
            txtTimKiem = new TextBox();
            BtnSua = new Button();
            BtnXoa = new Button();
            panel2 = new Panel();
            label4 = new Label();
            label1 = new Label();
            txtGiaBan = new TextBox();
            txtMaThuoc = new TextBox();
            label10 = new Label();
            label2 = new Label();
            txtTheTich = new TextBox();
            label9 = new Label();
            label11 = new Label();
            txtTenThuoc = new TextBox();
            label6 = new Label();
            txtMaVach = new TextBox();
            cboDonViTinh = new ComboBox();
            txtDoiTuong = new TextBox();
            cboMaLoai = new ComboBox();
            txtCachDung = new TextBox();
            label5 = new Label();
            label7 = new Label();
            label8 = new Label();
            label3 = new Label();
            txtThanhPhan = new TextBox();
            txtHamLuong = new TextBox();
            BtnHuyBo = new Button();
            BtnLuu = new Button();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // GrpTTT
            // 
            GrpTTT.Dock = DockStyle.Fill;
            GrpTTT.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GrpTTT.Location = new Point(3, 102);
            GrpTTT.Name = "GrpTTT";
            GrpTTT.Size = new Size(1504, 685);
            GrpTTT.TabIndex = 33;
            GrpTTT.TabStop = false;
            GrpTTT.Text = "TƯƠNG TÁC THUỐC";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(GrpTTT, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel2, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 17.68617F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 691F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 210F));
            tableLayoutPanel1.Size = new Size(1510, 1000);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Controls.Add(BtnNhanDien);
            panel1.Controls.Add(BtnIn);
            panel1.Controls.Add(BtnThem);
            panel1.Controls.Add(BtnXuatExcel);
            panel1.Controls.Add(txtTimKiem);
            panel1.Controls.Add(BtnSua);
            panel1.Controls.Add(BtnXoa);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1504, 93);
            panel1.TabIndex = 0;
            // 
            // BtnNhanDien
            // 
            BtnNhanDien.Location = new Point(1242, 14);
            BtnNhanDien.Margin = new Padding(3, 4, 3, 4);
            BtnNhanDien.Name = "BtnNhanDien";
            BtnNhanDien.Size = new Size(95, 58);
            BtnNhanDien.TabIndex = 6;
            BtnNhanDien.Text = "Nhận diện";
            BtnNhanDien.UseVisualStyleBackColor = true;
            BtnNhanDien.Click += btnNhanDien_Click_1;
            // 
            // BtnIn
            // 
            BtnIn.Location = new Point(1089, 14);
            BtnIn.Margin = new Padding(3, 4, 3, 4);
            BtnIn.Name = "BtnIn";
            BtnIn.Size = new Size(104, 58);
            BtnIn.TabIndex = 8;
            BtnIn.Text = "🖨️ In đơn";
            BtnIn.UseVisualStyleBackColor = true;
            BtnIn.Click += btnIn_Click_1;
            // 
            // BtnThem
            // 
            BtnThem.Location = new Point(407, 14);
            BtnThem.Name = "BtnThem";
            BtnThem.Size = new Size(111, 58);
            BtnThem.TabIndex = 34;
            BtnThem.Text = "➕ Thêm";
            BtnThem.UseVisualStyleBackColor = true;
            BtnThem.Click += btnThem_Click;
            // 
            // BtnXuatExcel
            // 
            BtnXuatExcel.Location = new Point(914, 14);
            BtnXuatExcel.Margin = new Padding(3, 4, 3, 4);
            BtnXuatExcel.Name = "BtnXuatExcel";
            BtnXuatExcel.Size = new Size(117, 58);
            BtnXuatExcel.TabIndex = 7;
            BtnXuatExcel.Text = "📊 Xuất excel";
            BtnXuatExcel.UseVisualStyleBackColor = true;
            BtnXuatExcel.Click += btnXuatExcel_Click_1;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(35, 23);
            txtTimKiem.Multiline = true;
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(307, 43);
            txtTimKiem.TabIndex = 33;
            txtTimKiem.Text = "🔍Tìm kiếm";
            // 
            // BtnSua
            // 
            BtnSua.Location = new Point(576, 14);
            BtnSua.Name = "BtnSua";
            BtnSua.Size = new Size(109, 58);
            BtnSua.TabIndex = 36;
            BtnSua.Text = "Sửa";
            BtnSua.UseVisualStyleBackColor = true;
            BtnSua.Click += btnSua_Click;
            // 
            // BtnXoa
            // 
            BtnXoa.Location = new Point(736, 14);
            BtnXoa.Name = "BtnXoa";
            BtnXoa.Size = new Size(113, 58);
            BtnXoa.TabIndex = 37;
            BtnXoa.Text = "Xóa";
            BtnXoa.UseVisualStyleBackColor = true;
            BtnXoa.Click += btnXoa_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(txtGiaBan);
            panel2.Controls.Add(txtMaThuoc);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtTheTich);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(txtTenThuoc);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txtMaVach);
            panel2.Controls.Add(cboDonViTinh);
            panel2.Controls.Add(txtDoiTuong);
            panel2.Controls.Add(cboMaLoai);
            panel2.Controls.Add(txtCachDung);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txtThanhPhan);
            panel2.Controls.Add(txtHamLuong);
            panel2.Controls.Add(BtnHuyBo);
            panel2.Controls.Add(BtnLuu);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 793);
            panel2.Name = "panel2";
            panel2.Size = new Size(1504, 204);
            panel2.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(74, 111);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 61;
            label4.Text = "Giá bán ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 13);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 60;
            label1.Text = "Mã thuốc";
            // 
            // txtGiaBan
            // 
            txtGiaBan.Location = new Point(50, 159);
            txtGiaBan.Margin = new Padding(3, 4, 3, 4);
            txtGiaBan.Name = "txtGiaBan";
            txtGiaBan.Size = new Size(114, 27);
            txtGiaBan.TabIndex = 59;
            // 
            // txtMaThuoc
            // 
            txtMaThuoc.Location = new Point(50, 43);
            txtMaThuoc.Margin = new Padding(3, 4, 3, 4);
            txtMaThuoc.Name = "txtMaThuoc";
            txtMaThuoc.Size = new Size(114, 27);
            txtMaThuoc.TabIndex = 58;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(897, 111);
            label10.Name = "label10";
            label10.Size = new Size(64, 20);
            label10.TabIndex = 54;
            label10.Text = "Mã vạch";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(283, 13);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 46;
            label2.Text = "Tên Thuốc";
            // 
            // txtTheTich
            // 
            txtTheTich.Location = new Point(1130, 44);
            txtTheTich.Margin = new Padding(3, 4, 3, 4);
            txtTheTich.Multiline = true;
            txtTheTich.Name = "txtTheTich";
            txtTheTich.Size = new Size(132, 29);
            txtTheTich.TabIndex = 57;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(684, 111);
            label9.Name = "label9";
            label9.Size = new Size(96, 20);
            label9.TabIndex = 53;
            label9.Text = "Đối tượng sd";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(1168, 13);
            label11.Name = "label11";
            label11.Size = new Size(61, 20);
            label11.TabIndex = 56;
            label11.Text = "Thể tích";
            // 
            // txtTenThuoc
            // 
            txtTenThuoc.Location = new Point(248, 43);
            txtTenThuoc.Margin = new Padding(3, 4, 3, 4);
            txtTenThuoc.Multiline = true;
            txtTenThuoc.Name = "txtTenThuoc";
            txtTenThuoc.Size = new Size(151, 53);
            txtTenThuoc.TabIndex = 40;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(897, 13);
            label6.Name = "label6";
            label6.Size = new Size(86, 20);
            label6.TabIndex = 49;
            label6.Text = "Đơn Vị Tính";
            // 
            // txtMaVach
            // 
            txtMaVach.Location = new Point(878, 144);
            txtMaVach.Margin = new Padding(3, 4, 3, 4);
            txtMaVach.Name = "txtMaVach";
            txtMaVach.Size = new Size(114, 27);
            txtMaVach.TabIndex = 45;
            // 
            // cboDonViTinh
            // 
            cboDonViTinh.FormattingEnabled = true;
            cboDonViTinh.Items.AddRange(new object[] { "Viên", "Chai", "Lọ", "Tuýp", "Ống", "Bịch", "Hộp" });
            cboDonViTinh.Location = new Point(878, 43);
            cboDonViTinh.Margin = new Padding(3, 4, 3, 4);
            cboDonViTinh.Name = "cboDonViTinh";
            cboDonViTinh.Size = new Size(138, 28);
            cboDonViTinh.TabIndex = 50;
            // 
            // txtDoiTuong
            // 
            txtDoiTuong.Location = new Point(666, 144);
            txtDoiTuong.Margin = new Padding(3, 4, 3, 4);
            txtDoiTuong.Multiline = true;
            txtDoiTuong.Name = "txtDoiTuong";
            txtDoiTuong.Size = new Size(134, 45);
            txtDoiTuong.TabIndex = 44;
            // 
            // cboMaLoai
            // 
            cboMaLoai.FormattingEnabled = true;
            cboMaLoai.Items.AddRange(new object[] { "N01", "N02", "N03", "N04", "N05", "N06", "N07", "N08", "N09", "N10", "N11", "N12", "N13", "N14", "N15", "N16", "N17", "N18", "N19", "N20" });
            cboMaLoai.Location = new Point(248, 158);
            cboMaLoai.Margin = new Padding(3, 4, 3, 4);
            cboMaLoai.Name = "cboMaLoai";
            cboMaLoai.Size = new Size(151, 28);
            cboMaLoai.TabIndex = 55;
            // 
            // txtCachDung
            // 
            txtCachDung.Location = new Point(457, 144);
            txtCachDung.Margin = new Padding(3, 4, 3, 4);
            txtCachDung.Multiline = true;
            txtCachDung.Name = "txtCachDung";
            txtCachDung.Size = new Size(157, 47);
            txtCachDung.TabIndex = 41;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(684, 13);
            label5.Name = "label5";
            label5.Size = new Size(84, 20);
            label5.TabIndex = 48;
            label5.Text = "Hàm lượng";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(300, 111);
            label7.Name = "label7";
            label7.Size = new Size(59, 20);
            label7.TabIndex = 51;
            label7.Text = "Mã loại";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(493, 111);
            label8.Name = "label8";
            label8.Size = new Size(81, 20);
            label8.TabIndex = 52;
            label8.Text = "Cách Dùng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(493, 13);
            label3.Name = "label3";
            label3.Size = new Size(85, 20);
            label3.TabIndex = 47;
            label3.Text = "Thành Phần";
            // 
            // txtThanhPhan
            // 
            txtThanhPhan.Location = new Point(457, 43);
            txtThanhPhan.Margin = new Padding(3, 4, 3, 4);
            txtThanhPhan.Multiline = true;
            txtThanhPhan.Name = "txtThanhPhan";
            txtThanhPhan.Size = new Size(147, 53);
            txtThanhPhan.TabIndex = 43;
            // 
            // txtHamLuong
            // 
            txtHamLuong.Location = new Point(666, 43);
            txtHamLuong.Margin = new Padding(3, 4, 3, 4);
            txtHamLuong.Name = "txtHamLuong";
            txtHamLuong.Size = new Size(114, 27);
            txtHamLuong.TabIndex = 42;
            // 
            // BtnHuyBo
            // 
            BtnHuyBo.Location = new Point(1216, 128);
            BtnHuyBo.Name = "BtnHuyBo";
            BtnHuyBo.Size = new Size(112, 58);
            BtnHuyBo.TabIndex = 38;
            BtnHuyBo.Text = "Hủy bỏ";
            BtnHuyBo.UseVisualStyleBackColor = true;
            BtnHuyBo.Click += btnHuyBo_Click;
            // 
            // BtnLuu
            // 
            BtnLuu.Location = new Point(1053, 128);
            BtnLuu.Name = "BtnLuu";
            BtnLuu.Size = new Size(110, 58);
            BtnLuu.TabIndex = 35;
            BtnLuu.Text = "Lưu";
            BtnLuu.UseVisualStyleBackColor = true;
            BtnLuu.Click += btnLuu_Click_1;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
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
            // UC_DonThuoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "UC_DonThuoc";
            Size = new Size(1510, 1000);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox GrpTTT;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Button BtnNhanDien;
        private Button BtnIn;
        private Button BtnThem;
        private Button BtnXuatExcel;
        private TextBox txtTimKiem;
        private Button BtnSua;
        private Button BtnXoa;
        private Panel panel2;
        private Label label4;
        private Label label1;
        private TextBox txtGiaBan;
        private TextBox txtMaThuoc;
        private Label label10;
        private Label label2;
        private TextBox txtTheTich;
        private Label label9;
        private Label label11;
        private TextBox txtTenThuoc;
        private Label label6;
        private TextBox txtMaVach;
        private ComboBox cboDonViTinh;
        private TextBox txtDoiTuong;
        private ComboBox cboMaLoai;
        private TextBox txtCachDung;
        private Label label5;
        private Label label7;
        private Label label8;
        private Label label3;
        private TextBox txtThanhPhan;
        private TextBox txtHamLuong;
        private Button BtnHuyBo;
        private Button BtnLuu;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}
