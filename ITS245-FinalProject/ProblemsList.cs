using ITS245_FinalProject.Models;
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
    public partial class ProblemsList : Form
    {
        MySqlConnection conn;
        DataTable dt;
        int FormMode = 0; // 0=View, 1=Add, 2=Modify, 3=Delete

        public ProblemsList()
        {
            InitializeComponent();
        }

        public ProblemsList(Form f)
        {
            InitializeComponent();
            f.Close();
        }

        private void ProblemsList_Load(object sender, EventArgs e)
        {
            try
            {
                using (conn = UtilsConnections.MakeConnectionLocal())
                {
                    dt = UtilsProblem.GetAllProblemsSP(conn);
                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns["PatientID"].Visible = false;
                }
                label1.Text = Global.PID.ToString() + ", " +
                Global.FirstName + " " + Global.LastName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            LockControls();
        }

        private void btn_SelectPatient_Click(object sender, EventArgs e)
        {
            try
            {
                Form form = new PatientSelection();
                form.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_PatientDemographics_Click(object sender, EventArgs e)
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

        private void btn_Allergies_Click(object sender, EventArgs e)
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

        private void btn_Medications_Click(object sender, EventArgs e)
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

        private void LockControls()
        {
            tb_ProbDescription.ReadOnly = true;
            tb_ProbCode.ReadOnly = true;
            tb_ProbSeverity.ReadOnly = true;
            tb_ClinicalStatus.ReadOnly = true;
            tb_VerificationStatus.ReadOnly = true;
            tb_OnsetNote.ReadOnly = true;
            tb_OnsetDate.ReadOnly = true;
            tb_ResolutionDate.ReadOnly = true;
            tb_ProviderID.ReadOnly = true;
            tb_RecordDateTime.ReadOnly = true;
        }

        private void UnlockControls()
        {
            tb_ProbDescription.ReadOnly = false;
            tb_ProbCode.ReadOnly = false;
            tb_ProbSeverity.ReadOnly = false;
            tb_ClinicalStatus.ReadOnly = false;
            tb_VerificationStatus.ReadOnly = false;
            tb_OnsetNote.ReadOnly = false;
            tb_OnsetDate.ReadOnly = false;
            tb_ResolutionDate.ReadOnly = false;
            tb_ProviderID.ReadOnly = false;
            tb_RecordDateTime.ReadOnly = false;
        }

        private void ClearFields()
        {
            tb_ProbDescription.Text = "";
            tb_ProbCode.Text = "";
            tb_ProbSeverity.Text = "";
            tb_ClinicalStatus.Text = "";
            tb_VerificationStatus.Text = "";
            tb_OnsetNote.Text = "";
            tb_OnsetDate.Text = "";
            tb_ResolutionDate.Text = "";
            tb_ProviderID.Text = "";
            tb_RecordDateTime.Text = "";
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            FormMode = 0; // View mode

            int rowIndex = e.RowIndex;
            DataRow row = dt.Rows[rowIndex];
            tb_ProbDescription.Text = row["ProblemDescription"].ToString();
            tb_ProbCode.Text = row["ProblemCode"].ToString();
            tb_ProbSeverity.Text = row["ProblemSeverity"].ToString();
            tb_ClinicalStatus.Text = row["ClinicalStatus"].ToString();
            tb_VerificationStatus.Text = row["VerificationStatus"].ToString();
            tb_OnsetNote.Text = row["OnsetNote"].ToString();
            tb_OnsetDate.Text = row["OnsetDate"].ToString();
            tb_ResolutionDate.Text = row["ResolutionDate"].ToString();
            tb_ProviderID.Text = row["RecordedByProviderID"].ToString();
            tb_RecordDateTime.Text = row["RecordedDateTime"].ToString();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            FormMode = 1; // Add mode
            UnlockControls();
            ClearFields();
        }

        private void btn_Modify_Click(object sender, EventArgs e)
        {
            FormMode = 2; // Modify mode
            UnlockControls();
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            FormMode = 3; // Delete mode

            // Check if a row is selected, if not, show a message and return
            if (dataGridView1.CurrentRow?.DataBoundItem is not DataRowView selectedRow)
            {
                MessageBox.Show("Please select a problem to delete.");
                return;
            }

            // Get the ProblemID of the selected row
            int problemID = Convert.ToInt32(selectedRow["ProblemID"]);

            // Call the utility method to delete the problem using the stored procedure
            using (var connection = UtilsConnections.MakeConnectionLocal())
            {
                UtilsProblem.DeleteProblemSP(connection, problemID);
            }

            // Refresh the DataGridView after deletion
            using (var connection = UtilsConnections.MakeConnectionLocal())
            {
                dt = UtilsProblem.GetAllProblemsSP(connection);
                dataGridView1.DataSource = dt;
            }
        }

        private void btn_Undo_Click(object sender, EventArgs e)
        {
            FormMode = 0; // View mode
            LockControls();
            ClearFields();
            // Refresh the DataGridView to show the original data
            using (var connection = UtilsConnections.MakeConnectionLocal())
            {
                dt = UtilsProblem.GetAllProblemsSP(connection);
                dataGridView1.DataSource = dt;
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (FormMode == 1) // Add Mode
            {
                try
                {
                    using (conn = UtilsConnections.MakeConnectionLocal())
                    {
                        Problem newProblem = new Problem
                        {
                            PatientID = Global.PID,
                            ProblemDescription = tb_ProbDescription.Text,
                            ProblemCode = tb_ProbCode.Text,
                            ProblemSeverity = tb_ProbSeverity.Text,
                            ClinicalStatus = tb_ClinicalStatus.Text,
                            VerificationStatus = tb_VerificationStatus.Text,
                            OnsetNote = tb_OnsetNote.Text,
                            OnsetDate = tb_OnsetDate.Text,
                            ResolutionDate = tb_ResolutionDate.Text,
                            RecordedByProviderID = int.TryParse(tb_ProviderID.Text, out int providerID) ? providerID : 0,
                            RecordedDateTime = tb_RecordDateTime.Text
                        };
                        UtilsProblem.InsertProblemSP(conn, newProblem);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (FormMode == 2) // Modify Mode
            {
                try
                {
                    using (conn = UtilsConnections.MakeConnectionLocal())
                    {
                        Problem updatedProblem = new Problem
                        {
                            PatientID = Global.PID,
                            ProblemID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ProblemID"].Value),
                            ProblemDescription = tb_ProbDescription.Text,
                            ProblemCode = tb_ProbCode.Text,
                            ProblemSeverity = tb_ProbSeverity.Text,
                            ClinicalStatus = tb_ClinicalStatus.Text,
                            VerificationStatus = tb_VerificationStatus.Text,
                            OnsetNote = tb_OnsetNote.Text,
                            OnsetDate = tb_OnsetDate.Text,
                            ResolutionDate = tb_ResolutionDate.Text,
                            RecordedByProviderID = int.TryParse(tb_ProviderID.Text, out int providerID) ? providerID : 0,
                            RecordedDateTime = tb_RecordDateTime.Text
                        };
                        UtilsProblem.UpdateProblemSP(conn, updatedProblem);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            LockControls();
            FormMode = 0;
        }
    }
}
