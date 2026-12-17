using ITS245_FinalProject.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ITS245_FinalProject.Utils
{
    public class UtilsAllergies
    {
        public static DataTable GetAllergiesSP(MySqlConnection conn)
        {
            MySqlCommand cmd = new MySqlCommand(
                "GetAllergiesSP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@pid", Global.PID);
            MySqlDataAdapter da = new MySqlDataAdapter();
            da.SelectCommand = cmd;
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static void InsertAllergySP(MySqlConnection conn, Allergy allergy)
        {
            using (var cmd = new MySqlCommand("AddAllergySP", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pid", allergy.PatientID);
                cmd.Parameters.AddWithValue("@ALLERGY_NAME", allergy.AllergyName);
                cmd.Parameters.AddWithValue("@ALLERGY_SYMPTOMS", allergy.Symptoms);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateAllergySP(MySqlConnection conn, Allergy allergy)
        {
            using (var cmd = new MySqlCommand("ModifyAllergySP", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ALLERGY_ID", allergy.PatientID);
                cmd.Parameters.AddWithValue("@ALLERGY_NAME", allergy.AllergyName);
                cmd.Parameters.AddWithValue("@ALLERGY_SYMPTOMS", allergy.Symptoms);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteAllergySP(MySqlConnection conn, Allergy allergy)
        {
            using (var cmd = new MySqlCommand("DeleteAllergySP", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pid", allergy.PatientID);
                cmd.Parameters.AddWithValue("@ALLERGY_ID", allergy.AllergyID);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
