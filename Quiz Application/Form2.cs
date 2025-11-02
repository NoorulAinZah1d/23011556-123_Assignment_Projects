using Quiz_Application;

namespace Quiz_Application
{
    public partial class Form2 : Form
    {
        string user;

        public Form2(string username)
        {
            InitializeComponent();
            user = username;
            lblWelcome.Text = "Welcome, " + user + "!";
        }

        private void QuizForm_Load(object sender, EventArgs e)
        {

            lblQ1.ForeColor = System.Drawing.Color.DarkBlue; // originality parameter
        }

       

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            int score = 0;

            if (rbtnQ1B.Checked) score++; // Islamabad
            if (rbtnQ2B.Checked) score++; // 4
            if (rbtnQ3A.Checked) score++; // C#
            if (rbtnQ4D.Checked) score++; // Blue
            if (rbtnQ5B.Checked) score++; // Monitor

            Form3 result = new Form3(user, score);
            result.Show();
            this.Hide();
        }
    }
}