using MySql.Data.MySqlClient;
using BCrypt.Net;

namespace PoS
{
    public partial class loginPage : Form
    {
        public loginPage()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public static MySqlConnection GetConnection()
        {
            string connectionString = "server=localhost;database=pos_db;user=root;password=;";
            return new MySqlConnection(connectionString);
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }
            else
            {
                using (MySqlConnection connection = GetConnection())
                {
                    try
                    {
                        connection.Open();
                        string query = "SELECT password FROM cashier WHERE username = @username";
                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@username", username);
                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string hashedPassword = reader["password"].ToString();
                                    if (BCrypt.Net.BCrypt.Verify(password, hashedPassword))
                                    {
                                        MessageBox.Show("Login successful!");
                                        DashboardPage dashboard = new DashboardPage(username);
                                        dashboard.Show();
                                        this.Hide();
                                    }
                                    else
                                    {
                                        MessageBox.Show("Invalid username or password.");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Invalid username or password.");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}");
                    }
                }
            }
        }
    }
}
