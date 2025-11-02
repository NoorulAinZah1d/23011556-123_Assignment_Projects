using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace simple_calculater_assignment
{
    public partial class Calculator : Form
    {
        // Variables
        private string user;
        private List<string> history = new List<string>();

        // Constructor (receives username from login form)
        public Calculator(string username)
        {
            InitializeComponent();
            user = username;
            this.Text = "Calculator - Noor Ul Ain Zahid";
        }

        // --- Buttons Events ---
    private void btnAdd_Click_1(object sender, EventArgs e)
        {
            PerformCalculation("+");
        }

        private void btnSubtract_Click_1(object sender, EventArgs e)
        {
            PerformCalculation("-");
        }

        private void btnMultiply_Click_1(object sender, EventArgs e)
        {
            PerformCalculation("*");
        }

        private void btnDivide_Click_1(object sender, EventArgs e)
        {
            PerformCalculation("/");
        }

        private void btnShowHistory_Click_1(object sender, EventArgs e)
        {
            History historyForm = new History(history);
            historyForm.Show();
        }




        private void btnDivide_Click(object sender, EventArgs e)
        {
            PerformCalculation("/");
        }

        private void btnShowHistory_Click(object sender, EventArgs e)
        {
            History historyForm = new History(history);
            historyForm.Show();
        }

        // --- Main Calculation Function ---
        private void PerformCalculation(string operation)
        {
            // Validate inputs
            if (!double.TryParse(textBox1.Text, out double num1) ||
                !double.TryParse(textBox2.Text, out double num2))
            {
                MessageBox.Show("Please enter valid numbers!");
                return;
            }

            double result = 0;

            switch (operation)
            {
                case "+": result = num1 + num2; break;
                case "-": result = num1 - num2; break;
                case "*": result = num1 * num2; break;
                case "/":
                    if (num2 == 0)
                    {
                        MessageBox.Show("Cannot divide by zero!");
                        return;
                    }
                    result = num1 / num2;
                    break;
            }

            string record = $"{num1} {operation} {num2} = {result}";
            history.Add(record);

            MessageBox.Show(record, "Result");
        }

    
    }
}