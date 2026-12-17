using ITS245_FinalProject.Models;
using ITS245_FinalProject.Utils;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ITS245_FinalProject
{
    public partial class GeneralMedicalHistory : Form
    {
        MySqlConnection conn;
        DataTable dt;
        int FormMode = 0; // 0=View, 1=Add, 2=Modify, 3=Delete

        public GeneralMedicalHistory()
        {
            InitializeComponent();
        }

        public GeneralMedicalHistory(Form f)
        {
            InitializeComponent();
            f.Close();
        }

        private void GeneralMedicalHistory_Load(object sender, EventArgs e)
        {
            ActivityTracker.LogActivity(
            Global.UserID,
            "GeneralMedicalHistory",
            "Visited General Medical History Form"
            );
            try
            {
                using (conn = UtilsConnections.MakeConnectionLocal())
                {
                    dt = UtilsHistory.GetAllHistorySP(conn);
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

        private void btn_ProblemsList_Click(object sender, EventArgs e)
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

        private void LockControls()
        {
            tb_MaritalStatus.ReadOnly = true;
            tb_Education.ReadOnly = true;
            tb_BehavioralHistory.ReadOnly = true;
            tb_Tobacco.ReadOnly = true;
            tb_TobaccoQuantity.ReadOnly = true;
            tb_TobaccoDuration.ReadOnly = true;
            tb_Alcohol.ReadOnly = true;
            tb_AlcoholQuantity.ReadOnly = true;
            tb_AlcoholDuration.ReadOnly = true;
            tb_Drug.ReadOnly = true;
            tb_DrugType.ReadOnly = true;
            tb_DrugDuration.ReadOnly = true;
            tb_Dietary.ReadOnly = true;
            tb_BloodType.ReadOnly = true;
            tb_Rh.ReadOnly = true;
            tb_NumOfChild.ReadOnly = true;
            tb_LMPStatus.ReadOnly = true;
            chkb_MensesMonthly.Enabled = false;
            tb_MensesFreq.ReadOnly = true;
            tb_MedHistoryNotes.ReadOnly = true;
            tb_ObtainedBy.ReadOnly = true;
        }

        private void UnlockControls()
        {
            tb_MaritalStatus.ReadOnly = false;
            tb_Education.ReadOnly = false;
            tb_BehavioralHistory.ReadOnly = false;
            tb_Tobacco.ReadOnly = false;
            tb_TobaccoQuantity.ReadOnly = false;
            tb_TobaccoDuration.ReadOnly = false;
            tb_Alcohol.ReadOnly = false;
            tb_AlcoholQuantity.ReadOnly = false;
            tb_AlcoholDuration.ReadOnly = false;
            tb_Drug.ReadOnly = false;
            tb_DrugType.ReadOnly = false;
            tb_DrugDuration.ReadOnly = false;
            tb_Dietary.ReadOnly = false;
            tb_BloodType.ReadOnly = false;
            tb_Rh.ReadOnly = false;
            tb_NumOfChild.ReadOnly = false;
            tb_LMPStatus.ReadOnly = false;
            chkb_MensesMonthly.Enabled = true;
            tb_MensesFreq.ReadOnly = false;
            tb_MedHistoryNotes.ReadOnly = false;
            tb_ObtainedBy.ReadOnly = false;
        }

        private void ClearFields()
        {
            tb_MaritalStatus.Text = "";
            tb_Education.Text = "";
            tb_BehavioralHistory.Text = "";
            tb_Tobacco.Text = "";
            tb_TobaccoQuantity.Text = "";
            tb_TobaccoDuration.Text = "";
            tb_Alcohol.Text = "";
            tb_AlcoholQuantity.Text = "";
            tb_AlcoholDuration.Text = "";
            tb_Drug.Text = "";
            tb_DrugType.Text = "";
            tb_DrugDuration.Text = "";
            tb_Dietary.Text = "";
            tb_BloodType.Text = "";
            tb_Rh.Text = "";
            tb_NumOfChild.Text = "";
            tb_LMPStatus.Text = "";
            chkb_MensesMonthly.Checked = false;
            tb_MensesFreq.Text = "";
            tb_MedHistoryNotes.Text = "";
            tb_ObtainedBy.Text = "";
        }

        private void PopulateFields(DataRow row)
        {
            tb_MaritalStatus.Text = row["MaritalStatus"].ToString();
            tb_Education.Text = row["Education"].ToString();
            tb_BehavioralHistory.Text = row["BehavioralHistory"].ToString();
            tb_Tobacco.Text = row["Tobacco"].ToString();
            tb_TobaccoQuantity.Text = row["TobaccoQuantity"].ToString();
            tb_TobaccoDuration.Text = row["TobaccoDuration"].ToString();
            tb_Alcohol.Text = row["Alcohol"].ToString();
            tb_AlcoholQuantity.Text = row["AlcoholQuantity"].ToString();
            tb_AlcoholDuration.Text = row["AlcoholDuration"].ToString();
            tb_Drug.Text = row["Drug"].ToString();
            tb_DrugType.Text = row["DrugType"].ToString();
            tb_DrugDuration.Text = row["DrugDuration"].ToString();
            tb_Dietary.Text = row["Dietary"].ToString();
            tb_BloodType.Text = row["BloodType"].ToString();
            tb_Rh.Text = row["Rh"].ToString();
            tb_NumOfChild.Text = row["NumberOfChildren"].ToString();
            tb_LMPStatus.Text = row["LMPStatus"].ToString();
            tb_MensesFreq.Text = row["MensesFreq"].ToString();
            tb_MedHistoryNotes.Text = row["MedicalHistoryNotes"].ToString();
            tb_ObtainedBy.Text = row["HxObtainedBy"].ToString();

            chkb_MensesMonthly.Checked = row["MensesMonthlyYes"].ToString() == "1";
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            FormMode = 1; // Add mode

            // In reality, there need only be one history record per patient
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("This patient already has a history record. Use Modify instead.");
                return;
            }

            ClearFields();
            UnlockControls();
        }

        private void btn_Modify_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a record to modify.");
                return;
            }
            
            DataRow row = ((DataRowView)dataGridView1.CurrentRow.DataBoundItem).Row;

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
                dt = UtilsHistory.GetAllHistorySP(connection);
                dataGridView1.DataSource = dt;
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (FormMode == 1) // Add mode
            {
                try
                {
                    if (!int.TryParse(tb_NumOfChild.Text, out int NumOfChild))
                    {
                        NumOfChild = 0;
                    }

                    bool mensesMonthly = chkb_MensesMonthly.Checked;

                    History history = new History
                    {
                        PatientID = Global.PID,
                        MaritalStatus = tb_MaritalStatus.Text,
                        Education = tb_Education.Text,
                        BehavioralHistory = tb_BehavioralHistory.Text,
                        Tobacco = tb_Tobacco.Text,
                        TobaccoQuantity = tb_TobaccoQuantity.Text,
                        TobaccoDuration = tb_TobaccoDuration.Text,
                        Alcohol = tb_Alcohol.Text,
                        AlcoholQuantity = tb_AlcoholQuantity.Text,
                        AlcoholDuration = tb_AlcoholDuration.Text,
                        Drug = tb_Drug.Text,
                        DrugType = tb_DrugType.Text,
                        DrugDuration = tb_DrugDuration.Text,
                        Dietary = tb_Dietary.Text,
                        BloodType = tb_BloodType.Text,
                        Rh = tb_Rh.Text,
                        // int conversion
                        NumberOfChildren = NumOfChild,
                        LMPStatus = tb_LMPStatus.Text,
                        // if mensesMonthly is true, use 1, otherwise use 0
                        MensesMonthlyYes = mensesMonthly ? 1 : 0,
                        MensesMonthlyNo = mensesMonthly ? 0 : 1,
                        MensesFreq = tb_MensesFreq.Text,
                        MedicalHistoryNotes = tb_MedHistoryNotes.Text,
                        HxObtainedBy = tb_ObtainedBy.Text
                    };
                    using (var connection = UtilsConnections.MakeConnectionLocal())
                    {
                        UtilsHistory.InsertHistorySP(connection, history);
                        dt = UtilsHistory.GetAllHistorySP(connection);
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (FormMode == 2) // Modify mode
            {
                try
                {
                    if (!int.TryParse(tb_NumOfChild.Text, out int NumOfChild))
                    {
                        NumOfChild = 0;
                    }

                    bool mensesMonthly = chkb_MensesMonthly.Checked;

                    History history = new History
                    {
                        PatientID = Global.PID,
                        MaritalStatus = tb_MaritalStatus.Text,
                        Education = tb_Education.Text,
                        BehavioralHistory = tb_BehavioralHistory.Text,
                        Tobacco = tb_Tobacco.Text,
                        TobaccoQuantity = tb_TobaccoQuantity.Text,
                        TobaccoDuration = tb_TobaccoDuration.Text,
                        Alcohol = tb_Alcohol.Text,
                        AlcoholQuantity = tb_AlcoholQuantity.Text,
                        AlcoholDuration = tb_AlcoholDuration.Text,
                        Drug = tb_Drug.Text,
                        DrugType = tb_DrugType.Text,
                        DrugDuration = tb_DrugDuration.Text,
                        Dietary = tb_Dietary.Text,
                        BloodType = tb_BloodType.Text,
                        Rh = tb_Rh.Text,
                        // int conversion
                        NumberOfChildren = NumOfChild,
                        LMPStatus = tb_LMPStatus.Text,
                        // if mensesMonthly is true, use 1, otherwise use 0
                        MensesMonthlyYes = mensesMonthly ? 1 : 0,
                        MensesMonthlyNo = mensesMonthly ? 0 : 1,
                        MensesFreq = tb_MensesFreq.Text,
                        MedicalHistoryNotes = tb_MedHistoryNotes.Text,
                        HxObtainedBy = tb_ObtainedBy.Text
                    };
                    using (var connection = UtilsConnections.MakeConnectionLocal())
                    {
                        UtilsHistory.UpdateHistorySP(connection, history);
                        dt = UtilsHistory.GetAllHistorySP(connection);
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (FormMode == 3) // Delete mode
            {
                try
                {
                    History history = new History
                    {
                        PatientID = Global.PID
                    };
                    using (var connection = UtilsConnections.MakeConnectionLocal())
                    {
                        UtilsHistory.DeleteHistorySP(connection, history);
                        dt = UtilsHistory.GetAllHistorySP(connection);
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Cannot save changes in view mode.");
                return;
            }
        }
    }
}
