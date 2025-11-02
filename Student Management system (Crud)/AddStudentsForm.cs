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
    public partial class AddStudentsForm : Form
    {
        public static List<Student> students = new List<Student>();

        public AddStudentsForm()
        {
            InitializeComponent();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string age = textBox2.Text;
            string studentClass = textBox3.Text;

            Student s = new Student();
            s.Name = name;
            s.Age = age;
            s.Class = studentClass;
            // to add in list
            
            students.Add(s);



            MessageBox.Show("Student Added Successfully!\n\n" +
                "Name: " + name + "\n" +
                "Age: " + age + "\n" +
                "Class: " + studentClass,
                "Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }
    }
}
