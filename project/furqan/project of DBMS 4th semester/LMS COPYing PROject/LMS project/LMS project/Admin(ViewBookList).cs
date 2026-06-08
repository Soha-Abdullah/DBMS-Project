using LMS_project;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Admin_dashboard
{
    public partial class Admin_ViewBookList_ : Form
    {
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";

        public Admin_ViewBookList_()
        {
            InitializeComponent();

            this.Load += Admin_ViewBookList__Load;
        }

        private void Admin_ViewBookList__Load(object sender, EventArgs e)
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


        private void Button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                login loginForm = new login();
                loginForm.Show();
                this.Close();
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            AdminDashboard AdminForm = new AdminDashboard();
            AdminForm.Show();
            this.Hide();
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void Button13_Click(object sender, EventArgs e)
        {

        }

        private void Admin_ViewBookList__Load_1(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            Member A1 = new Member();
            A1.Show();
            this.Hide();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Admin_ViewListFines_ f2 = new Admin_ViewListFines_();
            f2.Show();
            this.Hide();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Admin_ViewBookList_ f3 = new Admin_ViewBookList_();
            f3.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_librarian LibrarianForm = new Add_librarian();
            LibrarianForm.Show();
            this.Hide();
        }
    }
}
