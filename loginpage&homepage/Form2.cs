using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace loginpage_homepage
{
    public partial class Form2 : Form
    {
        public Form2(string user)
        {
            InitializeComponent();
            //username = user;
            //lblWelcome.Text = "Welcome," + username + "!";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close(); // Close HomePage
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Profile Page (Coming Soon!)");
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Settings Page (Coming Soon!)");
        }
    }
}
