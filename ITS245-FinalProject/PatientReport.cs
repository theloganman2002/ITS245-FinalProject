using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITS245_FinalProject
{
    internal class PatientReport
    {
        public static void GenerateReport(MySqlConnection connection)
        {
            Console.Write("Enter Patient ID: ");
            int patientID = Convert.ToInt32(Console.ReadLine());

            string[] tables =
            {
            "patientdemographics",
            "generalmedicalhistory",
            //"patientimmunizations",
            "patientmedications"
        };

            string fileName = "PatientReport_" + patientID + ".txt";

            using (StreamWriter report = new StreamWriter(fileName))
            {
                report.WriteLine("Patient Report");
                report.WriteLine("Patient ID: " + patientID);
                report.WriteLine();

                foreach (string table in tables)
                {
                    report.WriteLine(table);

                    string query = "SELECT * FROM " + table +
                                   " WHERE PatientID = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", patientID);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            bool found = false;

                            while (reader.Read())
                            {
                                found = true;

                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    string column = reader.GetName(i);

                                    if (column == "SSN" || column == "Deleted")
                                        continue;

                                    if (reader.IsDBNull(i))
                                    {
                                        report.WriteLine(column + ": Not provided");
                                    }
                                    else
                                    {
                                        report.WriteLine(column + ": " + reader.GetValue(i));
                                    }
                                }

                                report.WriteLine();
                            }

                            if (!found)
                            {
                                report.WriteLine("No records found.");
                            }
                        }
                    }

                    report.WriteLine();
                }
            }

            Console.WriteLine("Patient report saved successfully!");
        }
    }
}
