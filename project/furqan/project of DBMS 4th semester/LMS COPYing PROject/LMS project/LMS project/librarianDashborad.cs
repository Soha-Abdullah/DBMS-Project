using Admin_dashboard;
using LMS_project;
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

namespace Librarian_dashboard
{
    public partial class librarianDashborad : Form
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";
        public librarianDashborad()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Display total number of Borrowing book
            int totalBorrowings = GetTotalBorrowings();
            label6.Text = totalBorrowings.ToString();

            // Display total number of Return book
            int totalReturnedBooks = GetTotalReturnedBooks();
            label7.Text =totalReturnedBooks.ToString();

            // Display total number of members 
            int totalMembers = GetTotalMembers();
            label8.Text =totalMembers.ToString();

            //display total fines in Admin deshboard
            decimal totalAmount = GetTotalFineAmount();
            label9.Text = "RS " + totalAmount.ToString();
        }

        private void Button17_Click(object sender, EventArgs e)
        {
            ReturnBookList r1 = new ReturnBookList();
            r1.Show();
            this.Hide();
        }

        private void TableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Button11_Click(object sender, EventArgs e)
        {
            addbook a1 = new addbook();
            a1.Show();
            this.Hide();
        }

        private void Button12_Click(object sender, EventArgs e)
        {
            RemoveBook r1 = new RemoveBook();
            r1.Show();
            this.Hide();
        }

        private void Button13_Click(object sender, EventArgs e)
        {
            suspend s1 = new suspend();
            s1.Show();
            this.Hide();
        }

        private void Button15_Click(object sender, EventArgs e)
        {
            libfine s1 = new libfine();
            s1.Show();
            this.Hide();
        }

        private void Button14_Click(object sender, EventArgs e)
        {
            IssueReturnBook r1 = new IssueReturnBook();
            r1.Show();
            this.Hide();
        }

        private void Button16_Click(object sender, EventArgs e)
        {
            libAvaliable l1 = new libAvaliable();
            l1.Show();
            this.Hide();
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

        }

        private void Label4_Click(object sender, EventArgs e)
        {

        }

        private void Panel3_Paint(object sender, PaintEventArgs e)
        {

        }
        private int GetTotalBorrowings()
        {
            int totalBorrowings = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Borrowing";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    totalBorrowings = (int)command.ExecuteScalar();
                }
            }
            return totalBorrowings;
        }

        private void Label6_Click(object sender, EventArgs e)
        {

        }
        private int GetTotalReturnedBooks()
        {
            int totalReturnedBooks = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM ReturnBook";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    totalReturnedBooks = (int)command.ExecuteScalar();
                }
            }
            return totalReturnedBooks;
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
                    totalMembers = (int)command.ExecuteScalar();
                }
            }
            return totalMembers;
        }

        private int GetTotalBooks()
        {
            int totalBooks = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Book";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    totalBooks = (int)command.ExecuteScalar();
                }
            }
            return totalBooks;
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
                    object result = command.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        totalAmount = Convert.ToDecimal(result);
                    }
                }
            }
            return totalAmount;
        }


        private void Panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Label7_Click(object sender, EventArgs e)
        {

        }

        private void Panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Label8_Click(object sender, EventArgs e)
        {

        }

        private void Label9_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            issuedbooks IssueBOOk = new issuedbooks();
            IssueBOOk.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Librarian_BookList_ BookList = new Librarian_BookList_();
            BookList.Show();
            this.Hide();

        }
    }
}
