namespace DOANMONHOC.GUI
{
    partial class frmTroLyAI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTroLyAI));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            groupBox3 = new GroupBox();
            lblKetQua = new Label();
            lblTenThuoc = new Label();
            panel2 = new Panel();
            groupBox4 = new GroupBox();
            btnDuDoan = new Button();
            cboMaThuoc = new ComboBox();
            panel3 = new Panel();
            groupBox8 = new GroupBox();
            lblStatThangTruoc = new Label();
            groupBox6 = new GroupBox();
            lblStatDuDoan = new Label();
            groupBox7 = new GroupBox();
            lblStatTrungBinh = new Label();
            groupBox9 = new GroupBox();
            lblStatDinhCao = new Label();
            tabPage2 = new TabPage();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel4 = new Panel();
            groupBox2 = new GroupBox();
            lblDinhCao = new Label();
            lblTrungBinh = new Label();
            lblTongBan = new Label();
            btnTaiLichSu = new Button();
            cboLichSuThuoc = new ComboBox();
            panel5 = new Panel();
            lblHuongDanDuLieu = new Label();
            dgvLichSu = new DataGridView();
            tabPage3 = new TabPage();
            tableLayoutPanel3 = new TableLayoutPanel();
            panel6 = new Panel();
            pnlChart = new Panel();
            panel7 = new Panel();
            groupBox5 = new GroupBox();
            lblToaDoBieuDo = new Label();
            lblChartTitle = new Label();
            btnVeBieuDo = new Button();
            cboBieuDoThuoc = new ComboBox();
            groupBox1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            groupBox3.SuspendLayout();
            panel2.SuspendLayout();
            groupBox4.SuspendLayout();
            panel3.SuspendLayout();
            groupBox8.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox9.SuspendLayout();
            tabPage2.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel4.SuspendLayout();
            groupBox2.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).BeginInit();
            tabPage3.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(192, 255, 255);
            groupBox1.Controls.Add(tabControl1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1006, 824);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabControl1.Location = new Point(3, 23);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1000, 798);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Teal;
            tabPage1.Controls.Add(tableLayoutPanel1);
            tabPage1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage1.ForeColor = Color.Black;
            tabPage1.Location = new Point(4, 37);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(992, 757);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "📊 Dự Đoán AI";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 1);
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Controls.Add(panel3, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 23.2554779F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 59.03425F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 17.7102737F));
            tableLayoutPanel1.Size = new Size(986, 751);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox3);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 177);
            panel1.Name = "panel1";
            panel1.Size = new Size(980, 437);
            panel1.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.White;
            groupBox3.Controls.Add(lblKetQua);
            groupBox3.Controls.Add(lblTenThuoc);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(0, 0);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(980, 437);
            groupBox3.TabIndex = 24;
            groupBox3.TabStop = false;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.BackColor = Color.FromArgb(0, 0, 64);
            lblKetQua.Dock = DockStyle.Top;
            lblKetQua.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKetQua.ForeColor = Color.White;
            lblKetQua.Location = new Point(3, 58);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(665, 30);
            lblKetQua.TabIndex = 3;
            lblKetQua.Text = " Chọn thuốc và nhấn \"Dự Đoán Tháng Tới\" để bắt đầu phân tích...";
            // 
            // lblTenThuoc
            // 
            lblTenThuoc.Dock = DockStyle.Top;
            lblTenThuoc.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTenThuoc.ForeColor = Color.White;
            lblTenThuoc.Location = new Point(3, 35);
            lblTenThuoc.Name = "lblTenThuoc";
            lblTenThuoc.Size = new Size(974, 23);
            lblTenThuoc.TabIndex = 1;
            lblTenThuoc.Text = "---";
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBox4);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(980, 168);
            panel2.TabIndex = 1;
            // 
            // groupBox4
            // 
            groupBox4.BackgroundImage = Properties.Resources._098765;
            groupBox4.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox4.Controls.Add(btnDuDoan);
            groupBox4.Controls.Add(cboMaThuoc);
            groupBox4.Dock = DockStyle.Fill;
            groupBox4.Location = new Point(0, 0);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(980, 168);
            groupBox4.TabIndex = 20;
            groupBox4.TabStop = false;
            // 
            // btnDuDoan
            // 
            btnDuDoan.Anchor = AnchorStyles.None;
            btnDuDoan.BackColor = Color.Navy;
            btnDuDoan.BackgroundImageLayout = ImageLayout.None;
            btnDuDoan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDuDoan.ForeColor = Color.White;
            btnDuDoan.Location = new Point(398, 70);
            btnDuDoan.Name = "btnDuDoan";
            btnDuDoan.Size = new Size(208, 75);
            btnDuDoan.TabIndex = 2;
            btnDuDoan.Text = "🔮 Dự Đoán Tháng Tới";
            btnDuDoan.UseVisualStyleBackColor = false;
            btnDuDoan.Click += btnDuDoan_Click;
            // 
            // cboMaThuoc
            // 
            cboMaThuoc.BackColor = Color.White;
            cboMaThuoc.ForeColor = Color.FromArgb(0, 0, 192);
            cboMaThuoc.FormattingEnabled = true;
            cboMaThuoc.Location = new Point(63, 92);
            cboMaThuoc.Name = "cboMaThuoc";
            cboMaThuoc.Size = new Size(252, 40);
            cboMaThuoc.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(groupBox8);
            panel3.Controls.Add(groupBox6);
            panel3.Controls.Add(groupBox7);
            panel3.Controls.Add(groupBox9);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 620);
            panel3.Name = "panel3";
            panel3.Size = new Size(980, 128);
            panel3.TabIndex = 2;
            // 
            // groupBox8
            // 
            groupBox8.BackColor = SystemColors.ActiveCaption;
            groupBox8.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox8.Controls.Add(lblStatThangTruoc);
            groupBox8.Location = new Point(263, 22);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(183, 81);
            groupBox8.TabIndex = 25;
            groupBox8.TabStop = false;
            // 
            // lblStatThangTruoc
            // 
            lblStatThangTruoc.BackColor = Color.Transparent;
            lblStatThangTruoc.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatThangTruoc.ForeColor = Color.FromArgb(0, 0, 64);
            lblStatThangTruoc.Location = new Point(6, 16);
            lblStatThangTruoc.Name = "lblStatThangTruoc";
            lblStatThangTruoc.Size = new Size(205, 65);
            lblStatThangTruoc.TabIndex = 5;
            lblStatThangTruoc.Text = "Sản Phẩm Tháng Trước Bán Được";
            lblStatThangTruoc.Click += lblStatThangTruoc_Click;
            // 
            // groupBox6
            // 
            groupBox6.BackColor = SystemColors.ActiveCaption;
            groupBox6.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox6.Controls.Add(lblStatDuDoan);
            groupBox6.Location = new Point(27, 22);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(185, 78);
            groupBox6.TabIndex = 24;
            groupBox6.TabStop = false;
            // 
            // lblStatDuDoan
            // 
            lblStatDuDoan.BackColor = Color.Transparent;
            lblStatDuDoan.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatDuDoan.ForeColor = Color.FromArgb(0, 0, 64);
            lblStatDuDoan.Location = new Point(24, 9);
            lblStatDuDoan.Name = "lblStatDuDoan";
            lblStatDuDoan.Size = new Size(121, 69);
            lblStatDuDoan.TabIndex = 4;
            lblStatDuDoan.Text = "Dự Đoán Tiếp Theo";
            lblStatDuDoan.Click += lblStatDuDoan_Click;
            // 
            // groupBox7
            // 
            groupBox7.BackColor = SystemColors.ActiveCaption;
            groupBox7.Controls.Add(lblStatTrungBinh);
            groupBox7.Location = new Point(480, 24);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(175, 79);
            groupBox7.TabIndex = 26;
            groupBox7.TabStop = false;
            // 
            // lblStatTrungBinh
            // 
            lblStatTrungBinh.BackColor = Color.Transparent;
            lblStatTrungBinh.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatTrungBinh.ForeColor = Color.FromArgb(0, 0, 64);
            lblStatTrungBinh.Location = new Point(6, 7);
            lblStatTrungBinh.Name = "lblStatTrungBinh";
            lblStatTrungBinh.Size = new Size(163, 72);
            lblStatTrungBinh.TabIndex = 6;
            lblStatTrungBinh.Text = "Trung Bình 12 Tháng";
            lblStatTrungBinh.Click += lblStatTrungBinh_Click;
            // 
            // groupBox9
            // 
            groupBox9.BackColor = SystemColors.ActiveCaption;
            groupBox9.Controls.Add(lblStatDinhCao);
            groupBox9.ForeColor = Color.Black;
            groupBox9.Location = new Point(761, 24);
            groupBox9.Name = "groupBox9";
            groupBox9.Size = new Size(174, 79);
            groupBox9.TabIndex = 27;
            groupBox9.TabStop = false;
            // 
            // lblStatDinhCao
            // 
            lblStatDinhCao.BackColor = Color.Transparent;
            lblStatDinhCao.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblStatDinhCao.ForeColor = Color.FromArgb(0, 0, 64);
            lblStatDinhCao.Location = new Point(31, 10);
            lblStatDinhCao.Name = "lblStatDinhCao";
            lblStatDinhCao.Size = new Size(137, 69);
            lblStatDinhCao.TabIndex = 7;
            lblStatDinhCao.Text = "Tháng Bán Cao Nhất";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.Silver;
            tabPage2.Controls.Add(tableLayoutPanel2);
            tabPage2.Location = new Point(4, 37);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(992, 757);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "📋 Lịch Sử Bán Hàng";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(panel4, 0, 0);
            tableLayoutPanel2.Controls.Add(panel5, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 25.3086414F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 74.69136F));
            tableLayoutPanel2.Size = new Size(986, 751);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Controls.Add(groupBox2);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(3, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(980, 184);
            panel4.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(0, 0, 64);
            groupBox2.Controls.Add(lblDinhCao);
            groupBox2.Controls.Add(lblTrungBinh);
            groupBox2.Controls.Add(lblTongBan);
            groupBox2.Controls.Add(btnTaiLichSu);
            groupBox2.Controls.Add(cboLichSuThuoc);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(980, 184);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            // 
            // lblDinhCao
            // 
            lblDinhCao.AutoSize = true;
            lblDinhCao.ForeColor = Color.FromArgb(224, 224, 224);
            lblDinhCao.Location = new Point(820, 136);
            lblDinhCao.Name = "lblDinhCao";
            lblDinhCao.Size = new Size(92, 28);
            lblDinhCao.TabIndex = 5;
            lblDinhCao.Text = "Đỉnh: ---";
            // 
            // lblTrungBinh
            // 
            lblTrungBinh.AutoSize = true;
            lblTrungBinh.ForeColor = Color.FromArgb(224, 224, 224);
            lblTrungBinh.Location = new Point(484, 136);
            lblTrungBinh.Name = "lblTrungBinh";
            lblTrungBinh.Size = new Size(124, 28);
            lblTrungBinh.TabIndex = 4;
            lblTrungBinh.Text = "TB: 0/tháng";
            lblTrungBinh.Click += lblStatTrungBinh_Click;
            // 
            // lblTongBan
            // 
            lblTongBan.AutoSize = true;
            lblTongBan.ForeColor = Color.FromArgb(224, 224, 224);
            lblTongBan.Location = new Point(181, 136);
            lblTongBan.Name = "lblTongBan";
            lblTongBan.Size = new Size(83, 28);
            lblTongBan.TabIndex = 3;
            lblTongBan.Text = "Tổng: 0";
            // 
            // btnTaiLichSu
            // 
            btnTaiLichSu.Anchor = AnchorStyles.None;
            btnTaiLichSu.BackColor = Color.FromArgb(192, 192, 255);
            btnTaiLichSu.ForeColor = Color.FromArgb(0, 0, 64);
            btnTaiLichSu.Location = new Point(605, 60);
            btnTaiLichSu.Name = "btnTaiLichSu";
            btnTaiLichSu.Size = new Size(181, 40);
            btnTaiLichSu.TabIndex = 1;
            btnTaiLichSu.Text = "📋 Tải Dữ Liệu";
            btnTaiLichSu.UseVisualStyleBackColor = false;
            btnTaiLichSu.Click += btnTaiLichSu_Click;
            // 
            // cboLichSuThuoc
            // 
            cboLichSuThuoc.Anchor = AnchorStyles.None;
            cboLichSuThuoc.FormattingEnabled = true;
            cboLichSuThuoc.Location = new Point(234, 67);
            cboLichSuThuoc.Name = "cboLichSuThuoc";
            cboLichSuThuoc.Size = new Size(244, 36);
            cboLichSuThuoc.TabIndex = 0;
            // 
            // panel5
            // 
            panel5.Controls.Add(lblHuongDanDuLieu);
            panel5.Controls.Add(dgvLichSu);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(3, 193);
            panel5.Name = "panel5";
            panel5.Size = new Size(980, 555);
            panel5.TabIndex = 1;
            // 
            // lblHuongDanDuLieu
            // 
            lblHuongDanDuLieu.BackColor = Color.White;
            lblHuongDanDuLieu.Font = new Font("Segoe UI Light", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHuongDanDuLieu.ForeColor = Color.Gray;
            lblHuongDanDuLieu.Location = new Point(336, 562);
            lblHuongDanDuLieu.Name = "lblHuongDanDuLieu";
            lblHuongDanDuLieu.Size = new Size(601, 49);
            lblHuongDanDuLieu.TabIndex = 12;
            lblHuongDanDuLieu.Text = resources.GetString("lblHuongDanDuLieu.Text");
            // 
            // dgvLichSu
            // 
            dgvLichSu.BackgroundColor = Color.FromArgb(192, 192, 255);
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Olive;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(0, 0, 64);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvLichSu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvLichSu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvLichSu.DefaultCellStyle = dataGridViewCellStyle2;
            dgvLichSu.Dock = DockStyle.Fill;
            dgvLichSu.GridColor = Color.FromArgb(224, 224, 224);
            dgvLichSu.Location = new Point(0, 0);
            dgvLichSu.Name = "dgvLichSu";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.Black;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvLichSu.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvLichSu.RowHeadersWidth = 51;
            dgvLichSu.Size = new Size(980, 555);
            dgvLichSu.TabIndex = 14;
            dgvLichSu.CellClick += dgvLichSu_CellContentClick;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.FromArgb(255, 224, 192);
            tabPage3.Controls.Add(tableLayoutPanel3);
            tabPage3.Location = new Point(4, 37);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(992, 757);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "📈 Biểu Đồ";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(panel6, 0, 1);
            tableLayoutPanel3.Controls.Add(panel7, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 66.6666641F));
            tableLayoutPanel3.Size = new Size(992, 757);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // panel6
            // 
            panel6.Controls.Add(pnlChart);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(3, 255);
            panel6.Name = "panel6";
            panel6.Size = new Size(986, 499);
            panel6.TabIndex = 0;
            // 
            // pnlChart
            // 
            pnlChart.BackColor = Color.FromArgb(0, 192, 192);
            pnlChart.Dock = DockStyle.Fill;
            pnlChart.Location = new Point(0, 0);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(986, 499);
            pnlChart.TabIndex = 9;
            pnlChart.Paint += pnlChart_Paint;
            // 
            // panel7
            // 
            panel7.Controls.Add(groupBox5);
            panel7.Dock = DockStyle.Fill;
            panel7.Location = new Point(3, 3);
            panel7.Name = "panel7";
            panel7.Size = new Size(986, 246);
            panel7.TabIndex = 1;
            // 
            // groupBox5
            // 
            groupBox5.BackColor = Color.FromArgb(0, 0, 64);
            groupBox5.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox5.Controls.Add(lblToaDoBieuDo);
            groupBox5.Controls.Add(lblChartTitle);
            groupBox5.Controls.Add(btnVeBieuDo);
            groupBox5.Controls.Add(cboBieuDoThuoc);
            groupBox5.Dock = DockStyle.Fill;
            groupBox5.Location = new Point(0, 0);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(986, 246);
            groupBox5.TabIndex = 9;
            groupBox5.TabStop = false;
            // 
            // lblToaDoBieuDo
            // 
            lblToaDoBieuDo.ForeColor = Color.White;
            lblToaDoBieuDo.Location = new Point(634, 98);
            lblToaDoBieuDo.Name = "lblToaDoBieuDo";
            lblToaDoBieuDo.Size = new Size(314, 42);
            lblToaDoBieuDo.TabIndex = 3;
            // 
            // lblChartTitle
            // 
            lblChartTitle.AutoSize = true;
            lblChartTitle.BackColor = Color.MintCream;
            lblChartTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChartTitle.ForeColor = Color.Black;
            lblChartTitle.Location = new Point(674, 154);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(277, 23);
            lblChartTitle.TabIndex = 2;
            lblChartTitle.Text = "← Chọn thuốc và nhấn Vẽ Biểu Đồ";
            // 
            // btnVeBieuDo
            // 
            btnVeBieuDo.BackColor = Color.FromArgb(255, 192, 192);
            btnVeBieuDo.Location = new Point(441, 127);
            btnVeBieuDo.Name = "btnVeBieuDo";
            btnVeBieuDo.Size = new Size(161, 42);
            btnVeBieuDo.TabIndex = 1;
            btnVeBieuDo.Text = "📈 Vẽ Biểu Đồ";
            btnVeBieuDo.UseVisualStyleBackColor = false;
            btnVeBieuDo.Click += btnVeBieuDo_Click;
            // 
            // cboBieuDoThuoc
            // 
            cboBieuDoThuoc.BackColor = Color.FromArgb(224, 224, 224);
            cboBieuDoThuoc.FormattingEnabled = true;
            cboBieuDoThuoc.Location = new Point(155, 135);
            cboBieuDoThuoc.Name = "cboBieuDoThuoc";
            cboBieuDoThuoc.Size = new Size(221, 36);
            cboBieuDoThuoc.TabIndex = 0;
            // 
            // frmTroLyAI
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1006, 824);
            Controls.Add(groupBox1);
            Name = "frmTroLyAI";
            Text = "frmTroLyAI";
            WindowState = FormWindowState.Maximized;
            Load += frmTroLyAI_Load;
            Click += frmTroLyAI_Load;
            groupBox1.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            panel2.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            groupBox8.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox7.ResumeLayout(false);
            groupBox9.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).EndInit();
            tabPage3.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel7.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private GroupBox groupBox3;
        private Label lblKetQua;
        private Label lblTenThuoc;
        private Panel panel2;
        private GroupBox groupBox4;
        private Button btnDuDoan;
        private ComboBox cboMaThuoc;
        private Panel panel3;
        private GroupBox groupBox8;
        private Label lblStatThangTruoc;
        private GroupBox groupBox6;
        private Label lblStatDuDoan;
        private GroupBox groupBox7;
        private Label lblStatTrungBinh;
        private GroupBox groupBox9;
        private Label lblStatDinhCao;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel4;
        private GroupBox groupBox2;
        private Label lblDinhCao;
        private Label lblTrungBinh;
        private Label lblTongBan;
        private Button btnTaiLichSu;
        private ComboBox cboLichSuThuoc;
        private Panel panel5;
        private Label lblHuongDanDuLieu;
        private DataGridView dgvLichSu;
        private TableLayoutPanel tableLayoutPanel3;
        private Panel panel6;
        private Panel pnlChart;
        private Panel panel7;
        private GroupBox groupBox5;
        private Label lblToaDoBieuDo;
        private Label lblChartTitle;
        private Button btnVeBieuDo;
        private ComboBox cboBieuDoThuoc;
    }
}