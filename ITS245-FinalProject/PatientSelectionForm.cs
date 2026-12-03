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
    public partial class PatientSelectionForm : Form
    {
        MySqlConnection conn;
        DataTable dt;

        public PatientSelectionForm()
        {
            InitializeComponent();
        }

        public PatientSelectionForm(Form f)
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
        }
    }
}
