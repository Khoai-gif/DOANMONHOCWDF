namespace DOANMONHOC.GUI
{
    partial class UC_DanhSachDonThuoc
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
            DvgDonThuoc = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DvgDonThuoc).BeginInit();
            SuspendLayout();
            // 
            // DvgDonThuoc
            // 
            DvgDonThuoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DvgDonThuoc.Dock = DockStyle.Fill;
            DvgDonThuoc.Location = new Point(0, 0);
            DvgDonThuoc.Name = "DvgDonThuoc";
            DvgDonThuoc.RowHeadersWidth = 51;
            DvgDonThuoc.Size = new Size(1090, 594);
            DvgDonThuoc.TabIndex = 1;
            // 
            // UC_DanhSachDonThuoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(DvgDonThuoc);
            Name = "UC_DanhSachDonThuoc";
            Size = new Size(1090, 594);
            ((System.ComponentModel.ISupportInitialize)DvgDonThuoc).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public DataGridView DvgDonThuoc;
    }
}
