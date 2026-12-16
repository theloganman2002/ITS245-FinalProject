using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using ITS245_FinalProject.Models;

namespace ITS245_FinalProject.Utils
{
    public static class UtilsHistory
    {
        public static DataTable GetAllHistorySP(MySqlConnection conn)
        {
            MySqlCommand cmd = new MySqlCommand(
                "GetAllHistorySP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@pid", Global.PID);
            MySqlDataAdapter da = new MySqlDataAdapter();
            da.SelectCommand = cmd;
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static void InsertHistorySP(MySqlConnection conn, History history)
        {
            using (var cmd = new MySqlCommand("AddHistorySP", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PATIENTID", history.PatientID);
                cmd.Parameters.AddWithValue("@MARITALSTATUS", history.MaritalStatus);
                cmd.Parameters.AddWithValue("@EDUCATION", history.Education);
                cmd.Parameters.AddWithValue("@BEHAVIORALHISTORY", history.BehavioralHistory);
                cmd.Parameters.AddWithValue("@TOBACCO", history.Tobacco);
                cmd.Parameters.AddWithValue("@TOBACCOQUANTITY", history.TobaccoQuantity);
                cmd.Parameters.AddWithValue("@TOBACCODURATION", history.TobaccoDuration);
                cmd.Parameters.AddWithValue("@ALCOHOL", history.Alcohol);
                cmd.Parameters.AddWithValue("@ALCOHOLQUANTITY", history.AlcoholQuantity);
                cmd.Parameters.AddWithValue("@ALCOHOLDURATION", history.AlcoholDuration);
                cmd.Parameters.AddWithValue("@DRUG", history.Drug);
                cmd.Parameters.AddWithValue("@DRUGTYPE", history.DrugType);
                cmd.Parameters.AddWithValue("@DRUGDURATION", history.DrugDuration);
                cmd.Parameters.AddWithValue("@DIETARY", history.Dietary);
                cmd.Parameters.AddWithValue("@BLOODTYPE", history.BloodType);
                cmd.Parameters.AddWithValue("@RH", history.Rh);
                cmd.Parameters.AddWithValue("@NUMOFCHILD", history.NumberOfChildren);
                cmd.Parameters.AddWithValue("@LMPSTATUS", history.LMPStatus);
                cmd.Parameters.AddWithValue("@MENSESMONTHLYYES", history.MensesMonthlyYes);
                cmd.Parameters.AddWithValue("@MENSESMONTHLYNO", history.MensesMonthlyNo);
                cmd.Parameters.AddWithValue("@MENSESFREQ", history.MensesFreq);
                cmd.Parameters.AddWithValue("@MEDHISTORYNOTES", history.MedicalHistoryNotes);
                cmd.Parameters.AddWithValue("@OBTAINEDBY", history.HxObtainedBy);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateHistorySP(MySqlConnection conn, History history)
        {
            using (var cmd = new MySqlCommand("ModifyHistorySP", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PATIENTID", history.PatientID);
                cmd.Parameters.AddWithValue("@MARITALSTATUS", history.MaritalStatus);
                cmd.Parameters.AddWithValue("@EDUCATION", history.Education);
                cmd.Parameters.AddWithValue("@BEHAVIORALHISTORY", history.BehavioralHistory);
                cmd.Parameters.AddWithValue("@TOBACCO", history.Tobacco);
                cmd.Parameters.AddWithValue("@TOBACCOQUANTITY", history.TobaccoQuantity);
                cmd.Parameters.AddWithValue("@TOBACCODURATION", history.TobaccoDuration);
                cmd.Parameters.AddWithValue("@ALCOHOL", history.Alcohol);
                cmd.Parameters.AddWithValue("@ALCOHOLQUANTITY", history.AlcoholQuantity);
                cmd.Parameters.AddWithValue("@ALCOHOLDURATION", history.AlcoholDuration);
                cmd.Parameters.AddWithValue("@DRUG", history.Drug);
                cmd.Parameters.AddWithValue("@DRUGTYPE", history.DrugType);
                cmd.Parameters.AddWithValue("@DRUGDURATION", history.DrugDuration);
                cmd.Parameters.AddWithValue("@DIETARY", history.Dietary);
                cmd.Parameters.AddWithValue("@BLOODTYPE", history.BloodType);
                cmd.Parameters.AddWithValue("@RH", history.Rh);
                cmd.Parameters.AddWithValue("@NUMOFCHILD", history.NumberOfChildren);
                cmd.Parameters.AddWithValue("@LMPSTATUS", history.LMPStatus);
                cmd.Parameters.AddWithValue("@MENSESMONTHLYYES", history.MensesMonthlyYes);
                cmd.Parameters.AddWithValue("@MENSESMONTHLYNO", history.MensesMonthlyNo);
                cmd.Parameters.AddWithValue("@MENSESFREQ", history.MensesFreq);
                cmd.Parameters.AddWithValue("@MEDHISTORYNOTES", history.MedicalHistoryNotes);
                cmd.Parameters.AddWithValue("@OBTAINEDBY", history.HxObtainedBy);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteHistorySP(MySqlConnection conn, History history)
        {
            using (var cmd = new MySqlCommand("ModifyHistorySP", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PATIENTID", history.PatientID);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
