namespace DOANMONHOC.GUI
{
    partial class UC_HSD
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
            DvgHSD = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DvgHSD).BeginInit();
            SuspendLayout();
            // 
            // DvgHSD
            // 
            DvgHSD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DvgHSD.Location = new Point(17, 10);
            DvgHSD.Margin = new Padding(3, 2, 3, 2);
            DvgHSD.Name = "DvgHSD";
            DvgHSD.RowHeadersWidth = 51;
            DvgHSD.Size = new Size(509, 226);
            DvgHSD.TabIndex = 22;
            // 
            // UC_HSD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(DvgHSD);
            Margin = new Padding(3, 2, 3, 2);
            Name = "UC_HSD";
            Size = new Size(563, 254);
            ((System.ComponentModel.ISupportInitialize)DvgHSD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView DvgHSD;
    }
}
