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
            cmd.Parameters.AddWithValue("@RECORDED_PROVIDER_ID", problem.RecordedByProviderID);

            // Use DBNull.Value for nullable DateTime parameters if they are null
            var onsetDateParam = cmd.Parameters.Add("@ONSET_DATE", MySqlDbType.Date);
            if (problem.OnsetDate.HasValue)
                onsetDateParam.Value = problem.OnsetDate.Value.Date;
            else
                onsetDateParam.Value = DBNull.Value;
            var resolutionDateParam = cmd.Parameters.Add("@RESOLUTION_DATE", MySqlDbType.Date);
            if (problem.ResolutionDate.HasValue)
                resolutionDateParam.Value = problem.ResolutionDate.Value.Date;
            else
                resolutionDateParam.Value = DBNull.Value;
            var recordedDateTimeParam = cmd.Parameters.Add("@RECORDED_DATE_TIME", MySqlDbType.DateTime);
            if (problem.RecordedDateTime.HasValue)
                recordedDateTimeParam.Value = problem.RecordedDateTime.Value;
            else
                recordedDateTimeParam.Value = DBNull.Value;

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
            cmd.Parameters.AddWithValue("@RECORDED_PROVIDER_ID", problem.RecordedByProviderID);

            // Use DBNull.Value for nullable DateTime parameters if they are null
            var onsetDateParam = cmd.Parameters.Add("@ONSET_DATE", MySqlDbType.Date);
            if (problem.OnsetDate.HasValue)
                onsetDateParam.Value = problem.OnsetDate.Value.Date;
            else
                onsetDateParam.Value = DBNull.Value;
            var resolutionDateParam = cmd.Parameters.Add("@RESOLUTION_DATE", MySqlDbType.Date);
            if (problem.ResolutionDate.HasValue)
                resolutionDateParam.Value = problem.ResolutionDate.Value.Date;
            else
                resolutionDateParam.Value = DBNull.Value;
            var recordedDateTimeParam = cmd.Parameters.Add("@RECORDED_DATE_TIME", MySqlDbType.DateTime);
            if (problem.RecordedDateTime.HasValue)
                recordedDateTimeParam.Value = problem.RecordedDateTime.Value;
            else
                recordedDateTimeParam.Value = DBNull.Value;

            cmd.ExecuteNonQuery();
        }
    }
}
