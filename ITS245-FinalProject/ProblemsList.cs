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

            FormMode = 0; // View mode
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

        private void btn_GenMedHistory_Click(object sender, EventArgs e)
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
            dtp_OnsetDate.Enabled = false;
            dtp_ResolutionDate.Enabled = false;
            tb_ProviderID.ReadOnly = true;
            dtp_RecordDateTime.Enabled = false;
        }

        private void UnlockControls()
        {
            tb_ProbDescription.ReadOnly = false;
            tb_ProbCode.ReadOnly = false;
            tb_ProbSeverity.ReadOnly = false;
            tb_ClinicalStatus.ReadOnly = false;
            tb_VerificationStatus.ReadOnly = false;
            tb_OnsetNote.ReadOnly = false;
            dtp_OnsetDate.Enabled = true;
            dtp_ResolutionDate.Enabled = true;
            tb_ProviderID.ReadOnly = false;
            dtp_RecordDateTime.Enabled = true;
        }

        private void ClearFields()
        {
            tb_ProbDescription.Text = "";
            tb_ProbCode.Text = "";
            tb_ProbSeverity.Text = "";
            tb_ClinicalStatus.Text = "";
            tb_VerificationStatus.Text = "";
            tb_OnsetNote.Text = "";
            dtp_OnsetDate.Checked = false;
            dtp_ResolutionDate.Checked = false;
            tb_ProviderID.Text = "";
            dtp_RecordDateTime.Checked = false;
        }

        private void PopulateFields(DataRow row)
        {
            tb_ProbDescription.Text = row["ProblemDescription"].ToString();
            tb_ProbCode.Text = row["ProblemCode"].ToString();
            tb_ProbSeverity.Text = row["ProblemSeverity"].ToString();
            tb_ClinicalStatus.Text = row["ClinicalStatus"].ToString();
            tb_VerificationStatus.Text = row["VerificationStatus"].ToString();
            tb_OnsetNote.Text = row["OnsetNote"].ToString();
            tb_ProviderID.Text = row["RecordedByProviderID"].ToString();

            SetDate(dtp_OnsetDate, row["OnsetDate"]);
            SetDate(dtp_ResolutionDate, row["ResolutionDate"]);
            SetDate(dtp_RecordDateTime, row["RecordedDateTime"]);
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                return;
            }
            if (FormMode == 1 || FormMode == 2)
            {
                return;
            }

            DataRow row = ((DataRowView)dataGridView1.SelectedRows[0].DataBoundItem).Row;
            PopulateFields(row);
        }

        private void SetDate(DateTimePicker dtp, object value)
        {
            if (value == DBNull.Value)
            {
                dtp.Checked = false;
            }
            else
            {
                dtp.Value = Convert.ToDateTime(value);
                dtp.Checked = true;
            }
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            ClearFields();
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            FormMode = 1; // Add mode
            ClearFields();
            UnlockControls();
        }

        private void btn_Modify_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to modify.");
                return;
            }

            DataRow row = ((DataRowView)dataGridView1.SelectedRows[0].DataBoundItem).Row;
            FormMode = 2; // Modify mode
            PopulateFields(row);
            UnlockControls();
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            FormMode = 3; // Delete mode
            UnlockControls();
        }

        private void btn_Undo_Click(object sender, EventArgs e)
        {
            FormMode = 0; // View mode
            LockControls();
            ClearFields();
            // Refresh the DataGridView
            using (var connection = UtilsConnections.MakeConnectionLocal())
            {
                dt = UtilsProblem.GetAllProblemsSP(connection);
                dataGridView1.DataSource = dt;
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            // Determine the values for the nullable DateTime
            // fields based on the Checked property of the DateTimePickers
            DateTime? onsetDate;
            if (dtp_OnsetDate.Checked)
                onsetDate = dtp_OnsetDate.Value.Date;
            else
                onsetDate = null;

            DateTime? resolutionDate;
            if (dtp_ResolutionDate.Checked)
                resolutionDate = dtp_ResolutionDate.Value.Date;
            else
                resolutionDate = null;

            DateTime? recordedDateTime;
            if (dtp_RecordDateTime.Checked)
                recordedDateTime = dtp_RecordDateTime.Value;
            else
                recordedDateTime = null;

            if (FormMode == 1) // Add Mode
            {
                try
                {
                    using (conn = UtilsConnections.MakeConnectionLocal())
                    {
                        if (!int.TryParse(tb_ProviderID.Text, out int providerID))
                        {
                            providerID = 0;
                        }

                        Problem newProblem = new Problem
                        {
                            PatientID = Global.PID,
                            ProblemDescription = tb_ProbDescription.Text,
                            ProblemCode = tb_ProbCode.Text,
                            ProblemSeverity = tb_ProbSeverity.Text,
                            ClinicalStatus = tb_ClinicalStatus.Text,
                            VerificationStatus = tb_VerificationStatus.Text,
                            OnsetNote = tb_OnsetNote.Text,
                            OnsetDate = onsetDate,
                            ResolutionDate = resolutionDate,
                            RecordedByProviderID = providerID,
                            RecordedDateTime = recordedDateTime
                        };
                        UtilsProblem.InsertProblemSP(conn, newProblem);

                        // Refresh the DataGridView
                        using (var connection = UtilsConnections.MakeConnectionLocal())
                        {
                            dt = UtilsProblem.GetAllProblemsSP(connection);
                            dataGridView1.DataSource = dt;
                        }
                    }
                    LockControls();
                    FormMode = 0;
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
                        if (!int.TryParse(tb_ProviderID.Text, out int providerID))
                        {
                            providerID = 0;
                        }

                        Problem updatedProblem = new Problem
                        {
                            PatientID = Global.PID,
                            // Get the ProblemID from the selected row in the DataGridView
                            // Ensure that a row is selected before attempting to access it
                            ProblemID = Convert.ToInt32(((DataRowView)dataGridView1.SelectedRows[0].DataBoundItem)["ProblemID"]),
                            ProblemDescription = tb_ProbDescription.Text,
                            ProblemCode = tb_ProbCode.Text,
                            ProblemSeverity = tb_ProbSeverity.Text,
                            ClinicalStatus = tb_ClinicalStatus.Text,
                            VerificationStatus = tb_VerificationStatus.Text,
                            OnsetNote = tb_OnsetNote.Text,
                            OnsetDate = onsetDate,
                            ResolutionDate = resolutionDate,
                            RecordedByProviderID = providerID,
                            RecordedDateTime = recordedDateTime
                        };
                        UtilsProblem.UpdateProblemSP(conn, updatedProblem);

                        // Refresh the DataGridView
                        using (var connection = UtilsConnections.MakeConnectionLocal())
                        {
                            dt = UtilsProblem.GetAllProblemsSP(connection);
                            dataGridView1.DataSource = dt;
                        }
                    }
                    LockControls();
                    FormMode = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (FormMode == 3) // Delete Mode
            {
                try
                {
                    // Check if a row is selected, if not, show a message and return
                    if (dataGridView1.CurrentRow?.DataBoundItem is not DataRowView selectedRow)
                    {
                        MessageBox.Show("Please select a problem to delete.");
                        return;
                    }

                    // Get the ProblemID of the selected row
                    int problemID = Convert.ToInt32(((DataRowView)dataGridView1.SelectedRows[0].DataBoundItem)["ProblemID"]);

                    // Deletion confirmation
                    DialogResult result = MessageBox.Show(
                        "Are you sure you want to delete this problem?", // message
                        "Confirm Delete", // title
                        MessageBoxButtons.YesNo, // buttons
                        MessageBoxIcon.Warning // icon
                        );

                    if (result == DialogResult.Yes)
                    {
                        // Call the utility method to delete the problem using the stored procedure
                        using (var connection = UtilsConnections.MakeConnectionLocal())
                        {
                            UtilsProblem.DeleteProblemSP(connection, problemID);
                            MessageBox.Show("Problem deleted!");
                            dt = UtilsProblem.GetAllProblemsSP(connection);
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please select a valid operation (Add or Modify) before saving.");
            }
        }
    }
}
