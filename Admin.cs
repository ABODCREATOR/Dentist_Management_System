using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dental_Clinic_Management_System.Forms
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void lbl_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (txtadmin.Text == "" ||  txtadmin.Text is null)
            {
                MessageBox.Show("You Must Input The Password :-(", "Error!" , MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtadmin.Text == "12345")
            {
                this.Hide();
                User U = new User();U.Show();
            }
            else
            {
                MessageBox.Show("Invalid Password :-(", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }

        private void lblUser_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login log = new Login();
            log.Show();
        }
    }
}
