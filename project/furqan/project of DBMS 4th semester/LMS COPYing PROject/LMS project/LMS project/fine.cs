using LMS_project;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace member_dashboard
{
    public partial class fine : Form
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";
        public fine()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            memberDashboard f1 = new memberDashboard();
            f1.Show();
            this.Hide();
        }

        private void LoadFines(int memberId)
        {
            
        }

        private void fine_Load(object sender, EventArgs e)
        {
            // Get the logged-in username (replace this with your actual method of getting the username)
            string loggedInUsername = "GetLoggedInUsernameMethod";

            // SQL query to retrieve specific columns for the specific user
            string query = "SELECT B.[Book Name], F.Reason, F.Amount " +
                           "FROM fine F " +
                           "JOIN Book B ON F.[Book id] = B.[Book id] " +
                           "WHERE F.[Member id] = (SELECT [Member id] FROM Login WHERE username = @Username)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", loggedInUsername);

                    // Create a DataTable to store the results of the query
                    DataTable dataTable = new DataTable();

                    // Use a DataAdapter to fill the DataTable
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }

                    // Bind the DataTable to your DataGridView
                    dataGridView1.DataSource = dataTable;
                }
            }
        }


        private void button4_Click(object sender, EventArgs e)
        {
            memberDashboard f1 = new memberDashboard();
            f1.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

         
            if (result == DialogResult.Yes)
            {
                
                login loginForm = new login();
                loginForm.Show();

               
                this.Close(); 
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
