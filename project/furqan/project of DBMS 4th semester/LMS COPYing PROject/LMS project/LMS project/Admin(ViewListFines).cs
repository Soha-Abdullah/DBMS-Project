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

namespace Admin_dashboard
{
    public partial class Admin_ViewListFines_ : Form
    {

        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";
        public Admin_ViewListFines_()
        {
            InitializeComponent();
        }

        private void Admin_ViewListFines__Load(object sender, EventArgs e)
        {
            PopulateDataGridView();
        }
        private void PopulateDataGridView()
        {
            try
            {
                // Create  GridDataTable 
                System.Data.DataTable dataTable = new System.Data.DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT Fine.[Member id], Member.[First Name], Member.[Last Name], Fine.Reason,Fine.Amount  " +
                                             "FROM Member " +
                                             "JOIN Fine ON Fine.[Member id] = Member.[Member id] " +
                                             "FULL JOIN Borrowing ON Fine.[borrowing id] = Borrowing.[Borrowing id] ";
                                             
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(dataTable);
                    }
                }
                // Set the DataGridView's DataSource to the DataTable
                dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void Panel17_Paint(object sender, PaintEventArgs e)
        {
        }

        private void Button4_Click(object sender, EventArgs e)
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

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {
                    }

        private void Panel1_Paint(object sender, PaintEventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
        {
            Add_librarian LibrarianForm = new Add_librarian();
            LibrarianForm.Show();
            this.Hide();
        }
    }
}
