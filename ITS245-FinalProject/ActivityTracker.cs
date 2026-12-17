using System;
using System.Collections.Generic;
using System.Text;

namespace ITS245_FinalProject
{
    internal class ActivityTracker
    {

        private static string logFile =
           Path.Combine(
               AppDomain.CurrentDomain.BaseDirectory,
               "Output",
               "UserActivityLog.txt"
           );

        public static void LogActivity(string userID,
            string formName, string action)
        {
            try
            {
                // Create the Output folder 
                Directory.CreateDirectory(
                    Path.GetDirectoryName(logFile));

                string logEntry =
                    DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt") +
                    " | User ID: " + userID +
                    " | Form: " + formName +
                    " | Action: " + action +
                    Environment.NewLine;

                // Add the new entry to the log file
                File.AppendAllText(logFile, logEntry);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Logging Error: " + ex.Message);
            }
        }
    }
}
