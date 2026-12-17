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
        public PatientDemographics()
        {
            InitializeComponent();
        }

        private void PatientDemographics_Load(object sender, EventArgs e)
        {
            ActivityTracker.LogActivity(
                Global.UserID,
                "PatientDemographics",
                "Visited Patient Demographics Form"
            );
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

        }

        private void btn_ProbList_Click(object sender, EventArgs e)
        {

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
