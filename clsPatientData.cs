using Microsoft.SqlServer.Server;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dental_Clinic_Management_System.DataAccessLayers
{
    public static class clsPatientData
    {
        public static DataTable GetAllPatients(string Query = "SELECT * FROM Patients")
        {
            SqlConnection conn = new SqlConnection(clsConfig.connectionString);
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand(Query, conn);
            try
            {
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows) dt.Load(dr);
                dr.Close();
            }
            catch (Exception ex)
            {
                
            }
            finally
            {
                conn.Close();
            }
            return dt;
        }
        public static int AddNewPatient(int PatientID,string Name , string Phone , string Address , DateTime DateOfBirth,string gender, string allergies , string query = @"INSERT INTO Patients Values(@n,@ph,@add,@dob,@gen,@al)
        SELECT SCOPE_IDENTITY();")
        {
            object result;
            SqlConnection conn = new SqlConnection(clsConfig.connectionString);
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@n", Name);
            cmd.Parameters.AddWithValue("@ph", Phone);
            cmd.Parameters.AddWithValue("@add", Address);
            cmd.Parameters.AddWithValue("@dob", DateOfBirth);
            cmd.Parameters.AddWithValue("@gen", gender);
            cmd.Parameters.AddWithValue("@al", allergies);
            try
            {
                conn.Open();
                result = cmd.ExecuteScalar();
                if (result != null)
                {
                    PatientID = Convert.ToInt32(result);
                    return (int)result;
                }
                else
                    return -1;
            }
            catch (Exception ex)
            {

            }
            finally
            {
                conn.Close();
            }
            return -1;
        }
        public static bool DeletePatient( int PatientID, string Query = "Delete From Patients Where PatientID= @Pid")
        {
            int result = 0;
            SqlConnection conn = new SqlConnection(clsConfig.connectionString);
            SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.AddWithValue("@Pid", PatientID);
            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch
            {
                
            }
            finally
            {
                conn.Close();
            }
            return result > 0;
        }

        public static bool UpdatePatient(int PatientID,string Name , string Phone , string Address , string DateOfBirth , string Gender , string Allergies 
        ,string Query =     
        @"Update Patients Set  Name = @n , Phone = @ph, Address = @add , DateOfBirth = @DOB , Gender = @gen , Allergies = @all 
        Where PersonID = @Pid")
        {
            int result = 0;
            SqlConnection conn = new SqlConnection(clsConfig.connectionString);
            SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.AddWithValue("@Pid", PatientID);
            cmd.Parameters.AddWithValue("@n", Name);
            cmd.Parameters.AddWithValue("@ph", Phone);
            cmd.Parameters.AddWithValue("@add", Address);
            cmd.Parameters.AddWithValue("@DOB", DateOfBirth);
            cmd.Parameters.AddWithValue("@gen", Gender);
            cmd.Parameters.AddWithValue("@all", Allergies);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch
            {

            }
            finally
            {
                conn.Close();
            }
            return (result > 0);
        }
    }
}
