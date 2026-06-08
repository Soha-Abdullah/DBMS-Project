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
    public partial class libfine : Form
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";

        public libfine()
        {
            InitializeComponent();
            comboBox1.Items.Add("LOST BOOK");
            comboBox1.Items.Add("DAMAGE BOOK");
            comboBox1.Items.Add("Late Return");

        }

        private void MarkFineAsPaid()
        {
            try
            {
                if (int.TryParse(txtBookName.Text, out int memberId))
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // Check if the fine amount is less than 0
                        using (SqlCommand checkCommand = new SqlCommand(
                            "SELECT [Amount] FROM Fine WHERE [Member Id] = @MemberId", connection))
                        {
                            checkCommand.Parameters.AddWithValue("@MemberId", memberId);
                            decimal currentFineAmount = Convert.ToDecimal(checkCommand.ExecuteScalar());

                            if (currentFineAmount < 0)
                            {
                                MessageBox.Show($"Cannot mark the fine as paid for Member ID {memberId} because the fine amount is less than 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return; 
                            }
                            else if (currentFineAmount == 0)
                            {
                                MessageBox.Show($"Fine for Member ID {memberId} is already marked as paid.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return; 
                            }
                        }

                       
                        using (SqlCommand updateCommand = new SqlCommand(
                            "UPDATE Fine SET [Amount] = 0 WHERE [Member Id] = @MemberId", connection))
                        {
                            updateCommand.Parameters.AddWithValue("@MemberId", memberId);
                            updateCommand.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Fine for Member ID {memberId} marked as paid successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid Member ID for marking the fine as paid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            MarkFineAsPaid();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            librarianDashborad a1 = new librarianDashborad();
            a1.Show();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            librarianDashborad librarianForm = new librarianDashborad();
            librarianForm.Show();
            this.Hide();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string reason = comboBox1.Text;
            string memberId = txtBookName.Text;
            string bookId = textBox2.Text;
            string amount = textBox3.Text;

         
            if (string.IsNullOrEmpty(reason))
            {
                MessageBox.Show("Please select a reason for the fine.");
                return;
            }

         
            if (string.IsNullOrEmpty(memberId) || string.IsNullOrEmpty(bookId) || string.IsNullOrEmpty(amount))
            {
                MessageBox.Show("Please fill in all the required fields.");
                return;
            }

       
            if (decimal.TryParse(amount, out decimal fineAmount) && fineAmount < 0)
            {
                MessageBox.Show("Fine amount cannot be less than 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            SaveFineToDatabase(reason, memberId, bookId, amount);
        }
        private int CalculateFine(int amount, string reason, DateTime dueDate)
        {
            int fixedFineAmount = 10;

            
            switch (reason.ToUpper())
            {
                case "BOOK RETURN":
                    int weeksOverdue = CalculateWeeksOverdue(dueDate);
                    return fixedFineAmount + (weeksOverdue * 200);
                case "LOSS BOOK":
                    return 1000;
                default:
                    return fixedFineAmount;
            }
        }

        private void ImposeFine(int memberId, string bookName, string reason, int amount)
        {
            try
            {
                if (IsBookOverdue(memberId, bookName))
                {

                    DateTime dueDate = GetDueDate(memberId, bookName);
                    int fineAmount = CalculateFine(amount, reason, dueDate);
                    SaveFineToDatabase(memberId, bookName, reason, fineAmount);


                    MessageBox.Show("Fine imposed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Book is not overdue. No fine imposed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsBookOverdue(int memberId, string bookName)
        {
            //yah par quey laga ge
            //query not working
            return true;
        }

        private DateTime GetDueDate(int memberId, string bookName)
        {
            return DateTime.Now.AddDays(7);
        }

        private int CalculateWeeksOverdue(DateTime dueDate)
        {

            TimeSpan overdueDuration = DateTime.Now - dueDate;
            int weeksOverdue = overdueDuration.Days / 7;
            // week overdues
            return Math.Max(0, weeksOverdue);
        }

        private void SaveFineToDatabase(int memberId, string bookName, string reason, int fineAmount)
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
            }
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
        private void UpdateFine()
        {
            try
            {
                if (int.TryParse(txtBookName.Text, out int memberId))
                {
                    string newReason = comboBox1.Text;
                    int newAmount = Convert.ToInt32(textBox3.Text);

                    // Check if the new fine amount is less than 0
                    if (newAmount < 0)
                    {
                        MessageBox.Show("cannot Update Fine amount less than 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand updateCommand = new SqlCommand(
                            "UPDATE Fine SET [Reason] = @NewReason, [Amount] = @NewAmount " +
                            "WHERE [Member Id] = @MemberId", connection))
                        {
                            updateCommand.Parameters.AddWithValue("@NewReason", newReason);
                            updateCommand.Parameters.AddWithValue("@NewAmount", newAmount);
                            updateCommand.Parameters.AddWithValue("@MemberId", memberId);

                            updateCommand.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Fine for Member ID {memberId} updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid Member ID for updating the fine.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UpdateFine();
        }
        private void SearchFineDetailsByMemberId()
        {
            try
            {
                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Please select a reason from the list.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (int.TryParse(txtBookName.Text, out int memberId))
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string query = "SELECT f.*, b.[Book Name], m.[First Name] , m.[Last Name]  " +
                                       "FROM Fine f " +
                                       "INNER JOIN Book b ON f.[Book Id] = b.[Book Id] " +
                                       "INNER JOIN Member m ON f.[Member Id] = m.[Member Id] " +
                                       "WHERE f.[Member Id] = @MemberId AND f.Reason = @Reason";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@MemberId", memberId);
                            command.Parameters.AddWithValue("@Reason", comboBox1.SelectedItem.ToString());

                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    comboBox1.Text = reader["Reason"].ToString();
                                    textBox2.Text = reader["Book Id"].ToString();
                                    textBox3.Text = reader["Amount"].ToString();
                                    textBox1.Text = reader["Book Name"].ToString();
                                    textBox6.Text = reader["First Name"].ToString();
                                    textBox5.Text = reader["Last name"].ToString();
                                }
                                else
                                {
                                    MessageBox.Show($"No fine details found for Member ID: {memberId} with selected reason.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid Member ID for searching fine details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button6_Click(object sender, EventArgs e)
        {

            SearchFineDetailsByMemberId();
        }

        private void SearchAndDisplayFineInfo(string memberId)
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT F.reason, F.amount, F.[book id], M.[first name], M.[last name], B.[book name] " +
                                "FROM Fine F " +
                                "INNER JOIN Member M ON F.[member id] = M.[member id] " +
                                "INNER JOIN Book B ON F.[book id] = B.[book id] " +
                                "WHERE F.[member id] = @MemberId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MemberId", memberId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string reason = reader.IsDBNull(reader.GetOrdinal("reason")) ? "N/A" : reader.GetString(reader.GetOrdinal("reason"));
                            string amount = reader.IsDBNull(reader.GetOrdinal("amount")) ? "N/A" : reader.GetDecimal(reader.GetOrdinal("amount")).ToString();
                            string bookId = reader.IsDBNull(reader.GetOrdinal("book id")) ? "N/A" : reader.GetString(reader.GetOrdinal("book id"));
                            string firstName = reader.IsDBNull(reader.GetOrdinal("first name")) ? "N/A" : reader.GetString(reader.GetOrdinal("first name"));
                            string lastName = reader.IsDBNull(reader.GetOrdinal("last name")) ? "N/A" : reader.GetString(reader.GetOrdinal("last name"));
                            string bookName = reader.IsDBNull(reader.GetOrdinal("book name")) ? "N/A" : reader.GetString(reader.GetOrdinal("book name"));

                            DisplaySearchResults(reason, amount, bookId, firstName, lastName, bookName);
                        }
                        else
                        {
                            ClearSearchResults();

                            MessageBox.Show($"Member with ID {memberId} not found in the Fine table.");
                        }
                    }
                }
            }
        }

        private void DisplaySearchResults(string reason, string amount, string bookId, string firstName, string lastName, string bookName)
        {
            comboBox1.Text = reason;
            textBox3.Text = amount;
            textBox2.Text = bookId;
            textBox6.Text = firstName;
            textBox5.Text = lastName;
            textBox1.Text = bookName;
        }

        private void ClearSearchResults()
        {
            comboBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox5.Text = string.Empty;
            txtBookName.Text = string.Empty;
            textBox1.Text = string.Empty;
            textBox6.Text = string.Empty;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string memberId = txtBookName.Text;
            FetchAndDisplayMemberInfo(memberId);
        }
        private void FetchAndDisplayMemberInfo(string memberId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT [first name], [last name] FROM member WHERE [member id] = @MemberId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MemberId", memberId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int firstNameIndex = reader.GetOrdinal("first name");
                                int lastNameIndex = reader.GetOrdinal("last name");

                                string firstName = reader.IsDBNull(firstNameIndex) ? string.Empty : reader.GetString(firstNameIndex);
                                string lastName = reader.IsDBNull(lastNameIndex) ? string.Empty : reader.GetString(lastNameIndex);

                                textBox6.Text = firstName;
                                textBox5.Text = lastName;
                            }
                            else
                            {

                                textBox5.Text = string.Empty;
                                textBox6.Text = string.Empty;

                                MessageBox.Show($"Member with ID {memberId} not found.");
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

        private void FetchAndDisplayBookInfo(string bookId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT [Book Name] FROM Book WHERE [Book id] = @BookId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BookId", bookId);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string bookName = reader.GetString(reader.GetOrdinal("Book Name"));
                            textBox1.Text = bookName;
                        }
                        else
                        {
                            textBox1.Text = string.Empty;
                            MessageBox.Show($"Book with ID {bookId} not found.");
                        }
                    }
                }
            }
        }

        
        private void SaveFineToDatabase(string reason, string memberId, string bookId, string amount)
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "INSERT INTO Fine (reason, [member id], [book id], amount) VALUES (@Reason, @MemberId, @BookId, @Amount)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Reason", reason);
                    command.Parameters.AddWithValue("@MemberId", memberId);
                    command.Parameters.AddWithValue("@BookId", bookId);
                    command.Parameters.AddWithValue("@Amount", amount);

                    command.ExecuteNonQuery();
                    MessageBox.Show("Fine information added successfully.");
                }
            }
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            string bookId = textBox2.Text;
            FetchAndDisplayBookInfo(bookId);
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}