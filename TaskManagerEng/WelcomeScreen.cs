using Microsoft.Data.SqlClient;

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
            string configPath = Path.Combine(AppContext.BaseDirectory, "connectionstring.local.txt");
            string connectionString;

            try
            {
                connectionString = File.ReadAllText(configPath).Trim();
            }
            catch (IOException)
            {
                MessageBox.Show($"Could not read the database configuration file: {configPath}", "Database configuration", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show($"Access to the database configuration file was denied: {configPath}", "Database configuration", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new ArgumentException();
                }

                _ = new SqlConnectionStringBuilder(connectionString);
            }
            catch (ArgumentException)
            {
                MessageBox.Show($"The database connection string in {configPath} is empty or invalid.", "Database configuration", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var dashboardScreen = new DashboardScreen(connectionString);
            dashboardScreen.ShowDialog();
        }
    }
}
