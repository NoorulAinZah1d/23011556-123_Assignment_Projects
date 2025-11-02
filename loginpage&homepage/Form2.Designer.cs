namespace loginpage_homepage
{
    partial class Form2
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
            lblWelcome = new Label();
            btnProfile = new Button();
            btnSettings = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Showcard Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(274, 68);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(219, 29);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome , Noor";
            // 
            // btnProfile
            // 
            btnProfile.BackColor = SystemColors.ActiveCaptionText;
            btnProfile.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnProfile.ForeColor = SystemColors.ButtonHighlight;
            btnProfile.Location = new Point(316, 132);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(116, 39);
            btnProfile.TabIndex = 1;
            btnProfile.Text = "Profile";
            btnProfile.UseVisualStyleBackColor = false;
            btnProfile.Click += btnProfile_Click;
            // 
            // btnSettings
            // 
            btnSettings.BackColor = SystemColors.ActiveCaptionText;
            btnSettings.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSettings.ForeColor = SystemColors.ButtonHighlight;
            btnSettings.Location = new Point(316, 202);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(116, 39);
            btnSettings.TabIndex = 2;
            btnSettings.Text = "Settings";
            btnSettings.UseVisualStyleBackColor = false;
            btnSettings.Click += btnSettings_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = SystemColors.ActiveCaptionText;
            btnLogout.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.ButtonHighlight;
            btnLogout.Location = new Point(316, 271);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(116, 39);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonShadow;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnSettings);
            Controls.Add(btnProfile);
            Controls.Add(lblWelcome);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnProfile;
        private Button btnSettings;
        private Button btnLogout;
    }
}