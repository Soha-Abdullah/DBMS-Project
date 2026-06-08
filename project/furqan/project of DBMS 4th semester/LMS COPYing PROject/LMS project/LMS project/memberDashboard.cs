using LMS_project;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace member_dashboard
{
    public partial class memberDashboard : Form
    {

        public memberDashboard()
        {
            InitializeComponent();
        }
         
        private void button11_Click(object sender, EventArgs e)
        {
            New_Book f1 = new New_Book();
            f1.Show();
            this.Hide();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            terminate t1 = new terminate();
            t1.Show();
            this.Hide();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            requestabook r1 = new requestabook();
            r1.Show();
            this.Hide();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            fine f1 = new fine();
               f1.Show();
            this.Hide();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            issuedbooks b1 = new issuedbooks();     
              b1.Show();
            this.Hide();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            AvalibleBook a1 = new AvalibleBook();
             a1.Show();
            this.Hide();
        }

        private void memberDashboard_Load(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            memberDashboard f1 = new memberDashboard();
            f1.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                login loginForm = new login();
                loginForm.Show();
                this.Close(); 
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SeachBook searchForm = new SeachBook();
            searchForm.Show();
            this.Hide();
        }
    }
}
