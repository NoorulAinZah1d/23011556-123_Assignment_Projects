namespace Student_Management_system__Crud_
{
    public partial class Loginform : Form
    {
        public Loginform()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string username = textusername.Text;
            string password = textpass.Text;
            if (username == "admin" && password == "1234")
            {
                Dashboardform dash = new Dashboardform();
                dash.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password!", "Error");
            }

        }
    }
}
