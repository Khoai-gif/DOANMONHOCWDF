namespace DOANMONHOC.GUI
{
    partial class DoiMK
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
            panel2 = new Panel();
            label3 = new Label();
            label2 = new Label();
            button2 = new Button();
            BtnXacNhan = new Button();
            label1 = new Label();
            TxtXacNhanMK = new TextBox();
            TxtMatKhauMoi = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(panel1, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(972, 664);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(246, 169);
            panel1.Name = "panel1";
            panel1.Size = new Size(480, 326);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlLight;
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(BtnXacNhan);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(TxtXacNhanMK);
            panel2.Controls.Add(TxtMatKhauMoi);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(480, 326);
            panel2.TabIndex = 1;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Location = new Point(84, 189);
            label3.Name = "label3";
            label3.Size = new Size(107, 15);
            label3.TabIndex = 6;
            label3.Text = "Nhập lại mật khẩu ";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Location = new Point(84, 122);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 5;
            label2.Text = "Mật khẩu mới";
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.None;
            button2.Location = new Point(279, 240);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(92, 29);
            button2.TabIndex = 4;
            button2.Text = "Quay lại ";
            button2.UseVisualStyleBackColor = true;
            // 
            // BtnXacNhan
            // 
            BtnXacNhan.Anchor = AnchorStyles.None;
            BtnXacNhan.Location = new Point(114, 240);
            BtnXacNhan.Margin = new Padding(3, 2, 3, 2);
            BtnXacNhan.Name = "BtnXacNhan";
            BtnXacNhan.Size = new Size(92, 29);
            BtnXacNhan.TabIndex = 3;
            BtnXacNhan.Text = "Xác nhận";
            BtnXacNhan.UseVisualStyleBackColor = true;
            BtnXacNhan.Click += BtnXacNhan_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(136, 47);
            label1.Name = "label1";
            label1.Size = new Size(202, 26);
            label1.TabIndex = 2;
            label1.Text = "ĐỔI MẬT KHẨU ";
            // 
            // TxtXacNhanMK
            // 
            TxtXacNhanMK.Anchor = AnchorStyles.None;
            TxtXacNhanMK.Location = new Point(206, 173);
            TxtXacNhanMK.Margin = new Padding(3, 2, 3, 2);
            TxtXacNhanMK.Multiline = true;
            TxtXacNhanMK.Name = "TxtXacNhanMK";
            TxtXacNhanMK.Size = new Size(153, 32);
            TxtXacNhanMK.TabIndex = 1;
            // 
            // TxtMatKhauMoi
            // 
            TxtMatKhauMoi.Anchor = AnchorStyles.None;
            TxtMatKhauMoi.Location = new Point(206, 106);
            TxtMatKhauMoi.Margin = new Padding(3, 2, 3, 2);
            TxtMatKhauMoi.Multiline = true;
            TxtMatKhauMoi.Name = "TxtMatKhauMoi";
            TxtMatKhauMoi.Size = new Size(153, 32);
            TxtMatKhauMoi.TabIndex = 0;
            // 
            // DoiMK
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(972, 664);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "DoiMK";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DoiMK";
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Panel panel2;
        private Label label3;
        private Label label2;
        private Button button2;
        private Button BtnXacNhan;
        private Label label1;
        private TextBox TxtXacNhanMK;
        private TextBox TxtMatKhauMoi;
    }
}