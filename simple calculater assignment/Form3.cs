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
    public partial class History : Form
    {
        public History(List<string> history)
        {
            InitializeComponent();
            this.Text = "History - Noor Ul Ain Zahid";

            foreach (string record in history)
            {
                listBoxHistory.Items.Add(record);
            }
        }
    }
}
