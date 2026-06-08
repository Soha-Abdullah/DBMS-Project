using LMS_project;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace member_dashboard
{
    public partial class requestabook : Form
    {
        public requestabook()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            memberDashboard f1 = new memberDashboard();
            f1.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Show MessageBox with "Logout" and "Cancel" buttons
            DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Check the result
            if (result == DialogResult.Yes)
            {
                // User clicked "Logout," open the login form
                login loginForm = new login();
                loginForm.Show();

                // Close the current form or hide it, depending on your needs
                this.Close(); // or this.Hide();
            }
        }
    }
}
