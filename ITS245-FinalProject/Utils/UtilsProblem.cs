using ITS245_FinalProject.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ITS245_FinalProject.Utils
{
    public static class UtilsProblem
    {
        public static DataTable GetAllProblemsSP(MySqlConnection conn)
        {
            MySqlCommand cmd = new MySqlCommand(
                "GetProblemsByIDSP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@pid", Global.PID);
            MySqlDataAdapter da = new MySqlDataAdapter();
            da.SelectCommand = cmd;
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static void DeleteProblemSP(MySqlConnection conn, int problemID)
        {
            MySqlCommand cmd = new MySqlCommand(
                "DeleteProblemSP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PROBLEM_ID", problemID);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateProblemSP(MySqlConnection conn, Problem problem)
        {
            MySqlCommand cmd = new MySqlCommand(
                "ModifyProblemSP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PROBLEM_ID", problem.ProblemID);
            cmd.Parameters.AddWithValue("@PROBLEM_DESCRIPTION", problem.ProblemDescription);
            cmd.Parameters.AddWithValue("@PROBLEM_CODE", problem.ProblemCode);
            cmd.Parameters.AddWithValue("@PROBLEM_SEVERITY", problem.ProblemSeverity);
            cmd.Parameters.AddWithValue("@CLINICAL_STATUS", problem.ClinicalStatus);
            cmd.Parameters.AddWithValue("@VERIFICATION_STATUS", problem.VerificationStatus);
            cmd.Parameters.AddWithValue("@ONSET_NOTE", problem.OnsetNote);
            cmd.Parameters.Add("@ONSET_DATE", MySqlDbType.Date).Value = problem.OnsetDate.HasValue
                ? (object)problem.OnsetDate.Value.Date
                : DBNull.Value;
            cmd.Parameters.Add("@RESOLUTION_DATE", MySqlDbType.Date).Value = problem.ResolutionDate.HasValue
                ? (object)problem.ResolutionDate.Value.Date
                : DBNull.Value;
            cmd.Parameters.AddWithValue("@RECORDED_PROVIDER_ID", problem.RecordedByProviderID);
            cmd.Parameters.Add("@RECORDED_DATE_TIME", MySqlDbType.DateTime).Value = problem.RecordedDateTime.HasValue
                ? (object)problem.RecordedDateTime.Value
                : DBNull.Value;
            cmd.ExecuteNonQuery();
        }

        public static void InsertProblemSP(MySqlConnection conn, Problem problem)
        {
            MySqlCommand cmd = new MySqlCommand(
                "AddProblemSP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@pid", Global.PID);
            cmd.Parameters.AddWithValue("@PROBLEM_DESCRIPTION", problem.ProblemDescription);
            cmd.Parameters.AddWithValue("@PROBLEM_CODE", problem.ProblemCode);
            cmd.Parameters.AddWithValue("@PROBLEM_SEVERITY", problem.ProblemSeverity);
            cmd.Parameters.AddWithValue("@CLINICAL_STATUS", problem.ClinicalStatus);
            cmd.Parameters.AddWithValue("@VERIFICATION_STATUS", problem.VerificationStatus);
            cmd.Parameters.AddWithValue("@ONSET_NOTE", problem.OnsetNote);
            cmd.Parameters.Add("@ONSET_DATE", MySqlDbType.Date).Value = problem.OnsetDate.HasValue
                ? (object)problem.OnsetDate.Value.Date
                : DBNull.Value;
            cmd.Parameters.Add("@RESOLUTION_DATE", MySqlDbType.Date).Value = problem.ResolutionDate.HasValue
                ? (object)problem.ResolutionDate.Value.Date
                : DBNull.Value;
            cmd.Parameters.AddWithValue("@RECORDED_PROVIDER_ID", problem.RecordedByProviderID);
            cmd.Parameters.Add("@RECORDED_DATE_TIME", MySqlDbType.DateTime).Value = problem.RecordedDateTime.HasValue
                ? (object)problem.RecordedDateTime.Value
                : DBNull.Value;
            cmd.ExecuteNonQuery();
        }
    }
}
