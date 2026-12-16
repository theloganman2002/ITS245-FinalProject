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
        }

        private void btn_Demographics_Click(object sender, EventArgs e)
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
                    Form form = new PatientDemographics();
                    form.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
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
    }
}
