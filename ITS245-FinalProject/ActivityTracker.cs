using System;
using System.Collections.Generic;
using System.Text;

namespace ITS245_FinalProject
{
    internal class ActivityTracker
    {
        private static string logFile =
           Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserActivityLog.txt");

        public static void LogActivity(string userID, string formName, string action)
        {
            try
            {
                string logEntry =
                    DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt") +
                    " | User ID: " + userID +
                    " | Form: " + formName +
                    " | Action: " + action +
                    Environment.NewLine;

                File.AppendAllText(logFile, logEntry);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to write to log file: " + ex.Message);
            }
        }
    }
}
