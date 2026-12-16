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
    }
}
