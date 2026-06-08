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

namespace Admin_dashboard
{
    public partial class Admin_Fines_ : Form
    {
        public Admin_Fines_()
        {
            InitializeComponent();
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            AdminDashboard AdminForm = new AdminDashboard();
            AdminForm.Show();
            this.Hide();
        }

        private void Button4_Click(object sender, EventArgs e)
        {
           
            DialogResult result = MessageBox.Show("Are you sure you want to logout from the application?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

           
            if (result == DialogResult.Yes)
            {
                
                login loginForm = new login();
                loginForm.Show();

                
                this.Close(); ;
            }
        }
    }
}
