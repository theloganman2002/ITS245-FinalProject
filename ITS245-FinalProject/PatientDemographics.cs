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
                label1.Text = Global.PID.ToString() + ", " +
                Global.FirstName + " " + Global.LastName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            FormMode = 0; // View mode
            // LockControls();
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
            tb_HosptialMR.ReadOnly = true;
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
            tb_Citizen.ReadOnly = true;
            tb_City.ReadOnly = true;
            tb_Country.ReadOnly = true;
            tb_Email.ReadOnly = true;
            tb_Emergency.ReadOnly = true;
            tb_Employment.ReadOnly = true;
            tb_Ethnicity.ReadOnly = true;
            tb_FName.ReadOnly = true;
            tb_Gender.ReadOnly = true;
            tb_HosptialMR.ReadOnly = true;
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
            tb_HosptialMR.Text = "";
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
            tb_Citizen.Text = "";
            tb_City.Text = "";
            tb_Country.Text = "";
            tb_Email.Text = "";
            tb_Emergency.Text = "";
            tb_Employment.Text = "";
            tb_Ethnicity.Text = "";
            tb_FName.Text = "";
            tb_Gender.Text = "";
            tb_HosptialMR.Text = "";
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

        private void btn_add_Click(object sender, EventArgs e)
        {

        }

        private void btn_modify_Click(object sender, EventArgs e)
        {

        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {

        }

        private void btn_Undo_Click(object sender, EventArgs e)
        {

        }

        private void btn_save_Click(object sender, EventArgs e)
        {

        }
    }
}
