namespace DOANMONHOC.GUI
{
    partial class UC_NhanDien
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
            picHinhAnh = new PictureBox();
            flpAnhs = new FlowLayoutPanel();
            btnNhanDien = new Button();
            btnBatCam = new Button();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            SuspendLayout();
            // 
            // picHinhAnh
            // 
            picHinhAnh.BorderStyle = BorderStyle.FixedSingle;
            picHinhAnh.Location = new Point(813, 104);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(481, 309);
            picHinhAnh.TabIndex = 15;
            picHinhAnh.TabStop = false;
            // 
            // flpAnhs
            // 
            flpAnhs.BorderStyle = BorderStyle.FixedSingle;
            flpAnhs.Location = new Point(282, 104);
            flpAnhs.Name = "flpAnhs";
            flpAnhs.Size = new Size(445, 309);
            flpAnhs.TabIndex = 14;
            // 
            // btnNhanDien
            // 
            btnNhanDien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNhanDien.Location = new Point(1159, 453);
            btnNhanDien.Name = "btnNhanDien";
            btnNhanDien.Size = new Size(135, 72);
            btnNhanDien.TabIndex = 13;
            btnNhanDien.Text = "Nhận diện";
            btnNhanDien.UseVisualStyleBackColor = true;
            btnNhanDien.Click += BtnNhanDien_Click_1;
            // 
            // btnBatCam
            // 
            btnBatCam.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBatCam.Location = new Point(282, 464);
            btnBatCam.Name = "btnBatCam";
            btnBatCam.Size = new Size(112, 72);
            btnBatCam.TabIndex = 11;
            btnBatCam.Text = "Bật camera";
            btnBatCam.UseVisualStyleBackColor = true;
            btnBatCam.Click += BtnBatCam_Click;
            // 
            // UC_NhanDien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(picHinhAnh);
            Controls.Add(flpAnhs);
            Controls.Add(btnNhanDien);
            Controls.Add(btnBatCam);
            Name = "UC_NhanDien";
            Size = new Size(1538, 702);
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picHinhAnh;
        private FlowLayoutPanel flpAnhs;
        private Button btnNhanDien;
        private Button btnBatCam;
    }
}
