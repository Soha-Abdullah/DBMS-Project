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

namespace Librarian_dashboard
{
    public partial class RemoveBook : Form
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";
        public RemoveBook()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            librarianDashborad a1 = new librarianDashborad();
            a1.Show();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            librarianDashborad a1 = new librarianDashborad();
            a1.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            librarianDashborad librarianForm = new librarianDashborad();


            librarianForm.Show();


            this.Hide();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


            if (result == DialogResult.Yes)
            {

                login loginForm = new login();
                loginForm.Show();


                this.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Check if the book exists
                    if (!IsBookExists(connection, int.Parse(textBox2.Text)))
                    {
                        MessageBox.Show("Book not found. Deletion failed.");
                        return; // Exit the method without proceeding further
                    }

                    // Check if the book is currently borrowed
                    if (IsBookBorrowed(connection, int.Parse(textBox2.Text)))
                    {
                        MessageBox.Show("Cannot delete the book as it is currently borrowed.");
                        return; // Exit the method without proceeding further
                    }

                    using (SqlCommand command = new SqlCommand("RemoveBook", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@BookID", int.Parse(textBox2.Text));

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Deletion failed. Please try again.");

                            ClearForm();
                            // You may want to refresh the book list or perform other actions after removal
                        }
                        else
                        {
                            MessageBox.Show("Book successfully removed!");
                            ClearForm();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private bool IsBookExists(SqlConnection connection, int bookID)
        {
            using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Book WHERE [Book ID] = @BookID", connection))
            {
                command.Parameters.AddWithValue("@BookID", bookID);

                int count = (int)command.ExecuteScalar();

                // If count is greater than 0, the book exists
                return count > 0;
            }
        }



        private bool IsBookBorrowed(SqlConnection connection, int bookID)
        {
            using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Borrowing WHERE [Book id] = @BookID", connection))
            {
                command.Parameters.AddWithValue("@BookID", bookID);

                int count = (int)command.ExecuteScalar();

                // If count is greater than 0, the book is currently borrowed
                return count > 0;
            }
        }
        private void ClearForm()
        {
            
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            txtBookName.Text = string.Empty;
            txtAuthorName.Text = string.Empty;
            txtIsbn.Text = string.Empty;
            txtGenre.Text = string.Empty;
        }


        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Check if the input is a valid integer
                if (!int.TryParse(textBox2.Text, out int bookIDToView))
                {
                    MessageBox.Show("Please enter a valid Book ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("ViewBookDetails", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@BookID", bookIDToView);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Assuming your database fields are named as follows, adjust as needed
                                txtBookName.Text = reader["Book Name"].ToString();
                                txtAuthorName.Text = reader["Author Name"].ToString();
                                textBox1.Text = reader["Publisher Name"].ToString(); // Assuming textBox2 is for PublisherName
                                txtIsbn.Text = reader["ISBN"].ToString();
                                txtGenre.Text = reader["Genre Name"].ToString();
                                // Display other details as needed
                            }
                            else
                            {
                                MessageBox.Show("Book not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                ClearForm();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
