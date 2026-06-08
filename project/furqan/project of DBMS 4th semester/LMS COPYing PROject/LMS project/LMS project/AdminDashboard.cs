using LMS_project;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Admin_dashboard
{
    public partial class AdminDashboard : Form
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";
        public AdminDashboard()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Button12_Click(object sender, EventArgs e)
        {
            Member m1 = new Member();
            m1.Show();
            this.Hide();
        }

        private void Panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //display total number of Members in admin deshboard
            int totalMembers = GetTotalMembers();
            label1.Text =totalMembers.ToString();

            //display total number of librarian in admin deshboard
            int totalLibrarians = GetTotalLibrarians();
            label2.Text =totalLibrarians.ToString();

            //display total fines in Admin deshboard
            decimal totalAmount = GetTotalFineAmount();
            label6.Text = "RS " + totalAmount.ToString(); 

            //Display total number of lost books 
            int lostBookCount = GetLostBookCount();
            label7.Text =lostBookCount.ToString();
        }

        private void Button16_Click(object sender, EventArgs e)
        {
            Admin_ViewBookList_ f3 = new Admin_ViewBookList_();
            f3.Show();
            this.Hide();
        }

        private void Button11_Click(object sender, EventArgs e)
        {
            Add_librarian l1 = new Add_librarian();
            l1.Show();
            this.Hide();
        }

        private void Button13_Click(object sender, EventArgs e)
        {
            Admin_Fines_ f1 = new Admin_Fines_();
            f1.Show();
            this.Hide();
        }

        private void Button14_Click(object sender, EventArgs e)
        {
            Admin_ViewListFines_ f2 = new Admin_ViewListFines_();
            f2.Show();
            this.Hide();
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

        private void Button1_Click(object sender, EventArgs e)
        {
            AdminDashboard AdminForm = new AdminDashboard();
            AdminForm.Show();
            this.Hide();
        }

        private int GetTotalMembers()
        {
            int totalMembers = 0;

            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
              
                string query = "SELECT COUNT(*) FROM Member";

                
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    
                    connection.Open();

                    // Execute the command and get the result
                    totalMembers = (int)command.ExecuteScalar();
                }
            }

           
            return totalMembers;
        }
        private int GetTotalLibrarians()
        {
            int totalLibrarians = 0;

            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
               
                string query = "SELECT COUNT(*) FROM Librarian";

             
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                  
                    connection.Open();
                    // Execute the command and get the result
                    totalLibrarians = (int)command.ExecuteScalar();
                    connection.Close();
                }
            }

         
            return totalLibrarians;
        }

        private decimal GetTotalFineAmount()
        {
            decimal totalAmount = 0;

          
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
               
                string query = "SELECT SUM(Amount) FROM Fine";

               
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    
                    connection.Open();

                    // Execute the command and get the result
                    object result = command.ExecuteScalar();

                    // Check if the result is not DBNull and convert to decimal
                    if (result != DBNull.Value)
                    {
                        totalAmount = Convert.ToDecimal(result);
                    }
                }
            }

           
            return totalAmount;
        }

        private int GetLostBookCount()
        {
            int lostBookCount = 0;

            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                
                string query = "SELECT COUNT(*) FROM Fine WHERE Reason = 'Lost Book'";

               
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    
                    connection.Open();

                    // Execute the command and get the result
                    lostBookCount = (int)command.ExecuteScalar();
                }
            }

           
            return lostBookCount;
        }

        private void Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void Panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Label6_Click(object sender, EventArgs e)
        {

        }

        private void Panel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Panel14_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Label7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Add_librarian LibrarianForm = new Add_librarian();
            LibrarianForm.Show();
            this.Hide();
        }
    }
}