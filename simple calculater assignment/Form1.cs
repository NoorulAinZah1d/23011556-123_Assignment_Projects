namespace simple_calculater_assignment
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            this.Text = "Login - Noor Ul Ain Zahid";
        }

        

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter your username!");
                return;
            }

            // Open Calculator Form and send username
            Calculator calcForm = new Calculator(username);
            calcForm.Show();
            this.Hide();
        }
    }
}
