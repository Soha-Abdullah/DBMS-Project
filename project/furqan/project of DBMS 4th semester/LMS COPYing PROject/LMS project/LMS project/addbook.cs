using DocumentFormat.OpenXml.Drawing.Diagrams;
using LMS_project;
using member_dashboard;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Librarian_dashboard
{
    public partial class addbook : Form
    {


        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";



        public addbook()
        {
            InitializeComponent();
        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }

        private void Button3_Click(object sender, EventArgs e)
        {
            librarianDashborad a1 = new librarianDashborad();
            a1.Show();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtBookName.Text) || string.IsNullOrWhiteSpace(txtAuthorName.Text) ||
       string.IsNullOrWhiteSpace(txtIsbn.Text) || string.IsNullOrWhiteSpace(txtGenre.Text) ||
       string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            if (Convert.ToInt32(txtTotalcopies.Text) < 1)
            {
                MessageBox.Show("Total copies cannot be less than one.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Stop further execution
            }

            // Continue with adding the book
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("AddBook", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@BookName", txtBookName.Text);
                    command.Parameters.AddWithValue("@AuthorName", txtAuthorName.Text);
                    command.Parameters.AddWithValue("@ISBN", txtIsbn.Text);
                    command.Parameters.AddWithValue("@GenreName", txtGenre.Text);
                    command.Parameters.AddWithValue("@PublisherName", textBox1.Text);
                    command.Parameters.AddWithValue("@TotalCopies", Convert.ToInt32(txtTotalcopies.Text));

                    byte[] bookImageBytes = ConvertImageToByteArray(pictureBox1.Image);

                    if (bookImageBytes != null)
                    {
                        command.Parameters.AddWithValue("@BookPic", bookImageBytes);
                    }
                    else
                    {
                        // Handle the case where the image is not provided
                    }

                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Book added successfully!");

                libAvaliable f2 = new libAvaliable();
                f2.Show();
            }
            this.Close();

        }
        private byte[] ConvertImageToByteArray(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }



        private void Button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Image selectedImage = Image.FromFile(openFileDialog.FileName);
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    pictureBox1.Image = selectedImage;

                    // Resize the PictureBox to (118, 150)
                    pictureBox1.Size = new Size(118, 150);
                }
            }
        }


        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Label8_Click(object sender, EventArgs e)
        {

        }

        private void Button3_Click_1(object sender, EventArgs e)
        {
            librarianDashborad librarianForm = new librarianDashborad();
            librarianForm.Show();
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

        private void Addbook_Load(object sender, EventArgs e)
        {

        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            librarianDashborad a1 = new librarianDashborad();
            a1.Show();
            this.Hide();

        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {
            
        }
    }
}

