namespace DOANMONHOC
{
    partial class QuenMK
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
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            label3 = new Label();
            label2 = new Label();
            BtnXacNhan = new Button();
            BtnGuiMa = new Button();
            label1 = new Label();
            TxtOTP = new TextBox();
            TxtEmail = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel1, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1315, 1039);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(BtnXacNhan);
            panel1.Controls.Add(BtnGuiMa);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(TxtOTP);
            panel1.Controls.Add(TxtEmail);
            panel1.Location = new Point(298, 262);
            panel1.Name = "panel1";
            panel1.Size = new Size(718, 515);
            panel1.TabIndex = 3;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(115, 261);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 7;
            label3.Text = "Mã otp";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(88, 159);
            label2.Name = "label2";
            label2.Size = new Size(121, 20);
            label2.TabIndex = 6;
            label2.Text = "Email tài khoản";
            label2.Click += label2_Click;
            // 
            // BtnXacNhan
            // 
            BtnXacNhan.Anchor = AnchorStyles.None;
            BtnXacNhan.Location = new Point(452, 357);
            BtnXacNhan.Name = "BtnXacNhan";
            BtnXacNhan.Size = new Size(89, 39);
            BtnXacNhan.TabIndex = 5;
            BtnXacNhan.Text = "Xác nhận";
            BtnXacNhan.UseVisualStyleBackColor = true;
            BtnXacNhan.Click += BtnXacNhan_Click_1;
            // 
            // BtnGuiMa
            // 
            BtnGuiMa.Anchor = AnchorStyles.None;
            BtnGuiMa.Location = new Point(163, 357);
            BtnGuiMa.Name = "BtnGuiMa";
            BtnGuiMa.Size = new Size(89, 39);
            BtnGuiMa.TabIndex = 4;
            BtnGuiMa.Text = "Gửi mã";
            BtnGuiMa.UseVisualStyleBackColor = true;
            BtnGuiMa.Click += BtnGuiMa_Click_1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(290, 64);
            label1.Name = "label1";
            label1.Size = new Size(167, 25);
            label1.TabIndex = 3;
            label1.Text = "Quên mật khẩu";
            // 
            // TxtOTP
            // 
            TxtOTP.Anchor = AnchorStyles.None;
            TxtOTP.Location = new Point(271, 259);
            TxtOTP.Multiline = true;
            TxtOTP.Name = "TxtOTP";
            TxtOTP.Size = new Size(218, 40);
            TxtOTP.TabIndex = 2;
            // 
            // TxtEmail
            // 
            TxtEmail.Anchor = AnchorStyles.None;
            TxtEmail.Location = new Point(271, 156);
            TxtEmail.Multiline = true;
            TxtEmail.Name = "TxtEmail";
            TxtEmail.Size = new Size(218, 40);
            TxtEmail.TabIndex = 1;
            // 
            // QuenMK
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1315, 1039);
            Controls.Add(tableLayoutPanel1);
            Name = "QuenMK";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DangKy";
            WindowState = FormWindowState.Maximized;
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Label label3;
        private Label label2;
        private Button BtnXacNhan;
        private Button BtnGuiMa;
        private Label label1;
        private TextBox TxtOTP;
        private TextBox TxtEmail;
    }
}