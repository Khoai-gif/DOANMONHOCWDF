namespace DOANMONHOC
{
    partial class UC_TrangChu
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            mainPanel = new Panel();
            tablePanel = new Panel();
            label7 = new Label();
            DgvDonThuoc = new DataGridView();
            contentPanel = new Panel();
            tableLayoutContent = new TableLayoutPanel();
            rightContentPanel = new Panel();
            label6 = new Label();
            PnlTB = new Panel();
            excelPanel = new Panel();
            BtnExcel = new Button();
            chartsPanel = new Panel();
            tableLayoutPanelCharts = new TableLayoutPanel();
            chartPanel1 = new Panel();
            uiSymbolLabel1 = new Sunny.UI.UISymbolLabel();
            BtnBD1 = new Button();
            chartPanel2 = new Panel();
            uiSymbolLabel2 = new Sunny.UI.UISymbolLabel();
            BtnBD2 = new Button();
            chartPanel3 = new Panel();
            uiSymbolLabel3 = new Sunny.UI.UISymbolLabel();
            BtnBD3 = new Button();
            chartPanel4 = new Panel();
            uiSymbolLabel4 = new Sunny.UI.UISymbolLabel();
            BtnBD4 = new Button();
            headerPanel = new Panel();
            BtnCaiDatTaiKhoan = new Button();
            LblUser = new Label();
            PnlCaiDat = new Panel();
            BtnHuyBo = new Button();
            BtnLuu = new Button();
            label2 = new Label();
            label1 = new Label();
            TxtMatKhauMoi = new TextBox();
            TxtTenMoi = new TextBox();
            panel1 = new Panel();
            label3 = new Label();
            PnlHSD = new Panel();
            mainPanel.SuspendLayout();
            tablePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvDonThuoc).BeginInit();
            contentPanel.SuspendLayout();
            tableLayoutContent.SuspendLayout();
            rightContentPanel.SuspendLayout();
            excelPanel.SuspendLayout();
            chartsPanel.SuspendLayout();
            tableLayoutPanelCharts.SuspendLayout();
            chartPanel1.SuspendLayout();
            chartPanel2.SuspendLayout();
            chartPanel3.SuspendLayout();
            chartPanel4.SuspendLayout();
            headerPanel.SuspendLayout();
            PnlCaiDat.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.AutoScroll = true;
            mainPanel.BackColor = Color.FromArgb(240, 248, 255);
            mainPanel.Controls.Add(tablePanel);
            mainPanel.Controls.Add(contentPanel);
            mainPanel.Controls.Add(excelPanel);
            mainPanel.Controls.Add(chartsPanel);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Margin = new Padding(3, 4, 3, 4);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1163, 1000);
            mainPanel.TabIndex = 0;
            // 
            // tablePanel
            // 
            tablePanel.BackColor = Color.White;
            tablePanel.BorderStyle = BorderStyle.FixedSingle;
            tablePanel.Controls.Add(label7);
            tablePanel.Controls.Add(DgvDonThuoc);
            tablePanel.Dock = DockStyle.Fill;
            tablePanel.Location = new Point(0, 652);
            tablePanel.Margin = new Padding(3, 4, 3, 4);
            tablePanel.Name = "tablePanel";
            tablePanel.Padding = new Padding(17, 20, 17, 20);
            tablePanel.Size = new Size(1163, 348);
            tablePanel.TabIndex = 4;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(32, 74, 93);
            label7.Location = new Point(17, 13);
            label7.Name = "label7";
            label7.Size = new Size(379, 25);
            label7.TabIndex = 0;
            label7.Text = "📋 QUẢN LÝ DƯỢC PHẨM VÀ GIAO DỊCH";
            // 
            // DgvDonThuoc
            // 
            DgvDonThuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            DgvDonThuoc.BackgroundColor = Color.White;
            DgvDonThuoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvDonThuoc.Dock = DockStyle.Fill;
            DgvDonThuoc.Location = new Point(17, 20);
            DgvDonThuoc.Margin = new Padding(3, 4, 3, 4);
            DgvDonThuoc.Name = "DgvDonThuoc";
            DgvDonThuoc.RowHeadersWidth = 51;
            DgvDonThuoc.Size = new Size(1127, 306);
            DgvDonThuoc.TabIndex = 1;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.Transparent;
            contentPanel.Controls.Add(tableLayoutContent);
            contentPanel.Dock = DockStyle.Top;
            contentPanel.Location = new Point(0, 329);
            contentPanel.Margin = new Padding(3, 4, 3, 4);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(17, 20, 17, 20);
            contentPanel.Size = new Size(1163, 323);
            contentPanel.TabIndex = 3;
            // 
            // tableLayoutContent
            // 
            tableLayoutContent.ColumnCount = 2;
            tableLayoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutContent.Controls.Add(panel1, 0, 0);
            tableLayoutContent.Controls.Add(rightContentPanel, 1, 0);
            tableLayoutContent.Dock = DockStyle.Fill;
            tableLayoutContent.Location = new Point(17, 20);
            tableLayoutContent.Margin = new Padding(3, 4, 3, 4);
            tableLayoutContent.Name = "tableLayoutContent";
            tableLayoutContent.RowCount = 1;
            tableLayoutContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutContent.Size = new Size(1129, 283);
            tableLayoutContent.TabIndex = 0;
            // 
            // rightContentPanel
            // 
            rightContentPanel.BackColor = Color.White;
            rightContentPanel.BorderStyle = BorderStyle.FixedSingle;
            rightContentPanel.Controls.Add(label6);
            rightContentPanel.Controls.Add(PnlTB);
            rightContentPanel.Dock = DockStyle.Fill;
            rightContentPanel.Location = new Point(570, 7);
            rightContentPanel.Margin = new Padding(6, 7, 6, 7);
            rightContentPanel.Name = "rightContentPanel";
            rightContentPanel.Padding = new Padding(11, 13, 11, 13);
            rightContentPanel.Size = new Size(553, 269);
            rightContentPanel.TabIndex = 1;
            // 
            // label6
            // 
            label6.Dock = DockStyle.Top;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(32, 74, 93);
            label6.Location = new Point(11, 13);
            label6.Name = "label6";
            label6.Padding = new Padding(3, 5, 3, 5);
            label6.Size = new Size(529, 30);
            label6.TabIndex = 0;
            label6.Text = "✅ ĐƠN THUỐC ĐÃ XỬ LÝ";
            // 
            // PnlTB
            // 
            PnlTB.AutoScroll = true;
            PnlTB.Dock = DockStyle.Fill;
            PnlTB.Location = new Point(11, 13);
            PnlTB.Margin = new Padding(3, 4, 3, 4);
            PnlTB.Name = "PnlTB";
            PnlTB.Size = new Size(529, 241);
            PnlTB.TabIndex = 1;
            // 
            // excelPanel
            // 
            excelPanel.BackColor = Color.Transparent;
            excelPanel.Controls.Add(BtnExcel);
            excelPanel.Dock = DockStyle.Top;
            excelPanel.Location = new Point(0, 237);
            excelPanel.Margin = new Padding(3, 4, 3, 4);
            excelPanel.Name = "excelPanel";
            excelPanel.Padding = new Padding(17, 20, 17, 20);
            excelPanel.Size = new Size(1163, 92);
            excelPanel.TabIndex = 2;
            // 
            // BtnExcel
            // 
            BtnExcel.BackColor = Color.FromArgb(34, 177, 76);
            BtnExcel.FlatAppearance.BorderSize = 0;
            BtnExcel.FlatStyle = FlatStyle.Flat;
            BtnExcel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            BtnExcel.ForeColor = Color.White;
            BtnExcel.Location = new Point(23, 13);
            BtnExcel.Margin = new Padding(3, 4, 3, 4);
            BtnExcel.Name = "BtnExcel";
            BtnExcel.Size = new Size(229, 53);
            BtnExcel.TabIndex = 0;
            BtnExcel.Text = "📊 Xuất Excel";
            BtnExcel.UseVisualStyleBackColor = false;
            BtnExcel.Click += BtnExcel_Click;
            // 
            // chartsPanel
            // 
            chartsPanel.BackColor = Color.Transparent;
            chartsPanel.Controls.Add(tableLayoutPanelCharts);
            chartsPanel.Dock = DockStyle.Top;
            chartsPanel.Location = new Point(0, 80);
            chartsPanel.Margin = new Padding(3, 4, 3, 4);
            chartsPanel.Name = "chartsPanel";
            chartsPanel.Padding = new Padding(17, 20, 17, 20);
            chartsPanel.Size = new Size(1163, 157);
            chartsPanel.TabIndex = 1;
            // 
            // tableLayoutPanelCharts
            // 
            tableLayoutPanelCharts.ColumnCount = 4;
            tableLayoutPanelCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelCharts.Controls.Add(chartPanel1, 0, 0);
            tableLayoutPanelCharts.Controls.Add(chartPanel2, 1, 0);
            tableLayoutPanelCharts.Controls.Add(chartPanel3, 2, 0);
            tableLayoutPanelCharts.Controls.Add(chartPanel4, 3, 0);
            tableLayoutPanelCharts.Dock = DockStyle.Fill;
            tableLayoutPanelCharts.Location = new Point(17, 20);
            tableLayoutPanelCharts.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanelCharts.Name = "tableLayoutPanelCharts";
            tableLayoutPanelCharts.RowCount = 1;
            tableLayoutPanelCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelCharts.Size = new Size(1129, 117);
            tableLayoutPanelCharts.TabIndex = 0;
            // 
            // chartPanel1
            // 
            chartPanel1.BackColor = Color.White;
            chartPanel1.BorderStyle = BorderStyle.FixedSingle;
            chartPanel1.Controls.Add(uiSymbolLabel1);
            chartPanel1.Controls.Add(BtnBD1);
            chartPanel1.Dock = DockStyle.Fill;
            chartPanel1.Location = new Point(6, 7);
            chartPanel1.Margin = new Padding(6, 7, 6, 7);
            chartPanel1.Name = "chartPanel1";
            chartPanel1.Padding = new Padding(6, 7, 6, 7);
            chartPanel1.Size = new Size(270, 103);
            chartPanel1.TabIndex = 0;
            // 
            // uiSymbolLabel1
            // 
            uiSymbolLabel1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            uiSymbolLabel1.ForeColor = Color.FromArgb(32, 74, 93);
            uiSymbolLabel1.Location = new Point(6, 7);
            uiSymbolLabel1.Margin = new Padding(3, 4, 3, 4);
            uiSymbolLabel1.MinimumSize = new Size(1, 1);
            uiSymbolLabel1.Name = "uiSymbolLabel1";
            uiSymbolLabel1.Size = new Size(229, 40);
            uiSymbolLabel1.TabIndex = 0;
            uiSymbolLabel1.Text = "💵 Doanh thu dự kiến";
            uiSymbolLabel1.TextAlign = ContentAlignment.TopCenter;
            // 
            // BtnBD1
            // 
            BtnBD1.BackColor = Color.FromArgb(100, 149, 237);
            BtnBD1.FlatAppearance.BorderSize = 0;
            BtnBD1.FlatStyle = FlatStyle.Flat;
            BtnBD1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnBD1.ForeColor = Color.White;
            BtnBD1.Location = new Point(6, 53);
            BtnBD1.Margin = new Padding(3, 4, 3, 4);
            BtnBD1.Name = "BtnBD1";
            BtnBD1.Size = new Size(229, 40);
            BtnBD1.TabIndex = 0;
            BtnBD1.Text = "📊 BIỂU ĐỒ";
            BtnBD1.UseVisualStyleBackColor = false;
            BtnBD1.Click += BtnBD1_Click;
            // 
            // chartPanel2
            // 
            chartPanel2.BackColor = Color.White;
            chartPanel2.BorderStyle = BorderStyle.FixedSingle;
            chartPanel2.Controls.Add(uiSymbolLabel2);
            chartPanel2.Controls.Add(BtnBD2);
            chartPanel2.Dock = DockStyle.Fill;
            chartPanel2.Location = new Point(288, 7);
            chartPanel2.Margin = new Padding(6, 7, 6, 7);
            chartPanel2.Name = "chartPanel2";
            chartPanel2.Padding = new Padding(6, 7, 6, 7);
            chartPanel2.Size = new Size(270, 103);
            chartPanel2.TabIndex = 1;
            // 
            // uiSymbolLabel2
            // 
            uiSymbolLabel2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            uiSymbolLabel2.ForeColor = Color.FromArgb(32, 74, 93);
            uiSymbolLabel2.Location = new Point(6, 7);
            uiSymbolLabel2.Margin = new Padding(3, 4, 3, 4);
            uiSymbolLabel2.MinimumSize = new Size(1, 1);
            uiSymbolLabel2.Name = "uiSymbolLabel2";
            uiSymbolLabel2.Size = new Size(229, 40);
            uiSymbolLabel2.TabIndex = 0;
            uiSymbolLabel2.Text = "📦 Tổng đơn hàng";
            uiSymbolLabel2.TextAlign = ContentAlignment.TopCenter;
            // 
            // BtnBD2
            // 
            BtnBD2.BackColor = Color.FromArgb(100, 149, 237);
            BtnBD2.FlatAppearance.BorderSize = 0;
            BtnBD2.FlatStyle = FlatStyle.Flat;
            BtnBD2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnBD2.ForeColor = Color.White;
            BtnBD2.Location = new Point(6, 53);
            BtnBD2.Margin = new Padding(3, 4, 3, 4);
            BtnBD2.Name = "BtnBD2";
            BtnBD2.Size = new Size(229, 40);
            BtnBD2.TabIndex = 0;
            BtnBD2.Text = "📊 BIỂU ĐỒ";
            BtnBD2.UseVisualStyleBackColor = false;
            BtnBD2.Click += BtnBD2_Click;
            // 
            // chartPanel3
            // 
            chartPanel3.BackColor = Color.White;
            chartPanel3.BorderStyle = BorderStyle.FixedSingle;
            chartPanel3.Controls.Add(uiSymbolLabel3);
            chartPanel3.Controls.Add(BtnBD3);
            chartPanel3.Dock = DockStyle.Fill;
            chartPanel3.Location = new Point(570, 7);
            chartPanel3.Margin = new Padding(6, 7, 6, 7);
            chartPanel3.Name = "chartPanel3";
            chartPanel3.Padding = new Padding(6, 7, 6, 7);
            chartPanel3.Size = new Size(270, 103);
            chartPanel3.TabIndex = 2;
            // 
            // uiSymbolLabel3
            // 
            uiSymbolLabel3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            uiSymbolLabel3.ForeColor = Color.FromArgb(32, 74, 93);
            uiSymbolLabel3.Location = new Point(6, 7);
            uiSymbolLabel3.Margin = new Padding(3, 4, 3, 4);
            uiSymbolLabel3.MinimumSize = new Size(1, 1);
            uiSymbolLabel3.Name = "uiSymbolLabel3";
            uiSymbolLabel3.Size = new Size(229, 40);
            uiSymbolLabel3.TabIndex = 0;
            uiSymbolLabel3.Text = "💰 Lợi nhuận dự kiến";
            uiSymbolLabel3.TextAlign = ContentAlignment.TopCenter;
            // 
            // BtnBD3
            // 
            BtnBD3.BackColor = Color.FromArgb(100, 149, 237);
            BtnBD3.FlatAppearance.BorderSize = 0;
            BtnBD3.FlatStyle = FlatStyle.Flat;
            BtnBD3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnBD3.ForeColor = Color.White;
            BtnBD3.Location = new Point(6, 53);
            BtnBD3.Margin = new Padding(3, 4, 3, 4);
            BtnBD3.Name = "BtnBD3";
            BtnBD3.Size = new Size(229, 40);
            BtnBD3.TabIndex = 0;
            BtnBD3.Text = "📊 BIỂU ĐỒ";
            BtnBD3.UseVisualStyleBackColor = false;
            BtnBD3.Click += BtnBD3_Click;
            // 
            // chartPanel4
            // 
            chartPanel4.BackColor = Color.White;
            chartPanel4.BorderStyle = BorderStyle.FixedSingle;
            chartPanel4.Controls.Add(uiSymbolLabel4);
            chartPanel4.Controls.Add(BtnBD4);
            chartPanel4.Dock = DockStyle.Fill;
            chartPanel4.Location = new Point(852, 7);
            chartPanel4.Margin = new Padding(6, 7, 6, 7);
            chartPanel4.Name = "chartPanel4";
            chartPanel4.Padding = new Padding(6, 7, 6, 7);
            chartPanel4.Size = new Size(271, 103);
            chartPanel4.TabIndex = 3;
            // 
            // uiSymbolLabel4
            // 
            uiSymbolLabel4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            uiSymbolLabel4.ForeColor = Color.FromArgb(32, 74, 93);
            uiSymbolLabel4.Location = new Point(6, 7);
            uiSymbolLabel4.Margin = new Padding(3, 4, 3, 4);
            uiSymbolLabel4.MinimumSize = new Size(1, 1);
            uiSymbolLabel4.Name = "uiSymbolLabel4";
            uiSymbolLabel4.Size = new Size(229, 40);
            uiSymbolLabel4.TabIndex = 0;
            uiSymbolLabel4.Text = "📈 Lịch sử doanh thu";
            uiSymbolLabel4.TextAlign = ContentAlignment.TopCenter;
            // 
            // BtnBD4
            // 
            BtnBD4.BackColor = Color.FromArgb(100, 149, 237);
            BtnBD4.FlatAppearance.BorderSize = 0;
            BtnBD4.FlatStyle = FlatStyle.Flat;
            BtnBD4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnBD4.ForeColor = Color.White;
            BtnBD4.Location = new Point(6, 53);
            BtnBD4.Margin = new Padding(3, 4, 3, 4);
            BtnBD4.Name = "BtnBD4";
            BtnBD4.Size = new Size(229, 40);
            BtnBD4.TabIndex = 0;
            BtnBD4.Text = "📊 BIỂU ĐỒ";
            BtnBD4.UseVisualStyleBackColor = false;
            BtnBD4.Click += BtnBD4_Click;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(32, 74, 93);
            headerPanel.Controls.Add(BtnCaiDatTaiKhoan);
            headerPanel.Controls.Add(LblUser);
            headerPanel.Controls.Add(PnlCaiDat);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(3, 4, 3, 4);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(23, 13, 23, 13);
            headerPanel.Size = new Size(1163, 80);
            headerPanel.TabIndex = 0;
            // 
            // BtnCaiDatTaiKhoan
            // 
            BtnCaiDatTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnCaiDatTaiKhoan.BackColor = Color.FromArgb(70, 130, 180);
            BtnCaiDatTaiKhoan.FlatAppearance.BorderSize = 0;
            BtnCaiDatTaiKhoan.FlatStyle = FlatStyle.Flat;
            BtnCaiDatTaiKhoan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BtnCaiDatTaiKhoan.ForeColor = Color.White;
            BtnCaiDatTaiKhoan.Location = new Point(944, 20);
            BtnCaiDatTaiKhoan.Margin = new Padding(3, 4, 3, 4);
            BtnCaiDatTaiKhoan.Name = "BtnCaiDatTaiKhoan";
            BtnCaiDatTaiKhoan.Size = new Size(160, 43);
            BtnCaiDatTaiKhoan.TabIndex = 1;
            BtnCaiDatTaiKhoan.Text = "⚙️ Cài đặt";
            BtnCaiDatTaiKhoan.UseVisualStyleBackColor = false;
            BtnCaiDatTaiKhoan.Click += BtnCaiDatTaiKhoan_Click;
            // 
            // LblUser
            // 
            LblUser.AutoSize = true;
            LblUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            LblUser.ForeColor = Color.White;
            LblUser.Location = new Point(715, 32);
            LblUser.Name = "LblUser";
            LblUser.Size = new Size(202, 28);
            LblUser.TabIndex = 0;
            LblUser.Text = "Xin chào, Nhân viên";
            // 
            // PnlCaiDat
            // 
            PnlCaiDat.Controls.Add(BtnHuyBo);
            PnlCaiDat.Controls.Add(BtnLuu);
            PnlCaiDat.Controls.Add(label2);
            PnlCaiDat.Controls.Add(label1);
            PnlCaiDat.Controls.Add(TxtMatKhauMoi);
            PnlCaiDat.Controls.Add(TxtTenMoi);
            PnlCaiDat.Location = new Point(0, 0);
            PnlCaiDat.Margin = new Padding(3, 4, 3, 4);
            PnlCaiDat.Name = "PnlCaiDat";
            PnlCaiDat.Size = new Size(343, 107);
            PnlCaiDat.TabIndex = 2;
            PnlCaiDat.Visible = false;
            // 
            // BtnHuyBo
            // 
            BtnHuyBo.BackColor = Color.FromArgb(220, 20, 60);
            BtnHuyBo.FlatAppearance.BorderSize = 0;
            BtnHuyBo.FlatStyle = FlatStyle.Flat;
            BtnHuyBo.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            BtnHuyBo.ForeColor = Color.White;
            BtnHuyBo.Location = new Point(211, 40);
            BtnHuyBo.Margin = new Padding(3, 4, 3, 4);
            BtnHuyBo.Name = "BtnHuyBo";
            BtnHuyBo.Size = new Size(63, 31);
            BtnHuyBo.TabIndex = 3;
            BtnHuyBo.Text = "Hủy";
            BtnHuyBo.UseVisualStyleBackColor = false;
            BtnHuyBo.Click += BtnHuyBo_Click;
            // 
            // BtnLuu
            // 
            BtnLuu.BackColor = Color.FromArgb(34, 177, 76);
            BtnLuu.FlatAppearance.BorderSize = 0;
            BtnLuu.FlatStyle = FlatStyle.Flat;
            BtnLuu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            BtnLuu.ForeColor = Color.White;
            BtnLuu.Location = new Point(211, 0);
            BtnLuu.Margin = new Padding(3, 4, 3, 4);
            BtnLuu.Name = "BtnLuu";
            BtnLuu.Size = new Size(63, 31);
            BtnLuu.TabIndex = 2;
            BtnLuu.Text = "Lưu";
            BtnLuu.UseVisualStyleBackColor = false;
            BtnLuu.Click += BtnLuu_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(0, 40);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 1;
            label2.Text = "Mật khẩu mới";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(62, 20);
            label1.TabIndex = 0;
            label1.Text = "Tên mới";
            // 
            // TxtMatKhauMoi
            // 
            TxtMatKhauMoi.Location = new Point(91, 40);
            TxtMatKhauMoi.Margin = new Padding(3, 4, 3, 4);
            TxtMatKhauMoi.Name = "TxtMatKhauMoi";
            TxtMatKhauMoi.Size = new Size(114, 27);
            TxtMatKhauMoi.TabIndex = 1;
            TxtMatKhauMoi.UseSystemPasswordChar = true;
            // 
            // TxtTenMoi
            // 
            TxtTenMoi.Location = new Point(91, 0);
            TxtTenMoi.Margin = new Padding(3, 4, 3, 4);
            TxtTenMoi.Name = "TxtTenMoi";
            TxtTenMoi.Size = new Size(114, 27);
            TxtTenMoi.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(PnlHSD);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(6, 7);
            panel1.Margin = new Padding(6, 7, 6, 7);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(11, 13, 11, 13);
            panel1.Size = new Size(552, 269);
            panel1.TabIndex = 2;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Top;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(32, 74, 93);
            label3.Location = new Point(11, 13);
            label3.Name = "label3";
            label3.Padding = new Padding(3, 5, 3, 5);
            label3.Size = new Size(528, 30);
            label3.TabIndex = 0;
            label3.Text = "✅ Hạn sử dụng sắp đến";
            // 
            // PnlHSD
            // 
            PnlHSD.AutoScroll = true;
            PnlHSD.Dock = DockStyle.Fill;
            PnlHSD.Location = new Point(11, 13);
            PnlHSD.Margin = new Padding(3, 4, 3, 4);
            PnlHSD.Name = "PnlHSD";
            PnlHSD.Size = new Size(528, 241);
            PnlHSD.TabIndex = 1;
            // 
            // UC_TrangChu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(mainPanel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "UC_TrangChu";
            Size = new Size(1163, 1000);
            mainPanel.ResumeLayout(false);
            tablePanel.ResumeLayout(false);
            tablePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DgvDonThuoc).EndInit();
            contentPanel.ResumeLayout(false);
            tableLayoutContent.ResumeLayout(false);
            rightContentPanel.ResumeLayout(false);
            excelPanel.ResumeLayout(false);
            chartsPanel.ResumeLayout(false);
            tableLayoutPanelCharts.ResumeLayout(false);
            chartPanel1.ResumeLayout(false);
            chartPanel2.ResumeLayout(false);
            chartPanel3.ResumeLayout(false);
            chartPanel4.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            PnlCaiDat.ResumeLayout(false);
            PnlCaiDat.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel mainPanel;
        private Panel headerPanel;
        private Label LblUser;
        private Button BtnCaiDatTaiKhoan;
        private Panel PnlCaiDat;
        private TextBox TxtTenMoi;
        private TextBox TxtMatKhauMoi;
        private Label label1;
        private Label label2;
        private Button BtnLuu;
        private Button BtnHuyBo;
        
        private Panel chartsPanel;
        private TableLayoutPanel tableLayoutPanelCharts;
        private Panel chartPanel1;
        private Panel chartPanel2;
        private Panel chartPanel3;
        private Panel chartPanel4;
        private Button BtnBD1;
        private Sunny.UI.UISymbolLabel uiSymbolLabel1;
        private Button BtnBD2;
        private Sunny.UI.UISymbolLabel uiSymbolLabel2;
        private Button BtnBD3;
        private Sunny.UI.UISymbolLabel uiSymbolLabel3;
        private Button BtnBD4;
        private Sunny.UI.UISymbolLabel uiSymbolLabel4;
        
        private Panel excelPanel;
        private Button BtnExcel;
        
        private Panel contentPanel;
        private TableLayoutPanel tableLayoutContent;
        private Panel rightContentPanel;
        private Label label6;
        private Panel PnlTB;
        
        private Panel tablePanel;
        private Label label7;
        private DataGridView DgvDonThuoc;
        private Panel panel1;
        private Label label3;
        private Panel PnlHSD;
    }
}
