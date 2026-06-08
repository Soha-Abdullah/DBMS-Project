using Librarian_dashboard;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace LMS_project
{
    public partial class login : Form
    {
        private string role;
        private string connectString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\libaray.mdf;Integrated Security=True";
        public login()
        {
            InitializeComponent();
        }
        public string Role { get => role; set => role = value; }
        public string setrole()
        {
            if (radioButton1.Checked == true)
                Role = "ADMIN";
            else if (radioButton2.Checked == true)
                Role = "LIBRARIAN";
            else if (radioButton3.Checked == true)
                Role = "MEMBER";
            else
                Role = " ";
            return Role;
        }
        private void login_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
                SqlConnection sqlcon = new SqlConnection();
                sqlcon.ConnectionString = connectString;
                sqlcon.Open();

                string username = textBox1.Text;
                string password = textBox2.Text;
                string role = setrole();

                
                string query = "SELECT username, password, role FROM Login WHERE username = @username AND password = @password AND role = @role";

                SqlCommand cmd = new SqlCommand(query, sqlcon);

                
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@role", role);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt != null && dt.Rows.Count > 0)
                {
                    if (role == "ADMIN")
                    {
                        Admin_dashboard.AdminDashboard adminForm = new Admin_dashboard.AdminDashboard();
                        adminForm.Visible = true;
                        this.Hide();
                    }
                    else if (role == "LIBRARIAN")
                    {
                        librarianDashborad LibrarianForm = new librarianDashborad();
                        LibrarianForm.Visible = true;
                        this.Hide();
                    }
                else if (role == "MEMBER")
                {
                    memberDashboard MemberForm = new memberDashboard();
                    MemberForm.Show();
                    this.Hide();
                }
            }
                else
                {
                    MessageBox.Show("Invalid Login. Please check username/password/role");
                }
            }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit the application?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

           
            if (result == DialogResult.Yes)
            {
                
                Application.Exit();
            }
        }
    }
    }

    

