using Librarian_dashboard;
using member_dashboard;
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

namespace LMS_project
{
    public partial class Librarian_BookList_ : Form
    {
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";
        public Librarian_BookList_()
        {
            InitializeComponent();
            this.Load += Librarian_BookList__Load;

        }

        private void Librarian_BookList__Load(object sender, EventArgs e)
        {
            LoadDataIntoDataGridView();
        }
        private void LoadDataIntoDataGridView()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Replace "YourSelectQuery" with your actual SQL query
                    string query = "SELECT B.[Book id], B.[Book Name], A.[Author Name], P.[Publisher Name], G.[Genre Name], B.ISBN " +
                                   "FROM Book B " +
                                   "JOIN Author A ON B.[Author id] = A.[Author id] " +
                                   "JOIN Publisher P ON B.[Publisher id] = P.[Publisher id] " +
                                   "JOIN Genre G ON B.[Genre id] = G.[Genre id]";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Create a DataTable to hold the data
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);

                            // Bind the DataTable to the DataGridView
                            dataGridView1.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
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

        private void button4_Click(object sender, EventArgs e)
        {
            Librarian_BookList_ BookList = new Librarian_BookList_();
            BookList.Show();
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            librarianDashborad librarianForm = new librarianDashborad();
            librarianForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                login loginForm = new login();
                loginForm.Show();
                this.Close();
            }
        }
    }
}
