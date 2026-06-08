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

namespace Librarian_dashboard
{
    public partial class suspend : Form
    {
        public suspend()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            librarianDashborad a1 = new librarianDashborad();
            a1.Show();
            this.Hide();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            librarianDashborad a1 = new librarianDashborad();
            a1.Show();
            this.Hide();
        }

        private void suspend_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            librarianDashborad librarianForm = new librarianDashborad();

            
            librarianForm.Show();

           
            this.Hide();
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
    }
}
