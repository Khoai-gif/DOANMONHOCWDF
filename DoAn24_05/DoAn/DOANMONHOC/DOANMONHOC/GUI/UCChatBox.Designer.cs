namespace DOANMONHOC.GUI
{
    partial class UCChatBox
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
            rtbChat = new RichTextBox();
            btnGui = new Button();
            txtInput = new TextBox();
            SuspendLayout();
            // 
            // rtbChat
            // 
            rtbChat.Location = new Point(115, 31);
            rtbChat.Name = "rtbChat";
            rtbChat.Size = new Size(513, 261);
            rtbChat.TabIndex = 0;
            rtbChat.Text = "";
            // 
            // btnGui
            // 
            btnGui.Location = new Point(495, 324);
            btnGui.Name = "btnGui";
            btnGui.Size = new Size(133, 46);
            btnGui.TabIndex = 1;
            btnGui.Text = "Gửi";
            btnGui.UseVisualStyleBackColor = true;
            btnGui.Click += btnGui_Click;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(108, 324);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(240, 35);
            txtInput.TabIndex = 2;
            // 
            // UCChatBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtInput);
            Controls.Add(btnGui);
            Controls.Add(rtbChat);
            Margin = new Padding(3, 2, 3, 2);
            Name = "UCChatBox";
            Size = new Size(842, 492);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbChat;
        private Button btnGui;
        private TextBox txtInput;
    }
}
