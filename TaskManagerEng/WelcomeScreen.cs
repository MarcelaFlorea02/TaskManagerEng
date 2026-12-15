namespace TaskManagerEng
{
    public partial class WelcomeScreen : Form
    {
        public WelcomeScreen()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var dashboardScreen = new DashboardScreen();
            dashboardScreen.ShowDialog(); 
        }
    }
}
