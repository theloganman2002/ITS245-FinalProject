using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;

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
    }
}
