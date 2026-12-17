using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using ITS245_FinalProject.Models;

namespace ITS245_FinalProject.Utils
{
    internal class UtilsProcedures
    {
        public static DataTable GetProcedures(MySqlConnection conn)
        {
            MySqlCommand cmd = new MySqlCommand(
                 "GetProcedures", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_PatientID", Global.PID);

            MySqlDataAdapter da = new MySqlDataAdapter();
            da.SelectCommand = cmd;

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        public static void InsertProcedure(MySqlConnection conn, Procedure procedure)
        {
            using (var cmd = new MySqlCommand("InsertProcedure", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_EncounterId", procedure.EncounterId);
                cmd.Parameters.AddWithValue("@p_PatientID", procedure.PatientID);
                cmd.Parameters.AddWithValue("@p_DoctorId", procedure.DoctorId);
                cmd.Parameters.AddWithValue("@p_ProcedureId", procedure.ProcedureId);
                cmd.Parameters.AddWithValue("@p_ProcedureName", procedure.ProcedureName);
                cmd.Parameters.AddWithValue("@p_ProcedureDescription", procedure.ProcedureDescription);
                cmd.Parameters.AddWithValue("@p_PerformedDate", procedure.PerformedDate);
                cmd.Parameters.AddWithValue("@p_Notes", procedure.Notes);
                cmd.Parameters.AddWithValue("@p_Status", procedure.Status);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateProcedure(MySqlConnection conn, Procedure procedure)
        {
            using (var cmd = new MySqlCommand("UpdateProcedure", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_PatientProcedureId", procedure.PatientProcedureId);
                cmd.Parameters.AddWithValue("@p_EncounterId", procedure.EncounterId);
                cmd.Parameters.AddWithValue("@p_PatientID", procedure.PatientID);
                cmd.Parameters.AddWithValue("@p_DoctorId", procedure.DoctorId);
                cmd.Parameters.AddWithValue("@p_ProcedureId", procedure.ProcedureId);
                cmd.Parameters.AddWithValue("@p_ProcedureName", procedure.ProcedureName);
                cmd.Parameters.AddWithValue("@p_ProcedureDescription", procedure.ProcedureDescription);
                cmd.Parameters.AddWithValue("@p_PerformedDate", procedure.PerformedDate);
                cmd.Parameters.AddWithValue("@p_Notes", procedure.Notes);
                cmd.Parameters.AddWithValue("@p_Status", procedure.Status);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteProcedure(MySqlConnection conn, Procedure procedure)
        {
            using (var cmd = new MySqlCommand("DeleteProcedure", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_PatientProcedureId", procedure.PatientProcedureId);
                cmd.Parameters.AddWithValue("@p_PatientID", procedure.PatientID);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
