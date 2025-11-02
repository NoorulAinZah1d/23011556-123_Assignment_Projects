namespace Student_Management_system__Crud_
{
    partial class AddStudentsForm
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
            lblname = new Label();
            lblage = new Label();
            lblclass = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            btnsave = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblname.Location = new Point(252, 123);
            lblname.Name = "lblname";
            lblname.Size = new Size(51, 19);
            lblname.TabIndex = 0;
            lblname.Text = "Name";
            // 
            // lblage
            // 
            lblage.AutoSize = true;
            lblage.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblage.Location = new Point(254, 189);
            lblage.Name = "lblage";
            lblage.Size = new Size(37, 19);
            lblage.TabIndex = 1;
            lblage.Text = "Age";
            // 
            // lblclass
            // 
            lblclass.AutoSize = true;
            lblclass.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblclass.Location = new Point(254, 255);
            lblclass.Name = "lblclass";
            lblclass.Size = new Size(49, 19);
            lblclass.TabIndex = 2;
            lblclass.Text = "Class";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(376, 123);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(376, 181);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 4;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(376, 247);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 5;
            // 
            // btnsave
            // 
            btnsave.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsave.ForeColor = Color.Firebrick;
            btnsave.Location = new Point(298, 309);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(115, 44);
            btnsave.TabIndex = 6;
            btnsave.Text = "Save";
            btnsave.UseVisualStyleBackColor = true;
            btnsave.Click += btnsave_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Algerian", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(272, 61);
            label4.Name = "label4";
            label4.Size = new Size(183, 20);
            label4.TabIndex = 7;
            label4.Text = "Add Students Here";
            // 
            // AddStudentsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(btnsave);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lblclass);
            Controls.Add(lblage);
            Controls.Add(lblname);
            Name = "AddStudentsForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button button1;
        private Label label4;
        private Label lblname;
        private Label lblage;
        private Label lblclass;
        private Button btnsave;
    }
}