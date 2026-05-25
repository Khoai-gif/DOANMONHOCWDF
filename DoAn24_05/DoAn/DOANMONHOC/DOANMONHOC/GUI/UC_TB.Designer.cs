namespace DOANMONHOC.GUI
{
    partial class UC_TB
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
            DgvTb = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DgvTb).BeginInit();
            SuspendLayout();
            // 
            // DgvTb
            // 
            DgvTb.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvTb.Location = new Point(15, 12);
            DgvTb.Margin = new Padding(4);
            DgvTb.Name = "DgvTb";
            DgvTb.RowHeadersWidth = 51;
            DgvTb.Size = new Size(620, 255);
            DgvTb.TabIndex = 0;
            // 
            // UC_TB
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(DgvTb);
            Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "UC_TB";
            Size = new Size(655, 289);
            ((System.ComponentModel.ISupportInitialize)DgvTb).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView DgvTb;
    }
}
