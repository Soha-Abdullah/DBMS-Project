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
    public partial class Member : Form
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";

        public Member()
        {
            InitializeComponent();
            
        }



        private void SearchMemberById(int memberId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "DECLARE @MemberId int = @MemberIdParam;" +
                                   "SELECT m.*, l.*, " +
                                   "ISNULL(m.[First Name], '') + ' ' + ISNULL(m.[Last Name], '') AS FullName, " +
                                   "ISNULL(m.[Address], '') + ' ' + ISNULL(CAST(m.[Phone] AS NVARCHAR(15)), '') AS AddressPhone " +
                                   "FROM Member m " +
                                   "FULL JOIN Login l ON m.[Member id] = l.[Member id] " +
                                   "WHERE m.[Member id] = @MemberId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MemberIdParam", memberId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                textBox1.Text = reader["First Name"].ToString();
                                textBox7.Text = reader["Last Name"].ToString();
                                textBox2.Text = reader["Address"].ToString();
                                textBox3.Text = reader["Phone"].ToString();
                                textBox6.Text = reader["username"].ToString();
                                textBox5.Text = reader["password"].ToString();
                                

                               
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
                                MessageBox.Show("Member not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                ClearTextboxes();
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


        private void ClearTextboxes()
        {
            // Clear textboxes
            textBox1.Text = string.Empty;
            textBox7.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox6.Text = string.Empty;
            textBox5.Text = string.Empty;
            txtBookName.Text = string.Empty;
        }



        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }

        private void Member_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string username = textBox6.Text;
                string password = textBox5.Text;
                string role = "Member"; 
                string firstName = textBox1.Text;
                string lastName = textBox7.Text;
                string address = textBox2.Text;
                int phone = Convert.ToInt32(textBox3.Text);
                DateTime regDate = DateTime.Now;

                DateTime selectedDate = dateTimePicker2.Value;
                if (selectedDate.Date != DateTime.Now.Date)
                {
                    MessageBox.Show("Registration date must be today.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dateTimePicker2.Value = DateTime.Now;
                    return; 
                }

                int memberId = 0;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(
                        "INSERT INTO Member ([First Name], [Last Name], [Address], Phone, [Reg Date]) " +
                        "VALUES (@FirstName, @LastName, @Address, @Phone, @RegDate);" +
                        "SELECT SCOPE_IDENTITY();", connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", firstName);
                        command.Parameters.AddWithValue("@LastName", lastName);
                        command.Parameters.AddWithValue("@Address", address);
                        command.Parameters.AddWithValue("@Phone", phone);
                        command.Parameters.AddWithValue("@RegDate", regDate);

                        memberId = Convert.ToInt32(command.ExecuteScalar());
                    }

                    if (memberId > 0)
                    {
                        using (SqlCommand loginCommand = new SqlCommand(
                            "INSERT INTO Login ([Member id], username, password, role) " +
                            "VALUES (@MemberId, @Username, @Password, @Role);", connection))
                        {
                            loginCommand.Parameters.AddWithValue("@MemberId", memberId);
                            loginCommand.Parameters.AddWithValue("@Username", username);
                            loginCommand.Parameters.AddWithValue("@Password", password);
                            loginCommand.Parameters.AddWithValue("@Role", role);

                            loginCommand.ExecuteNonQuery();
                        }
                    }
                }

                if (memberId > 0)
                {
                    MessageBox.Show("User added successfully with MemberId: " + memberId, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTextboxes();
                }
                else
                {
                    MessageBox.Show("Error adding the user. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void button4_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBookName.Text, out int memberId))
            {
                SearchMemberById(memberId);
            }
            else
            {
                MessageBox.Show("Please enter a valid MemberId.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                
                string memberIdText = txtBookName.Text;

               
                if (!int.TryParse(memberIdText, out int memberIdToDelete))
                {
                    MessageBox.Show("Invalid Member ID. Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Check if the member has any fines
                    using (SqlCommand checkFineCommand = new SqlCommand(
                        "SELECT Amount FROM Fine WHERE [Member ID] = @MemberId;", connection))
                    {
                        checkFineCommand.Parameters.AddWithValue("@MemberId", memberIdToDelete);

                        SqlDataReader reader = checkFineCommand.ExecuteReader();

                        if (reader.Read())
                        {
                            int fineAmount = Convert.ToInt32(reader["Amount"]);

                            if (fineAmount > 0)
                            {
                                MessageBox.Show("Cannot delete member. Fine amount is greater than 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return; 
                            }
                        }

                        reader.Close();
                    }

                   
                    using (SqlCommand deleteLoginCommand = new SqlCommand(
                        "DELETE FROM Login WHERE [Member ID] = @MemberId;", connection))
                    {
                        deleteLoginCommand.Parameters.AddWithValue("@MemberId", memberIdToDelete);
                        deleteLoginCommand.ExecuteNonQuery();
                    }

                    
                    using (SqlCommand deleteMemberCommand = new SqlCommand(
                        "DELETE FROM Member WHERE [Member ID] = @MemberId;", connection))
                    {
                        deleteMemberCommand.Parameters.AddWithValue("@MemberId", memberIdToDelete);

                        int rowsAffected = deleteMemberCommand.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Member deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearTextboxes();
                        }
                        else
                        {
                            MessageBox.Show("Error deleting the member. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




        }


        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                
                int memberIdToUpdate = Convert.ToInt32(txtBookName.Text); 
                string newFirstName = textBox1.Text;
                string newLastName = textBox7.Text;
                string newAddress = textBox2.Text;
                int newPhone = Convert.ToInt32(textBox3.Text);  
                string newUsername = textBox6.Text;
                string newPassword = textBox5.Text;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Update the Member table
                    using (SqlCommand memberCommand = new SqlCommand(
                        "UPDATE Member " +
                        "SET [First Name] = @NewFirstName, [Last Name] = @NewLastName, [Address] = @NewAddress, [Phone] = @NewPhone " +
                        "WHERE [Member Id] = @MemberId;", connection))
                    {
                        memberCommand.Parameters.AddWithValue("@NewFirstName", newFirstName);
                        memberCommand.Parameters.AddWithValue("@NewLastName", newLastName);
                        memberCommand.Parameters.AddWithValue("@NewAddress", newAddress);
                        memberCommand.Parameters.AddWithValue("@NewPhone", newPhone);
                        memberCommand.Parameters.AddWithValue("@MemberId", memberIdToUpdate);

                        memberCommand.ExecuteNonQuery();
                    }

                   
                    using (SqlCommand checkLoginCommand = new SqlCommand(
                        "SELECT COUNT(*) FROM Login WHERE [Member Id] = @MemberId;", connection))
                    {
                        checkLoginCommand.Parameters.AddWithValue("@MemberId", memberIdToUpdate);

                        int loginRecordCount = (int)checkLoginCommand.ExecuteScalar();

                        if (loginRecordCount > 0)
                        {
                            
                            using (SqlCommand loginCommand = new SqlCommand(
                                "UPDATE Login " +
                                "SET username = @NewUsername, password = @NewPassword " +
                                "WHERE [Member Id] = @MemberId;", connection))
                            {
                                loginCommand.Parameters.AddWithValue("@NewUsername", newUsername);
                                loginCommand.Parameters.AddWithValue("@NewPassword", newPassword);
                                loginCommand.Parameters.AddWithValue("@MemberId", memberIdToUpdate);

                                loginCommand.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Insert a new record in the Login table
                            using (SqlCommand insertLoginCommand = new SqlCommand(
                                "INSERT INTO Login ([Member Id], username, password) " +
                                "VALUES (@MemberId, @NewUsername, @NewPassword);", connection))
                            {
                                insertLoginCommand.Parameters.AddWithValue("@MemberId", memberIdToUpdate);
                                insertLoginCommand.Parameters.AddWithValue("@NewUsername", newUsername);
                                insertLoginCommand.Parameters.AddWithValue("@NewPassword", newPassword);
                                insertLoginCommand.ExecuteNonQuery();
                            }
                        }
                    }

                    
                    MessageBox.Show("User data updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTextboxes();
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            AdminDashboard AdminForm = new AdminDashboard();

            
            AdminForm.Show();

           
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
          
            DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

           
            if (result == DialogResult.Yes)
            {
              
                login loginForm = new login();
                loginForm.Show();

               
                this.Close(); 
            }
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
        }
    }
}