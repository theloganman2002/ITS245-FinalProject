using ITS245_FinalProject.Models;
using ITS245_FinalProject.Utils;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Utilities.Collections;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ITS245_FinalProject
{
    public partial class Allergies : Form
    {
        MySqlConnection conn;
        DataTable dt;
        int FormMode = 0; // 0=View, 1=Add, 2=Modify, 3=Delete

        public Allergies()
        {
            InitializeComponent();
        }

        public Allergies(Form f)
        {
            InitializeComponent();
            f.Close();
        }

        private void Allergies_Load(object sender, EventArgs e)
        {
            ActivityTracker.LogActivity(
            Global.UserID,
            "Allergies",
            "Visited Allergies Form"
);
            try
            {
                using (conn = UtilsConnections.MakeConnectionLocal())
                {
                    dt = UtilsAllergies.GetAllergiesSP(conn);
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
            tb_Allergy.ReadOnly = true;
            tb_Symptoms.ReadOnly = true;
        }

        private void UnlockControls()
        {
            tb_Allergy.ReadOnly = false;
            tb_Symptoms.ReadOnly = false;
        }

        private void ClearFields()
        {
            tb_AllergyID.Text = "";
            tb_Allergy.Text = "";
            tb_Symptoms.Text = "";
        }

        private void PopulateFields(DataRow row)
        {
            tb_AllergyID.Text = row["AllergyID"].ToString();
            tb_Allergy.Text = row["Allergy"].ToString();
            tb_Symptoms.Text = row["Symptoms"].ToString();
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
                dt = UtilsAllergies.GetAllergiesSP(connection);
                dataGridView1.DataSource = dt;
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (FormMode == 1) // Add mode
            {
                try
                {
                    Allergy allergy = new Allergy()
                    {
                        PatientID = Global.PID,
                        AllergyName = tb_Allergy.Text,
                        Symptoms = tb_Symptoms.Text
                    };
                    using (conn = UtilsConnections.MakeConnectionLocal())
                    {
                        UtilsAllergies.InsertAllergySP(conn, allergy);
                        dt = UtilsAllergies.GetAllergiesSP(conn);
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
                    if (!int.TryParse(tb_AllergyID.Text, out int allergyid))
                    {
                        allergyid = 0;
                        MessageBox.Show("Allergy ID error! Select an allergy again.");
                        return;
                    }
                    Allergy allergy = new Allergy()
                    {
                        PatientID = Global.PID,
                        AllergyID = allergyid,
                        AllergyName = tb_Allergy.Text,
                        Symptoms = tb_Symptoms.Text
                    };
                    using (conn = UtilsConnections.MakeConnectionLocal())
                    {
                        UtilsAllergies.UpdateAllergySP(conn, allergy);
                        dt = UtilsAllergies.GetAllergiesSP(conn);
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
                    if (!int.TryParse(tb_AllergyID.Text, out int allergyid))
                    {
                        allergyid = 0;
                        MessageBox.Show("Allergy ID error! Select an allergy again.");
                    }
                    Allergy allergy = new Allergy()
                    {
                        PatientID = Global.PID,
                        AllergyID = allergyid,
                    };
                    using (conn = UtilsConnections.MakeConnectionLocal())
                    {
                        UtilsAllergies.DeleteAllergySP(conn, allergy);
                        dt = UtilsAllergies.GetAllergiesSP(conn);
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
