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
    }
}
