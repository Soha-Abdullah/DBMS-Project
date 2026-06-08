using member_dashboard;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LMS_project
{
    public partial class SeachBook : Form
    {
        private int panelCounter = 1;

        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";
        public SeachBook()
        {
            InitializeComponent();
        }
        public void DisplayAvailableBooks()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();


                    string query = @"
                SELECT 
                    B.[Book Pic], 
                    B.[Book Name], 
                    A.[Author Name], 
                    P.[Publisher Name], 
                    G.[Genre Name], 
                    B.ISBN, 
                    B.[Total copies]
                FROM 
                    Book B
                JOIN 
                    Author A ON B.[Author ID] = A.[Author ID]
                JOIN 
                    Publisher P ON B.[Publisher ID] = P.[Publisher ID]
                JOIN 
                    Genre G ON B.[Genre ID] = G.[Genre ID]";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                byte[] imageData = reader["Book Pic"] as byte[];
                                string bookName = reader["Book Name"].ToString();
                                string authorName = reader["Author Name"].ToString();
                                string publisherName = reader["Publisher Name"].ToString();
                                string genreName = reader["Genre Name"].ToString();
                                string isbn = reader["ISBN"].ToString();
                                int totalCopies = Convert.ToInt32(reader["Total copies"]);

                                if (imageData != null && imageData.Length > 0)
                                {
                                    Image bookImage = ByteArrayToImage(imageData);

                                    if (bookImage != null)
                                    {
                                        string panelName = $"panel{panelCounter++}";

                                        Panel panel = new Panel
                                        {
                                            Name = panelName,
                                            Size = new Size(110, 135),
                                            BorderStyle = BorderStyle.FixedSingle
                                        };

                                        PictureBox pictureBox = new PictureBox
                                        {
                                            Image = bookImage,
                                            SizeMode = PictureBoxSizeMode.Zoom,
                                            Size = new Size(100, 150),
                                            Tag = $"Book: {bookName}\nAuthor: {authorName}\nPublisher: {publisherName}\nGenre: {genreName}\nISBN: {isbn}\nTotal Copies: {totalCopies}"
                                        };

                                        pictureBox.Click += PictureBox_Click;

                                        panel.Controls.Add(pictureBox);
                                        flowLayoutPanel1.Controls.Add(panel);
                                    }
                                    else
                                    {
                                        MessageBox.Show("Invalid image data in the database.");
                                    }
                                }
                                //                    
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            memberDashboard f1 = new memberDashboard();
            f1.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


            if (result == DialogResult.Yes)
            {

                login loginForm = new login();
                loginForm.Show();


                this.Close();
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox pictureBox = (PictureBox)sender;
            string bookDetails = pictureBox.Tag.ToString();
            MessageBox.Show(bookDetails, "Book Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private Image ByteArrayToImage(byte[] byteArray)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(byteArray))
                {
                    return Image.FromStream(ms);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error converting byte array to image: {ex.Message}");
                return null;
            }
        }

        
         
        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                string searchBookName = textBox1.Text.Trim();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT 
                    B.[Book Pic], 
                    B.[Book Name], 
                    A.[Author Name], 
                    P.[Publisher Name], 
                    G.[Genre Name], 
                    B.ISBN, 
                    B.[Total copies]
                FROM 
                    Book B
                JOIN 
                    Author A ON B.[Author ID] = A.[Author ID]
                JOIN 
                    Publisher P ON B.[Publisher ID] = P.[Publisher ID]
                JOIN 
                    Genre G ON B.[Genre ID] = G.[Genre ID]
                WHERE
                    B.[Book Name] LIKE @SearchBookName";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SearchBookName", "%" + searchBookName + "%");

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Clear existing panels
                            panel2.Controls.Clear();
                            panelCounter = 0;

                            while (reader.Read())
                            {
                                byte[] imageData = reader["Book Pic"] as byte[];
                                string bookName = reader["Book Name"].ToString();
                                string authorName = reader["Author Name"].ToString();
                                string publisherName = reader["Publisher Name"].ToString();
                                string genreName = reader["Genre Name"].ToString();
                                string isbn = reader["ISBN"].ToString();
                                int totalCopies = Convert.ToInt32(reader["Total copies"]);

                                if (imageData != null && imageData.Length > 0)
                                {
                                    Image bookImage = ByteArrayToImage(imageData);

                                    if (bookImage != null)
                                    {
                                        string panelName = $"panel{panelCounter++}";

                                        Panel panel = new Panel
                                        {
                                            Name = panelName,
                                            Size = new Size(125, 130),
                                            BorderStyle = BorderStyle.FixedSingle
                                        };

                                        PictureBox pictureBox = new PictureBox
                                        {
                                            Image = bookImage,
                                            SizeMode = PictureBoxSizeMode.Zoom,
                                            Size = new Size(100, 150),
                                            Tag = $"Book: {bookName}\nAuthor: {authorName}\nPublisher: {publisherName}\nGenre: {genreName}\nISBN: {isbn}\nTotal Copies: {totalCopies}"
                                        };

                                        pictureBox.Click += PictureBox_Click;

                                        panel.Controls.Add(pictureBox);
                                        panel2.Controls.Add(panel);
                                    }
                                    else
                                    {
                                        MessageBox.Show("Invalid image data in the database.");
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void SeachBook_Load(object sender, EventArgs e)
        {

        }
    }
    }
