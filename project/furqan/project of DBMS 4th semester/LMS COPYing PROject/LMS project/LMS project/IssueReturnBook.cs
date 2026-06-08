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
    public partial class IssueReturnBook : Form
    {
              
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";
        public IssueReturnBook()
        {
            InitializeComponent();
        }
        public void BorrowBook(int memberID, string firstName, string lastName, string genreName, string authorName, string ISBN, DateTime borrowDate, DateTime returnDate)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("BorrowBook", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MemberID", memberID);
                        command.Parameters.AddWithValue("@FirstName", firstName);
                        command.Parameters.AddWithValue("@LastName", lastName);
                        command.Parameters.AddWithValue("@GenreName", genreName);
                        command.Parameters.AddWithValue("@AuthorName", authorName);
                        command.Parameters.AddWithValue("@ISBN", ISBN);
                        command.Parameters.AddWithValue("@BorrowDate", borrowDate);
                        command.Parameters.AddWithValue("@ReturnDate", returnDate);

                        SqlDataReader reader = command.ExecuteReader();

                        DateTime selectedDate = dateTimePicker1.Value;
                        if (selectedDate.Date != DateTime.Now.Date)
                        {
                            MessageBox.Show("Issue date must be today.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dateTimePicker1.Value = DateTime.Now;
                            return;
                        }


                        if (reader.Read())
                        {
                            string resultMessage = reader["Result"].ToString();
                            MessageBox.Show(resultMessage, "Borrow Book Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("An unexpected error occurred.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            memberDashboard f3 = new memberDashboard();
            f3.Show();
            Visible = false;
        }

        private void Button1_Click(object sender, EventArgs e)
        {

        }

        private void Button2_Click(object sender, EventArgs e)
        {
            int memberID = Convert.ToInt32(textBox3.Text);
            string firstName = textBox1.Text;
            string lastName = textBox2.Text;
            string genreName = textBox7.Text;
            string authorName = textBox5.Text;
            string ISBN = textBox6.Text;
            DateTime borrowDate = DateTime.Now;
            DateTime returnDate = DateTime.Now.AddDays(14);




            if (ValidateMember(memberID, firstName, lastName))
            {
                BorrowBook(memberID, firstName, lastName, genreName, authorName, ISBN, borrowDate, returnDate);
            }
            else
            {
                MessageBox.Show("Member information does not match criteria. Cannot borrow the book.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateMember(int memberID, string firstName, string lastName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Member WHERE [Member ID] = @MemberID AND [First Name] = @FirstName AND [Last Name] = @LastName", connection))
                    {
                        command.Parameters.AddWithValue("@MemberID", memberID);
                        command.Parameters.AddWithValue("@FirstName", firstName);
                        command.Parameters.AddWithValue("@LastName", lastName);

                        int count = (int)command.ExecuteScalar();

                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error validating member: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        private void IssueReturnBook_Load(object sender, EventArgs e)
        {

        }

        private void Button5_Click(object sender, EventArgs e)
        {
            librarianDashborad librarianForm = new librarianDashborad();
            librarianForm.Show();
            this.Hide();
        }

        private void Button3_Click_1(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                login loginForm = new login();
                loginForm.Show();
                this.Close();
            }
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            string memberId = textBox3.Text;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Replace "YourTableName" with the actual name of your table
                string query = $"SELECT [First Name], [Last Name], Phone FROM member WHERE [Member ID] = @MemberID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parse memberId as integer before setting as parameter
                    if (int.TryParse(memberId, out int memberIdValue))
                    {
                        command.Parameters.AddWithValue("@MemberID", memberIdValue);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string firstName = reader["First Name"].ToString();
                                string lastName = reader["Last Name"].ToString();
                                string phoneNumber = reader["Phone"].ToString();

                                textBox1.Text = firstName;
                                textBox2.Text = lastName;
                                textBox8.Text = phoneNumber;
                            }
                            else
                            {
                                MessageBox.Show("Member not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid Member ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Button6_Click(object sender, EventArgs e)
        {
            string bookId = textBox9.Text;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT b.[Book Name], a.[Author Name], p.[Publisher Name], g.[Genre Name], b.ISBN
                                FROM Book b
                                INNER JOIN Author a ON b.[Author ID] = a.[Author ID]
                                INNER JOIN Publisher p ON b.[Publisher ID] = p.[Publisher ID]
                                INNER JOIN Genre g ON b.[Genre ID] = g.[Genre ID]
                                WHERE b.[Book ID] = @BookID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BookID", bookId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string bookName = reader["Book Name"].ToString();
                            string authorName = reader["Author Name"].ToString();
                            string publisherName = reader["Publisher Name"].ToString();
                            string genreName = reader["Genre Name"].ToString();
                            string isbn = reader["ISBN"].ToString();

                            textBox4.Text = bookName;
                            textBox5.Text = authorName;
                            textBox10.Text = publisherName;
                            textBox7.Text = genreName;
                            textBox6.Text = isbn;
                        }
                        else
                        {
                            MessageBox.Show("Book not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }


        private void ReturnBook(int borrowingID, int memberID, int bookID, DateTime returnDate)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Start a transaction
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Get the original return date
                            DateTime selectedReturnDate;
                            string selectQuery = "SELECT [Return Date] FROM Borrowing WHERE [Borrowing ID] = @BorrowingID";
                            using (SqlCommand selectCommand = new SqlCommand(selectQuery, connection, transaction))
                            {
                                selectCommand.Parameters.AddWithValue("@BorrowingID", borrowingID);

                                object returnDateValue = selectCommand.ExecuteScalar();

                                if (returnDateValue != null && returnDateValue != DBNull.Value)
                                {
                                    selectedReturnDate = Convert.ToDateTime(returnDateValue);
                                }
                                else
                                {
                                    // If Borrowing ID not found, rollback and show an error
                                    transaction.Rollback();
                                    MessageBox.Show("Borrowing ID not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }

                            // Calculate the fine amount
                            int daysLate = (int)(returnDate - selectedReturnDate).TotalDays;
                            int fineAmount = Math.Max(0, daysLate * 30); // Ensure the fine amount is not negative

                            // Check if the fine amount is greater than zero before inserting into the Fine table
                            if (fineAmount > 0)
                            {
                                // Insert fine record into the Fine table
                                string insertFineQuery = "INSERT INTO Fine ([Member ID], [Amount], [Book ID], [Day Assessed], [Reason]) " +
                                                         "VALUES (@MemberID, @Amount, @BookID, @DayAssessed, @Reason)";
                                using (SqlCommand insertFineCommand = new SqlCommand(insertFineQuery, connection, transaction))
                                {
                                    insertFineCommand.Parameters.AddWithValue("@MemberID", memberID);
                                    insertFineCommand.Parameters.AddWithValue("@Amount", fineAmount);
                                    insertFineCommand.Parameters.AddWithValue("@BookID", bookID);
                                    insertFineCommand.Parameters.AddWithValue("@DayAssessed", DateTime.Now);
                                    insertFineCommand.Parameters.AddWithValue("@Reason", "Late Return");

                                    insertFineCommand.ExecuteNonQuery();
                                }
                            }

                            // Insert return record into the ReturnBook table
                            string insertReturnQuery = "INSERT INTO ReturnBook ([Book ID], [Member ID], [Return Date]) " +
                                                       "VALUES (@BookID, @MemberID, @ReturnDate)";
                            using (SqlCommand insertReturnCommand = new SqlCommand(insertReturnQuery, connection, transaction))
                            {
                                insertReturnCommand.Parameters.AddWithValue("@BookID", bookID);
                                insertReturnCommand.Parameters.AddWithValue("@MemberID", memberID);
                                insertReturnCommand.Parameters.AddWithValue("@ReturnDate", returnDate);

                                insertReturnCommand.ExecuteNonQuery();
                            }

                            // Delete the record from the Borrowing table
                            string deleteBorrowingQuery = "DELETE FROM Borrowing WHERE [Borrowing ID] = @BorrowingID";
                            using (SqlCommand deleteBorrowingCommand = new SqlCommand(deleteBorrowingQuery, connection, transaction))
                            {
                                deleteBorrowingCommand.Parameters.AddWithValue("@BorrowingID", borrowingID);

                                int rowsAffected = deleteBorrowingCommand.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    // Update the Book table to mark the book as available
                                    string updateBookQuery = "UPDATE Book SET [Avaliable] = 1 WHERE [Book ID] = @BookID";
                                    using (SqlCommand updateBookCommand = new SqlCommand(updateBookQuery, connection, transaction))
                                    {
                                        updateBookCommand.Parameters.AddWithValue("@BookID", bookID);

                                        int rowsUpdated = updateBookCommand.ExecuteNonQuery();

                                        if (rowsUpdated > 0)
                                        {
                                            // Increment the total copies of the book by 1
                                            string incrementTotalCopiesQuery = "UPDATE Book SET [Total Copies] = [Total Copies] + 1 WHERE [Book ID] = @BookID";
                                            using (SqlCommand incrementTotalCopiesCommand = new SqlCommand(incrementTotalCopiesQuery, connection, transaction))
                                            {
                                                incrementTotalCopiesCommand.Parameters.AddWithValue("@BookID", bookID);
                                                incrementTotalCopiesCommand.ExecuteNonQuery();
                                            }

                                            // Commit the transaction if all operations are successful
                                            transaction.Commit();
                                            string successMessage = $"Book returned successfully.\nFine Amount: {fineAmount} RS\nDays Late: {daysLate}\nRows Updated: {rowsUpdated}";
                                            MessageBox.Show(successMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        else
                                        {
                                            // Rollback the transaction if no rows were updated
                                            transaction.Rollback();
                                            MessageBox.Show("Error updating book availability. No rows were updated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    }
                                }
                                else
                                {
                                    // Rollback the transaction if no rows were affected (Borrowing ID not found)
                                    transaction.Rollback();
                                    MessageBox.Show("Borrowing ID not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            // Log the exception to help identify the issue
                            Console.WriteLine($"Error processing book return: {ex.Message}");
                            Console.WriteLine(ex.StackTrace);

                            // Rollback the transaction if an exception occurs
                            transaction.Rollback();

                            MessageBox.Show($"Error processing book return: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing book return: {ex.Message}");
                MessageBox.Show($"Error processing book return: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void Button1_Click_1(object sender, EventArgs e)
        {
            try
            {
           
                int borrowingId = int.Parse(textBox11.Text);
                int memberId = int.Parse(textBox3.Text);
                int bookId = int.Parse(textBox9.Text);
                DateTime returnDate = dateTimePicker2.Value;
               
                ReturnBook(borrowingId, memberId, bookId, returnDate);
            
                textBox11.Clear();
                textBox3.Clear();
                textBox9.Clear();
                dateTimePicker2.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error returning book: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button7_Click(object sender, EventArgs e)
        {
            string borrowingId = textBox11.Text;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"SELECT br.[Borrowing id], m.[Member id], b.[Book id],
                                 b.[Book Name], a.[Author Name], p.[Publisher Name], g.[Genre Name], b.ISBN,
                                 m.[First Name], m.[Last Name], m.[Phone],
                                 br.[Borrow date], br.[Return date]
                        FROM Borrowing br
                        INNER JOIN Member m ON br.[Member id] = m.[Member id]
                        INNER JOIN Book b ON br.[Book id] = b.[Book id]
                        INNER JOIN Author a ON b.[Author id] = a.[Author id]
                        INNER JOIN Publisher p ON b.[Publisher id] = p.[Publisher id]
                        INNER JOIN Genre g ON b.[Genre id] = g.[Genre id]
                        WHERE br.[Borrowing id] = @BorrowingID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BorrowingID", borrowingId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                          
                            string memberId = reader["Member id"].ToString();
                            string firstName = reader["First Name"].ToString();
                            string lastName = reader["Last Name"].ToString();
                            string phoneNumber = reader["Phone"].ToString();

                          
                            textBox1.Text = firstName;
                            textBox2.Text = lastName;
                            textBox8.Text = phoneNumber;

                       
                            string bookId = reader["Book id"].ToString();
                            string bookName = reader["Book Name"].ToString();
                            string authorName = reader["Author Name"].ToString();
                            string publisherName = reader["Publisher Name"].ToString();
                            string genreName = reader["Genre Name"].ToString();
                            string isbn = reader["ISBN"].ToString();                         
                            textBox4.Text = bookName;
                            textBox5.Text = authorName;
                            textBox10.Text = publisherName;
                            textBox7.Text = genreName;
                            textBox6.Text = isbn;
                            DateTime borrowDate = Convert.ToDateTime(reader["Borrow date"]);
                            DateTime returnDate = Convert.ToDateTime(reader["Return date"]);                           
                            dateTimePicker1.Value = borrowDate;
                            dateTimePicker2.Value = returnDate;

                            textBox3.Text = memberId;
                            textBox9.Text = bookId;
                        }
                        else
                        {
                            MessageBox.Show("Borrowing ID not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}