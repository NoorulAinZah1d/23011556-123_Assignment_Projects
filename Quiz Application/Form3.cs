using System;
using System.Windows.Forms;

namespace Quiz_Application
{
    public partial class Form3 : Form
    {
        private string username;
        private int score;

        public Form3(string user, int marks)
        {
            InitializeComponent();
            username = user;
            score = marks;
           
        }

        private void ResultForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = "Congratulations, " + username + "!";
            lblScore.Text = "Your Score: " + score + " out of 5";
        }



        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }

       // private void typeResultForm_Load(object sender, EventArgs e)
        //{

        //}
    }
}