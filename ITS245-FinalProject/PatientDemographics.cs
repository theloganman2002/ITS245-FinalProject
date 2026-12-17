using Google.Protobuf.WellKnownTypes;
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
    public partial class PatientDemographics : Form
    {
        MySqlConnection conn;
        DataTable dt;
        int FormMode = 0; // 0=View, 1=Add, 2=Modify, 3=Delete

        public PatientDemographics()
        {
            InitializeComponent();
        }

        public PatientDemographics(Form f)
        {
            InitializeComponent();
            f.Close();
        }

        private void PatientDemographics_Load(object sender, EventArgs e)
        {
            ActivityTracker.LogActivity(
                Global.UserID,
                "PatientDemographics",
                "Visited Patient Demographics Form"
            );
            try
            {
                using (conn = UtilsConnections.MakeConnectionLocal())
                {
                    dt = UtilsPatient.GetPatientDemographicsSP(conn);
                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns["PatientID"].Visible = false;
                }
                if (Global.PID > 0)
                {
                    label1.Text = Global.PID.ToString() + ", " +
                    Global.FirstName + " " + Global.LastName;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            FormMode = 0; // View mode
            LockControls();
        }

        private void btn_patientselect_Click(object sender, EventArgs e)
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

        private void btn_allergies_Click(object sender, EventArgs e)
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

        private void btn_ProbList_Click(object sender, EventArgs e)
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

        private void LockControls()
        {
            tb_Citizen.ReadOnly = true;
            tb_City.ReadOnly = true;
            tb_Country.ReadOnly = true;
            tb_Email.ReadOnly = true;
            tb_Emergency.ReadOnly = true;
            tb_Employment.ReadOnly = true;
            tb_Ethnicity.ReadOnly = true;
            tb_FName.ReadOnly = true;
            tb_Gender.ReadOnly = true;
            tb_HospitalMR.ReadOnly = true;
            tb_LName.ReadOnly = true;
            tb_Married.ReadOnly = true;
            tb_MI.ReadOnly = true;
            tb_Phone.ReadOnly = true;
            tb_Primary.ReadOnly = true;
            tb_Referral.ReadOnly = true;
            tb_Religion.ReadOnly = true;
            tb_SSN.ReadOnly = true;
            tb_State.ReadOnly = true;
            tb_StreetAddy.ReadOnly = true;
            tb_Zip.ReadOnly = true;
        }

        private void UnlockControls()
        {
            tb_Citizen.ReadOnly = false;
            tb_City.ReadOnly = false;
            tb_Country.ReadOnly = false;
            tb_Email.ReadOnly = false;
            tb_Emergency.ReadOnly = false;
            tb_Employment.ReadOnly = false;
            tb_Ethnicity.ReadOnly = false;
            tb_FName.ReadOnly = false;
            tb_Gender.ReadOnly = false;
            tb_HospitalMR.ReadOnly = false;
            tb_LName.ReadOnly = false;
            tb_Married.ReadOnly = false;
            tb_MI.ReadOnly = false;
            tb_Phone.ReadOnly = false;
            tb_Primary.ReadOnly = false;
            tb_Referral.ReadOnly = false;
            tb_Religion.ReadOnly = false;
            tb_SSN.ReadOnly = false;
            tb_State.ReadOnly = false;
            tb_StreetAddy.ReadOnly = false;
            tb_Zip.ReadOnly = false;
        }

        private void ClearFields()
        {
            tb_Citizen.Text = "";
            tb_City.Text = "";
            tb_Country.Text = "";
            tb_Email.Text = "";
            tb_Emergency.Text = "";
            tb_Employment.Text = "";
            tb_Ethnicity.Text = "";
            tb_FName.Text = "";
            tb_Gender.Text = "";
            tb_HospitalMR.Text = "";
            tb_LName.Text = "";
            tb_Married.Text = "";
            tb_MI.Text = "";
            tb_Phone.Text = "";
            tb_Primary.Text = "";
            tb_Referral.Text = "";
            tb_Religion.Text = "";
            tb_SSN.Text = "";
            tb_State.Text = "";
            tb_StreetAddy.Text = "";
            tb_Zip.Text = "";
        }

        private void PopulateFields(DataRow row)
        {
            tb_Citizen.Text = row["Citizenship"].ToString();
            tb_City.Text = row["HomeCity"].ToString();
            tb_Country.Text = row["Country"].ToString();
            tb_Email.Text = row["EmailAddress"].ToString();
            tb_Emergency.Text = row["EmergencyPhoneNumber"].ToString();
            tb_Employment.Text = row["Citizenship"].ToString();
            tb_Ethnicity.Text = row["EthnicAssociation"].ToString();
            tb_FName.Text = row["PtFirstName"].ToString();
            tb_Gender.Text = row["Gender"].ToString();
            tb_HospitalMR.Text = row["HospitalMR"].ToString();
            tb_LName.Text = row["PtLastName"].ToString();
            tb_Married.Text = row["MaritalStatus"].ToString();
            tb_MI.Text = row["PtMiddleInitial"].ToString();
            tb_Phone.Text = row["PtHomePhone"].ToString();
            tb_Primary.Text = row["CurrentPrimaryHCPId"].ToString();
            tb_Referral.Text = row["Referral"].ToString();
            tb_Religion.Text = row["Religion"].ToString();
            tb_SSN.Text = row["SSN"].ToString();
            tb_State.Text = row["HomeState"].ToString();
            tb_StreetAddy.Text = row["HomeAddress"].ToString();
            tb_Zip.Text = row["HomeZip"].ToString();

            if (row["DOB"] != DBNull.Value)
            {
                dt_DOB.Value = Convert.ToDateTime(row["DOB"]);
            }
            else
            {
                return;
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            FormMode = 1; // Add mode
            ClearFields();
            UnlockControls();
        }

        private void btn_modify_Click(object sender, EventArgs e)
        {
            if (Global.PID > 0)
            {
                DataRow row = ((DataRowView)dataGridView1.SelectedRows[0].DataBoundItem).Row;
                FormMode = 2; // Modify mode
                PopulateFields(row);
                UnlockControls();
            }
            else
            {
                MessageBox.Show("Nothing to modify!" +
                    "Select a patient or add a record.");
                return;
            }
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (Global.PID > 0)
            {
                FormMode = 3; // Delete mode
                UnlockControls();
            }
            else
            {
                MessageBox.Show("Nothing to delete!" +
                    "Select a patient or add a record.");
                return;
            }
        }

        private void btn_Undo_Click(object sender, EventArgs e)
        {
            FormMode = 0; // View mode
            LockControls();
            ClearFields();
            // Refresh the DataGridView
            using (conn = UtilsConnections.MakeConnectionLocal())
            {
                dt = UtilsPatient.GetPatientDemographicsSP(conn);
                dataGridView1.DataSource = dt;
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            DateTime DOB = dt_DOB.Value;

            if (FormMode == 1) // Add Mode
            {
                try
                {
                    using (conn = UtilsConnections.MakeConnectionLocal())
                    {
                        Patient newPatient = new Patient()
                        {
                            Citizenship = tb_Citizen.Text,
                            HomeCity = tb_City.Text,
                            Country = tb_Country.Text,
                            EmailAddress = tb_Email.Text,
                            EmergencyPhoneNumber = tb_Emergency.Text,
                            EmploymentStatus = tb_Employment.Text,
                            EthnicAssociation = tb_Ethnicity.Text,
                            PtFirstName = tb_FName.Text,
                            Gender = tb_Gender.Text,
                            HospitalMR = tb_HospitalMR.Text,
                            PtLastName = tb_LName.Text,
                            MaritalStatus = tb_Married.Text,
                            PtMiddleInitial = tb_MI.Text,
                            PtHomePhone = tb_Phone.Text,
                            CurrentPrimaryHCPId = tb_Primary.Text,
                            Referral = tb_Referral.Text,
                            Religion = tb_Religion.Text,
                            SSN = tb_SSN.Text,
                            HomeState = tb_State.Text,
                            HomeAddress = tb_StreetAddy.Text,
                            HomeZip = tb_Zip.Text,
                            DOB = DOB
                        };
                        UtilsPatient.InsertPatientSP(conn, newPatient);

                        using (conn = UtilsConnections.MakeConnectionLocal())
                        {
                            dt = UtilsPatient.GetPatientDemographicsSP(conn);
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
                        Patient modPatient = new Patient()
                        {
                            PatientID = Global.PID,
                            Citizenship = tb_Citizen.Text,
                            HomeCity = tb_City.Text,
                            Country = tb_Country.Text,
                            EmailAddress = tb_Email.Text,
                            EmergencyPhoneNumber = tb_Emergency.Text,
                            EmploymentStatus = tb_Employment.Text,
                            EthnicAssociation = tb_Ethnicity.Text,
                            PtFirstName = tb_FName.Text,
                            Gender = tb_Gender.Text,
                            HospitalMR = tb_HospitalMR.Text,
                            PtLastName = tb_LName.Text,
                            MaritalStatus = tb_Married.Text,
                            PtMiddleInitial = tb_MI.Text,
                            PtHomePhone = tb_Phone.Text,
                            CurrentPrimaryHCPId = tb_Primary.Text,
                            Referral = tb_Referral.Text,
                            Religion = tb_Religion.Text,
                            SSN = tb_SSN.Text,
                            HomeState = tb_State.Text,
                            HomeAddress = tb_StreetAddy.Text,
                            HomeZip = tb_Zip.Text,
                            DOB = DOB
                        };
                        UtilsPatient.UpdatePatientSP(conn, modPatient);

                        using (conn = UtilsConnections.MakeConnectionLocal())
                        {
                            dt = UtilsPatient.GetPatientDemographicsSP(conn);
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
                    
                    // Deletion confirmation
                    DialogResult result = MessageBox.Show(
                        "Are you sure you want to delete this patient record?", // message
                        "Confirm Delete", // title
                        MessageBoxButtons.YesNo, // buttons
                        MessageBoxIcon.Warning // icon
                        );

                    if (result == DialogResult.Yes)
                    {
                        using (conn = UtilsConnections.MakeConnectionLocal())
                        {
                            UtilsPatient.DeletePatientSP(conn);
                            MessageBox.Show("Patient record deleted!");
                            dt = UtilsPatient.GetPatientDemographicsSP(conn);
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
                MessageBox.Show("Cannot save changes in view mode.");
                return;
            }
        }
    }
}
