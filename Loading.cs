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
    public partial class Loading : Form
    {
        public Loading()
        {
            InitializeComponent();
            _LoadProgressBar();
        }
        private void _LoadProgressBar()
        {
            for (int i =1; i <= 10; i++)
            {
                progressBar1.Value += 10;
                if (progressBar1.Value == progressBar1.Maximum)
                {
                    this.Hide();
                    Login log = new Login();
                    log.Show();
                }
            }
         
        }
       
        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
