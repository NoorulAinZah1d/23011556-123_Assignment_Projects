namespace Quiz_Application
{
    partial class Form3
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
            lblUser = new Label();
            lblScore = new Label();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Showcard Gothic", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblUser.ForeColor = Color.Maroon;
            lblUser.Location = new Point(184, 76);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(380, 35);
            lblUser.TabIndex = 0;
            lblUser.Text = "Congratulations, User";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.White;
            lblScore.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblScore.ForeColor = Color.Maroon;
            lblScore.Location = new Point(235, 160);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(271, 32);
            lblScore.TabIndex = 1;
            lblScore.Text = "Your Score: X out of 5";
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.Maroon;
            btnLogout.Location = new Point(308, 235);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(109, 49);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click_1;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(lblScore);
            Controls.Add(lblUser);
            Name = "Form3";
            Text = "Resut form";
            Load += typeResultForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUser;
        private Label lblScore;
        private Button btnLogout;
    }
}