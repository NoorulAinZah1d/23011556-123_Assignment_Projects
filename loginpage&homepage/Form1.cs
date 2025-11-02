namespace loginpage_homepage
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "admin" && password == "1234")
            {
                // Open HomePage and pass username
                Form2 home = new Form2(username);
                home.Show();
                this.Hide(); // hide LoginForm
            }
            else
            {
                MessageBox.Show("Invalid Username or Password!");
            }
        }
    }
}
