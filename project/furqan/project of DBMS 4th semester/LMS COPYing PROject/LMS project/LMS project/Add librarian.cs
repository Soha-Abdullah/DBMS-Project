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

namespace Admin_dashboard
{
    public partial class Add_librarian : Form
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";

        public Add_librarian()
        {
            InitializeComponent();
        }

        private void Label5_Click(object sender, EventArgs e)
        {

        }

        private void TextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label10_Click(object sender, EventArgs e)
        {

        }

        private void Add_librarian_Load(object sender, EventArgs e)
        {

        }

        private void Button7_Click(object sender, EventArgs e)
        {
            AdminDashboard AdminForm = new AdminDashboard();
            AdminForm.Show();
            this.Hide();
        }

        private void Button6_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                login loginForm = new login();
                loginForm.Show();
                this.Close();
            }
        }

        private void Panel2_Paint(object sender, PaintEventArgs e)
        {

        }


        private void UpdateLibrarianDetails()
        {
            try
            {
                if (int.TryParse(txtBookName.Text, out int librarianIdToUpdate))
                {
                    string newFirstName = textBox1.Text;
                    string newLastName = textBox7.Text;
                    string newUsername = textBox6.Text;
                    string newPassword = textBox5.Text;
                    string newAddress = textBox2.Text;
                    int newPhone = Convert.ToInt32(textBox3.Text);

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        
                        using (SqlCommand updateCommand = new SqlCommand(
                            "UPDATE Librarian " +
                            "SET [First Name] = @NewFirstName, [Last Name] = @NewLastName, [Address] = @NewAddress, " +
                            "[Phone] = @NewPhone " +
                            "WHERE [Librarian id] = @LibrarianIdToUpdate;", connection))
                        {
                            updateCommand.Parameters.AddWithValue("@NewFirstName", newFirstName);
                            updateCommand.Parameters.AddWithValue("@NewLastName", newLastName);
                            updateCommand.Parameters.AddWithValue("@NewAddress", newAddress);
                            updateCommand.Parameters.AddWithValue("@NewPhone", newPhone);
                            updateCommand.Parameters.AddWithValue("@LibrarianIdToUpdate", librarianIdToUpdate);

                            updateCommand.ExecuteNonQuery();
                        }

                        
                        using (SqlCommand loginUpdateCommand = new SqlCommand(
                            "UPDATE Login " +
                            "SET [username] = @NewUsername, [password] = @NewPassword " +
                            "WHERE [Librarian id] = @LibrarianIdToUpdate;", connection))
                        {
                            loginUpdateCommand.Parameters.AddWithValue("@NewUsername", newUsername);
                            loginUpdateCommand.Parameters.AddWithValue("@NewPassword", newPassword);
                            loginUpdateCommand.Parameters.AddWithValue("@LibrarianIdToUpdate", librarianIdToUpdate);

                            loginUpdateCommand.ExecuteNonQuery();
                        }

                        MessageBox.Show("Librarian details updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearTextboxes();
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid Librarian ID for updating.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        private void Button2_Click(object sender, EventArgs e)
        {
            UpdateLibrarianDetails();
        }




        private void Button4_Click(object sender, EventArgs e)
        {
            SearchLibrarianDetailsById();

        }
        private void SearchLibrarianDetailsById()
        {
            try
            {
                if (int.TryParse(txtBookName.Text, out int librarianId))
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string query = "SELECT m.[First Name], m.[Last Name], l.[username], l.[password], m.[Phone], m.[Address], m.[RegDate] " +
                                       "FROM Librarian m " +
                                       "INNER JOIN Login l ON m.[Librarian id] = l.[Librarian id] " +
                                       "WHERE m.[Librarian id] = @LibrarianIdParam";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@LibrarianIdParam", librarianId);

                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    // Retrieve values from the reader and populate the textboxes
                                    textBox1.Text = reader["First Name"].ToString();
                                    textBox7.Text = reader["Last Name"].ToString();
                                    textBox6.Text = reader["username"].ToString();
                                    textBox5.Text = reader["password"].ToString();
                                    textBox3.Text = reader["Phone"].ToString();
                                    textBox2.Text = reader["Address"].ToString();

                                    // Assuming you have a DateTimePicker named dateTimePickerRegDate
                                    if (reader["RegDate"] != DBNull.Value)
                                    {
                                        dateTimePicker2.Value = Convert.ToDateTime(reader["RegDate"]);
                                    }
                                    else
                                    {
                                        dateTimePicker2.Value = DateTime.Now;
                                    }
                                }
                                else
                                {
                                    MessageBox.Show($"No Librarian found with Librarian ID: {librarianId}", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid Librarian ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DeleteLibrarian()
        {
            try
            {
                if (int.TryParse(txtBookName.Text, out int librarianIdToDelete))
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                       
                        using (SqlCommand loginDeleteCommand = new SqlCommand(
                            "DELETE FROM Login WHERE [Librarian id] = @LibrarianIdToDelete;", connection))
                        {
                            loginDeleteCommand.Parameters.AddWithValue("@LibrarianIdToDelete", librarianIdToDelete);
                            loginDeleteCommand.ExecuteNonQuery();
                        }

                      
                        using (SqlCommand librarianDeleteCommand = new SqlCommand(
                            "DELETE FROM Librarian WHERE [Librarian id] = @LibrarianIdToDelete;", connection))
                        {
                            librarianDeleteCommand.Parameters.AddWithValue("@LibrarianIdToDelete", librarianIdToDelete);
                            librarianDeleteCommand.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Librarian with Librarian ID {librarianIdToDelete} deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearTextboxes();
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid Librarian ID for deletion.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            DeleteLibrarian();
        }

        private void ClearTextboxes()
        {
            textBox6.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox1.Text = string.Empty;
            textBox7.Text = string.Empty;
            txtBookName.Text = string.Empty;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                string username = textBox6.Text;
                string password = textBox5.Text;
                string role = "Librarian"; 
                string firstName = textBox1.Text;
                string lastName = textBox7.Text;
                string address = textBox2.Text;
                int phone = Convert.ToInt32(textBox3.Text);
                DateTime regDate = DateTime.Today;  

                DateTime selectedDate = dateTimePicker2.Value;
                if (selectedDate.Date != DateTime.Now.Date)
                {
                    MessageBox.Show("Registration date must be today.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dateTimePicker2.Value = DateTime.Now;
                    return; 


                }

                int librarianId = 0;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(
                        "INSERT INTO Librarian ([First Name], [Last Name], [Address], [Phone], [Reg Date]) " +
                        "VALUES (@FirstName, @LastName, @Address, @Phone, @RegDate);" +
                        "SELECT SCOPE_IDENTITY();", connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", firstName);
                        command.Parameters.AddWithValue("@LastName", lastName);
                        command.Parameters.AddWithValue("@Address", address);
                        command.Parameters.AddWithValue("@Phone", phone);
                        command.Parameters.AddWithValue("@RegDate", regDate);

                        librarianId = Convert.ToInt32(command.ExecuteScalar());
                    }

                  
                    using (SqlCommand loginCommand = new SqlCommand(
                        "INSERT INTO Login ([librarian id], [username], [password], [role]) " +
                        "VALUES (@LibrarianId, @Username, @Password, @Role);", connection))
                    {
                        loginCommand.Parameters.AddWithValue("@LibrarianId", librarianId);
                        loginCommand.Parameters.AddWithValue("@Username", username);
                        loginCommand.Parameters.AddWithValue("@Password", password);
                        loginCommand.Parameters.AddWithValue("@Role", role);

                        loginCommand.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Librarian added successfully with LibrarianId: " + librarianId, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearTextboxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}

