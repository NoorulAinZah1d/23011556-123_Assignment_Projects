namespace _23011556_123_Assignment_Projects
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnQuiz = new Button();
            btnLoginHome = new Button();
            btnCalculator = new Button();
            btnStudent = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(217, 55);
            label1.Name = "label1";
            label1.Size = new Size(339, 29);
            label1.TabIndex = 0;
            label1.Text = "Welcome to my Projects";
            // 
            // btnQuiz
            // 
            btnQuiz.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnQuiz.ForeColor = Color.DarkRed;
            btnQuiz.Location = new Point(277, 104);
            btnQuiz.Name = "btnQuiz";
            btnQuiz.Size = new Size(205, 56);
            btnQuiz.TabIndex = 1;
            btnQuiz.Text = "Quiz Application";
            btnQuiz.UseVisualStyleBackColor = true;
            btnQuiz.Click += btnQuiz_Click;
            // 
            // btnLoginHome
            // 
            btnLoginHome.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnLoginHome.ForeColor = Color.DarkRed;
            btnLoginHome.Location = new Point(277, 175);
            btnLoginHome.Name = "btnLoginHome";
            btnLoginHome.Size = new Size(205, 56);
            btnLoginHome.TabIndex = 2;
            btnLoginHome.Text = "Login & Homepage";
            btnLoginHome.UseVisualStyleBackColor = true;
            btnLoginHome.Click += btnLoginHome_Click;
            // 
            // btnCalculator
            // 
            btnCalculator.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnCalculator.ForeColor = Color.DarkRed;
            btnCalculator.Location = new Point(277, 246);
            btnCalculator.Name = "btnCalculator";
            btnCalculator.Size = new Size(205, 56);
            btnCalculator.TabIndex = 3;
            btnCalculator.Text = "Simple Calculator";
            btnCalculator.UseVisualStyleBackColor = true;
            btnCalculator.Click += btnCalculator_Click;
            // 
            // btnStudent
            // 
            btnStudent.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnStudent.ForeColor = Color.DarkRed;
            btnStudent.Location = new Point(277, 332);
            btnStudent.Name = "btnStudent";
            btnStudent.Size = new Size(205, 56);
            btnStudent.TabIndex = 4;
            btnStudent.Text = "Student Management";
            btnStudent.UseVisualStyleBackColor = true;
            btnStudent.Click += btnStudent_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStudent);
            Controls.Add(btnCalculator);
            Controls.Add(btnLoginHome);
            Controls.Add(btnQuiz);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnQuiz;
        private Button btnLoginHome;
        private Button btnCalculator;
        private Button btnStudent;
    }
}
