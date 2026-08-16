using System.Configuration;

namespace Dental_Clinic_Management_System
{
    public static class clsConfig
    {
        public static readonly string connectionString = 
            ConfigurationManager.ConnectionStrings["DentistConn"].ConnectionString;
    }
}
