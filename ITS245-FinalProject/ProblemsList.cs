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
    public partial class a : Form
    {
        MySqlConnection conn;
        DataTable dt;
        int FormMode = 0; // 0=View, 1=Add, 2=Modify

        public a()
        {
            InitializeComponent();
        }

        public a(Form f)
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
                    dt = UtilsPatient.GetAllProblemsSP(conn);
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

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            tb_ProbDescription.Text = dataGridView1.Rows[e.RowIndex].Cells["ProblemDescription"].Value.ToString();
            tb_ProbCode.Text = dataGridView1.Rows[e.RowIndex].Cells["ProblemCode"].Value.ToString();
            tb_ProbSeverity.Text = dataGridView1.Rows[e.RowIndex].Cells["ProblemSeverity"].Value.ToString();
            tb_ClinicalStatus.Text = dataGridView1.Rows[e.RowIndex].Cells["ClinicalStatus"].Value.ToString();
            tb_VerificationStatus.Text = dataGridView1.Rows[e.RowIndex].Cells["VerificationStatus"].Value.ToString();
            tb_OnsetNote.Text = dataGridView1.Rows[e.RowIndex].Cells["OnsetNote"].Value.ToString();
            tb_OnsetDate.Text = dataGridView1.Rows[e.RowIndex].Cells["OnsetDate"].Value.ToString();
            tb_ResolutionDate.Text = dataGridView1.Rows[e.RowIndex].Cells["ResolutionDate"].Value.ToString();
            tb_ProviderID.Text = dataGridView1.Rows[e.RowIndex].Cells["RecordedByProviderID"].Value.ToString();
            tb_RecordDateTime.Text = dataGridView1.Rows[e.RowIndex].Cells["RecordedDateTime"].Value.ToString();

            FormMode = 0; // View mode
        }

        private void btn_Modify_Click(object sender, EventArgs e)
        {
            FormMode = 2; // Modify mode
            UnlockControls();
        }
    }
}
