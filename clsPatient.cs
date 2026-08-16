using Dental_Clinic_Management_System.DataAccessLayers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
namespace Dental_Clinic_Management_System.Business_Layer
{
    public class clsPatient
    {
        public int Id { get; set; }
        public  string Name { get; set; }
        public  string Description { get; set; }

        public  string Phone { get; set; } public static string Address { get; set; } 
        public  DateTime DateOfBirth { get; set; }
        public  string gender { get; set; }public  string allergies { get; set; }

        private clsPatient()
        {
            this.Id = -1; this.Name = "";this.Description = ""; this.Phone = ""; this.DateOfBirth = DateTime.Now;
            this.gender = "Male"; this.allergies = "";
        }
        // What About Methods
        public clsPatient(string Name , string Description , string Phone , DateTime DateOfBirth , string gender , 
            string allergies)
        {
            this.Name = Name; this.Description = Description; this.Phone = Phone; this.DateOfBirth = DateOfBirth;
            this.gender = gender; this.allergies = allergies;
        }
        public static DataTable GetAllPatients()
        {
            return clsPatientData.GetAllPatients();
        }
        public static bool DeletePatient(int Id)
        {
            return clsPatientData.DeletePatient(Id);
        }
        public static int AddNewPatient(int Id,string Name, string Phone, string Address, DateTime DateOfBirth, string gender, string allergies)
        {
            return clsPatientData.AddNewPatient(Id,Name, Phone, Address, DateOfBirth, gender, allergies);
        }
    }
}
