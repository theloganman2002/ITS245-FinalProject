using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace ITS245_FinalProject.Utils
{
    public static class UtilsConnections
    {
        public static MySqlConnection MakeConnectionLocal()
        {
            string connStr = "server=127.0.0.1;" +
                "port=3306;" +
                "user=root;" +
                "password=password;" +
                "database=medrecdb";
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();
            return conn;
        }
    }
}
