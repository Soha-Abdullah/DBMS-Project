using Librarian_dashboard;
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

namespace member_dashboard
{
    public partial class issuedbooks : Form
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";
        public issuedbooks()
        {
            InitializeComponent();
            LoadDataIntoDataGridView();
        }
        

            private void button2_Click(object sender, EventArgs e)
        {
            memberDashboard f1 = new memberDashboard();
            f1.Show();
            this.Hide();
        }

        private void LoadDataIntoDataGridView()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT B.[Borrowing id], B.[Member id], M.[First Name], M.[Last Name], B.[Book id], Book.[Book Name] " +
                                   "FROM Borrowing B " +
                                   "INNER JOIN Member M ON B.[Member id] = M.[Member id] " +
                                   "INNER JOIN Book ON B.[Book id] = Book.[Book id]";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // Bind the DataTable to the DataGridView
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT RB.[Return id], RB.[Return date], RB.[Member id], M.[First Name], M.[Last Name], RB.[Book id], B.[Book Name] " +
                                   "FROM ReturnBook RB " +
                                   "INNER JOIN Member M ON RB.[Member id] = M.[Member id] " +
                                   "INNER JOIN Book B ON RB.[Book id] = B.[Book id]";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // Bind the DataTable to the DataGridView
                        dataGridView2.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    

        private void button3_Click(object sender, EventArgs e)
        {
            librarianDashborad librarianForm = new librarianDashborad();
            librarianForm.Show();
            this.Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
             DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
             if (result == DialogResult.Yes)
             {
                 login loginForm = new login();
                 loginForm.Show();
                 this.Close();
                }
            
        }

        private void button11_Click(object sender, EventArgs e)
        {
            addbook a1 = new addbook();
            a1.Show();
            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            RemoveBook r1 = new RemoveBook();
            r1.Show();
            this.Hide();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            IssueReturnBook r1 = new IssueReturnBook();
            r1.Show();
            this.Hide();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            libfine s1 = new libfine();
            s1.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            issuedbooks IssueBOOk = new issuedbooks();
            IssueBOOk.Show();
            this.Hide();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            libAvaliable l1 = new libAvaliable();
            l1.Show();
            this.Hide();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void issuedbooks_Load(object sender, EventArgs e)
        {

        }
    }
}
