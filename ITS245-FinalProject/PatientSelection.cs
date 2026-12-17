using ITS245_FinalProject.Utils;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ITS245_FinalProject
{
    public partial class PatientSelection : Form
    {
        MySqlConnection conn;
        DataTable dt;

        public PatientSelection()
        {
            InitializeComponent();
        }

        public PatientSelection(Form f)
        {
            InitializeComponent();
            f.Close();
        }

        private void PatientSelectionForm_Load(object sender, EventArgs e)
        {
            ActivityTracker.LogActivity(
            Global.UserID,
            "PatientSelection",
            "Opened Patient Selection Form"
            );

            Global.PID = 0;
            try
            {
                using (conn = UtilsConnections.MakeConnectionLocal())
                {
                    dt = UtilsPatient.GetAllPatientsSP(conn);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            dataGridView1.Columns["PatientID"].Visible = false;
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int rowIndex = dataGridView1.CurrentCell.RowIndex;
            string PIDStr = dataGridView1.Rows[rowIndex].Cells["PatientID"].Value.ToString();
            int.TryParse(PIDStr, out int pid);
            Global.PID = pid;
            Global.FirstName = dataGridView1.Rows[rowIndex].Cells["PtFirstName"].Value.ToString();
            Global.LastName = dataGridView1.Rows[rowIndex].Cells["PtLastName"].Value.ToString();
            lbl_Patient.Text = Global.PID.ToString() + ", " +
                Global.FirstName + " " + Global.LastName;
            using (conn = UtilsConnections.MakeConnectionLocal())
            {
                PatientReport.GenerateReport(conn);
            }
        }

        private void btn_Demographics_Click(object sender, EventArgs e)
        {
            try
            {
                Form form = new PatientDemographics();
                form.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_Problems_Click(object sender, EventArgs e)
        {
            if (Global.PID == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }
            else
            {
                try
                {
                    Form form = new ProblemsList();
                    form.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btn_GenMedH_Click(object sender, EventArgs e)
        {
            if (Global.PID == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }
            else
            {
                try
                {
                    Form form = new GeneralMedicalHistory();
                    form.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btn_Allergies_Click(object sender, EventArgs e)
        {
            if (Global.PID == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }
            else
            {
                try
                {
                    Form form = new Allergies();
                    form.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btn_Procedures_Click(object sender, EventArgs e)
        {
            if (Global.PID == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }
            else
            {
                try
                {
                    Form form = new Procedures();
                    form.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // Search functionality
        private void tb_Search_TextChanged(object sender, EventArgs e)
        {
            if (dt == null)
            {
                MessageBox.Show("The data table is empty, nothing to query.");
                return;
            }

            try
            {
                // Trim spaces and store textbox text in string
                string search = tb_Search.Text.Trim();

                // If textbox is empty, show all patients
                if (search == "")
                {
                    dt.DefaultView.RowFilter = "";
                }
                // Otherwise filter by first name, last name, full name, or patient ID
                else
                {
                    dt.DefaultView.RowFilter =
                        $"PtFirstName LIKE '%{search}%' " +
                        $"OR PtLastName LIKE '%{search}%' " +
                        $"OR (PtFirstName + ' ' + PtLastName) LIKE '%{search}%' " +
                        $"OR CONVERT(PatientID, 'System.String') LIKE '%{search}%'";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
