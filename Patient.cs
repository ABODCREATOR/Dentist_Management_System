using Dental_Clinic_Management_System.Business_Layer;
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
    public partial class Patient : Form
    {
        private int currentId = 0;
        private ControlBindingsCollection DataBindings { get; }
        BindingSource GridBS;
        private DataTable GlobalDB = clsPatient.GetAllPatients();
        clsPatient _Patient;
        public Patient()
        {
            InitializeComponent();
            dgvList.DataSource = GlobalDB;
        }
        private void dgvList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        
        private void btn_Save_Click(object sender, EventArgs e)
        {
            key = clsPatient.AddNewPatient(currentId, txtname.Text, txtphone.Text, txtaddress.Text, dateTimePicker1.Value,cbGen.SelectedItem.ToString(), txtAllergies.Text);        
        }
    }
}
