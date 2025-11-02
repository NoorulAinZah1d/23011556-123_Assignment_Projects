using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Management_system__Crud_
{
    public partial class ViewStudentsForm : Form
    {
        public ViewStudentsForm()
        {
            InitializeComponent();
        }

        private void ViewStudentsForm_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true; // ensure auto columns
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = AddStudentsForm.students;
            dataGridView1.Refresh();

            MessageBox.Show("Students count: " + AddStudentsForm.students.Count);
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
