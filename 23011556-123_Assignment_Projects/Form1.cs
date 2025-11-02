namespace _23011556_123_Assignment_Projects
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnQuiz_Click(object sender, EventArgs e)
        {
            // This goes up two folders (to the repo root), then down to the project's executable.
            System.Diagnostics.Process.Start(@"""C:\Users\nooru\source\repos\Quiz Application\Quiz Application\bin\Debug\net8.0-windows\Quiz Application.exe""");
        }

        private void btnLoginHome_Click(object sender, EventArgs e)
        {
            // This goes up two folders (to the repo root), then down to the project's solution file.
            System.Diagnostics.Process.Start(@"""C:\Users\nooru\source\repos\loginpage&homepage\loginpage&homepage\bin\Debug\net8.0-windows\loginpage&homepage.exe""");
        }

        private void btnCalculator_Click(object sender, EventArgs e)
        {
            // This goes up two folders (to the repo root), then down to the project's solution file.
            System.Diagnostics.Process.Start(@"""C:\Users\nooru\source\repos\simple calculater assignment\simple calculater assignment\bin\Debug\net8.0-windows\simple calculater assignment.exe""");
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            // This goes up two folders (to the repo root), then down to the project's solution file.
            System.Diagnostics.Process.Start(@"""C:\Users\nooru\source\repos\Student Management system (Crud)\Student Management system (Crud)\bin\Debug\net8.0-windows\Student Management system (Crud).exe""");
        }
    }
}
