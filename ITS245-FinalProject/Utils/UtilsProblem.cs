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
            cmd.Parameters.AddWithValue("@problemID", problemID);
            cmd.ExecuteNonQuery();
        }
    }
}
