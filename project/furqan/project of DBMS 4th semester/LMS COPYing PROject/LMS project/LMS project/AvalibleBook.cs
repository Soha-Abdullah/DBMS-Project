using LMS_project;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace member_dashboard
{
    public partial class AvalibleBook : Form
    {
        private int panelCounter = 1;

        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";
        public AvalibleBook()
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
        private void AvalibleBook_Load(object sender, EventArgs e)
        {

            DisplayAvailableBooks();
        }




        private void button2_Click(object sender, EventArgs e)
        {
            memberDashboard m1 = new memberDashboard();
            m1.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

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

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            memberDashboard f1 = new memberDashboard();
            f1.Show();
            this.Hide();
        }
    }
}
