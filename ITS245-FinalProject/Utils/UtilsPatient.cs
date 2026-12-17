using ITS245_FinalProject.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ITS245_FinalProject.Utils
{
    public static class UtilsPatient
    {
        public static DataTable GetAllPatientsSP(MySqlConnection conn)
        {
            MySqlCommand cmd = new MySqlCommand(
                "GetAllPatientsSP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            MySqlDataAdapter da = new MySqlDataAdapter();
            da.SelectCommand = cmd;
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static DataTable GetPatientDemographicsSP(MySqlConnection conn)
        {
            MySqlCommand cmd = new MySqlCommand(
                "GetPatientDemographicsSP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@pid", Global.PID);
            MySqlDataAdapter da = new MySqlDataAdapter();
            da.SelectCommand = cmd;
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static void InsertPatientSP(MySqlConnection conn, Patient patient)
        {
            using (var cmd = new MySqlCommand("AddPatientSP", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HOSPITAL_MR", patient.HospitalMR);
                cmd.Parameters.AddWithValue("@LAST_NAME", patient.PtLastName);
                cmd.Parameters.AddWithValue("@FIRST_NAME", patient.PtFirstName);
                cmd.Parameters.AddWithValue("@MI", patient.PtMiddleInitial);
                cmd.Parameters.AddWithValue("@ADDRESS", patient.HomeAddress);
                cmd.Parameters.AddWithValue("@CITY", patient.HomeCity);
                cmd.Parameters.AddWithValue("@STATE", patient.HomeState);
                cmd.Parameters.AddWithValue("@ZIP", patient.HomeZip);
                cmd.Parameters.AddWithValue("@COUNTRY_", patient.Country);
                cmd.Parameters.AddWithValue("@CITIZEN", patient.Citizenship);
                cmd.Parameters.AddWithValue("@HOMEPHONE", patient.PtHomePhone);
                cmd.Parameters.AddWithValue("@EMERGENPHONE", patient.EmergencyPhoneNumber);
                cmd.Parameters.AddWithValue("@EMAIL", patient.EmailAddress);
                cmd.Parameters.AddWithValue("@SSN_", patient.SSN);
                cmd.Parameters.AddWithValue("@DOB_", patient.DOB);
                cmd.Parameters.AddWithValue("@GENDER_", patient.Gender);
                cmd.Parameters.AddWithValue("@ETHNIC", patient.EthnicAssociation);
                cmd.Parameters.AddWithValue("@RELIGION_", patient.Religion);
                cmd.Parameters.AddWithValue("@MARITAL", patient.MaritalStatus);
                cmd.Parameters.AddWithValue("@EMPLOY", patient.EmploymentStatus);
                cmd.Parameters.AddWithValue("@REFERRAL_", patient.Referral);
                // Add would've worked during presentation if this wasn't missing...
                cmd.Parameters.AddWithValue("@PRIMARY_", patient.CurrentPrimaryHCPId);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public static void UpdatePatientSP(MySqlConnection conn, Patient patient)
        {
            using (var cmd = new MySqlCommand("ModifyPatientSP", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pid", patient.PatientID);
                cmd.Parameters.AddWithValue("@HOSPITAL_MR", patient.HospitalMR);
                cmd.Parameters.AddWithValue("@LAST_NAME", patient.PtLastName);
                cmd.Parameters.AddWithValue("@FIRST_NAME", patient.PtFirstName);
                cmd.Parameters.AddWithValue("@MI", patient.PtMiddleInitial);
                cmd.Parameters.AddWithValue("@ADDRESS", patient.HomeAddress);
                cmd.Parameters.AddWithValue("@CITY", patient.HomeCity);
                cmd.Parameters.AddWithValue("@STATE", patient.HomeState);
                cmd.Parameters.AddWithValue("@ZIP", patient.HomeZip);
                cmd.Parameters.AddWithValue("@COUNTRY_", patient.Country);
                cmd.Parameters.AddWithValue("@CITIZEN", patient.Citizenship);
                cmd.Parameters.AddWithValue("@HOMEPHONE", patient.PtHomePhone);
                cmd.Parameters.AddWithValue("@EMERGENPHONE", patient.EmergencyPhoneNumber);
                cmd.Parameters.AddWithValue("@EMAIL", patient.EmailAddress);
                cmd.Parameters.AddWithValue("@SSN_", patient.SSN);
                cmd.Parameters.AddWithValue("@DOB_", patient.DOB);
                cmd.Parameters.AddWithValue("@GENDER_", patient.Gender);
                cmd.Parameters.AddWithValue("@ETHNIC", patient.EthnicAssociation);
                cmd.Parameters.AddWithValue("@RELIGION_", patient.Religion);
                cmd.Parameters.AddWithValue("@MARITAL", patient.MaritalStatus);
                cmd.Parameters.AddWithValue("@EMPLOY", patient.EmploymentStatus);
                cmd.Parameters.AddWithValue("@REFERRAL_", patient.Referral);
                cmd.Parameters.AddWithValue("@PRIMARY_", patient.CurrentPrimaryHCPId);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeletePatientSP(MySqlConnection conn)
        {
            using (var cmd = new MySqlCommand("DeletePatientSP", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pid", Global.PID);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
