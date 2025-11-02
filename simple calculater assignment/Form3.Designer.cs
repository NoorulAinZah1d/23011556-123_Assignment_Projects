namespace simple_calculater_assignment
{
    partial class History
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
            listBoxHistory = new ListBox();
            SuspendLayout();
            // 
            // listBoxHistory
            // 
            listBoxHistory.BackColor = SystemColors.ActiveCaption;
            listBoxHistory.FormattingEnabled = true;
            listBoxHistory.Location = new Point(257, 102);
            listBoxHistory.Name = "listBoxHistory";
            listBoxHistory.Size = new Size(216, 164);
            listBoxHistory.TabIndex = 0;
            // 
            // History
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(listBoxHistory);
            Name = "History";
            Text = "History";
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBoxHistory;
    }
}