using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ITS245_FinalProject.Utils
{
    public static class UtilsLogin
    {
        public static bool AuthenticateLogin(MySqlConnection conn, Models.Login login,out string userID)
        {
            userID = "";
            using (var cmd = new MySqlCommand("FetchCredentials", conn))
            {
                // Pass in entered credentials to stored procedure
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@USER_NAME", login.UserName);
                cmd.Parameters.AddWithValue("@PASS_WORD", login.Password);

                if (conn.State != ConnectionState.Open) conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Credentials matched a user
                        return true;
                    }
                    else
                    {
                        // No matching credentials
                        return false;
                    }
                }
            }
        }
    }
}
