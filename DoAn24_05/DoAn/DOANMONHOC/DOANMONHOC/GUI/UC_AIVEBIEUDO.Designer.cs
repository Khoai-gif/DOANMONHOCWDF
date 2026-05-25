namespace DOANMONHOC.GUI
{
    partial class UC_AIVEBIEUDO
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
            LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_AIVEBIEUDO));
            LiveChartsCore.Drawing.Padding padding1 = new LiveChartsCore.Drawing.Padding();
            LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
            LiveChartsCore.Drawing.Padding padding2 = new LiveChartsCore.Drawing.Padding();
            TxtNhapDL = new TextBox();
            BtnGui = new Button();
            BtnQuayLai = new Button();
            cartesianChart1 = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            lstBoxChat = new ListBox();
            SuspendLayout();
            // 
            // TxtNhapDL
            // 
            TxtNhapDL.Location = new Point(170, 641);
            TxtNhapDL.Multiline = true;
            TxtNhapDL.Name = "TxtNhapDL";
            TxtNhapDL.Size = new Size(1150, 204);
            TxtNhapDL.TabIndex = 1;
            // 
            // BtnGui
            // 
            BtnGui.Location = new Point(170, 885);
            BtnGui.Name = "BtnGui";
            BtnGui.Size = new Size(208, 43);
            BtnGui.TabIndex = 2;
            BtnGui.Text = "Gửi";
            BtnGui.UseVisualStyleBackColor = true;
            BtnGui.Click += BtnGui_Click;
            // 
            // BtnQuayLai
            // 
            BtnQuayLai.Location = new Point(1112, 885);
            BtnQuayLai.Name = "BtnQuayLai";
            BtnQuayLai.Size = new Size(208, 43);
            BtnQuayLai.TabIndex = 3;
            BtnQuayLai.Text = "Quay lại";
            BtnQuayLai.UseVisualStyleBackColor = true;
            BtnQuayLai.Click += BtnQuayLai_Click;
            // 
            // cartesianChart1
            // 
            cartesianChart1.AutoUpdateEnabled = true;
            cartesianChart1.ChartTheme = null;
            skDefaultLegend1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
            skDefaultLegend1.Content = null;
            skDefaultLegend1.IsValid = false;
            skDefaultLegend1.Opacity = 1F;
            padding1.Bottom = 0F;
            padding1.Left = 0F;
            padding1.Right = 0F;
            padding1.Top = 0F;
            skDefaultLegend1.Padding = padding1;
            skDefaultLegend1.RemoveOnCompleted = false;
            skDefaultLegend1.RotateTransform = 0F;
            skDefaultLegend1.X = 0F;
            skDefaultLegend1.Y = 0F;
            cartesianChart1.Legend = skDefaultLegend1;
            cartesianChart1.Location = new Point(170, 100);
            cartesianChart1.MatchAxesScreenDataRatio = false;
            cartesianChart1.Name = "cartesianChart1";
            cartesianChart1.Size = new Size(1150, 500);
            cartesianChart1.TabIndex = 4;
            skDefaultTooltip1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
            skDefaultTooltip1.Content = null;
            skDefaultTooltip1.IsValid = false;
            skDefaultTooltip1.Opacity = 1F;
            padding2.Bottom = 0F;
            padding2.Left = 0F;
            padding2.Right = 0F;
            padding2.Top = 0F;
            skDefaultTooltip1.Padding = padding2;
            skDefaultTooltip1.RemoveOnCompleted = false;
            skDefaultTooltip1.RotateTransform = 0F;
            skDefaultTooltip1.Wedge = 10;
            skDefaultTooltip1.X = 0F;
            skDefaultTooltip1.Y = 0F;
            cartesianChart1.Tooltip = skDefaultTooltip1;
            cartesianChart1.TooltipFindingStrategy = LiveChartsCore.Measure.TooltipFindingStrategy.Automatic;
            cartesianChart1.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
            cartesianChart1.Visible = false;
            // 
            // lstBoxChat
            // 
            lstBoxChat.Dock = DockStyle.Fill;
            lstBoxChat.FormattingEnabled = true;
            lstBoxChat.Location = new Point(0, 0);
            lstBoxChat.Name = "lstBoxChat";
            lstBoxChat.Size = new Size(1510, 1000);
            lstBoxChat.TabIndex = 0;
            // 
            // UC_AIVEBIEUDO
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cartesianChart1);
            Controls.Add(BtnQuayLai);
            Controls.Add(BtnGui);
            Controls.Add(TxtNhapDL);
            Controls.Add(lstBoxChat);
            Name = "UC_AIVEBIEUDO";
            Size = new Size(1510, 1000);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox TxtNhapDL;
        private Button BtnGui;
        private Button BtnQuayLai;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChart1;
        private ListBox lstBoxChat;
    }
}
