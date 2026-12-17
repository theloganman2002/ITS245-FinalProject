using ITS245_FinalProject.Models;
using ITS245_FinalProject.Utils;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ITS245_FinalProject
{
    public partial class Procedures : Form
    {
        MySqlConnection conn;
        DataTable dt;

        int FormMode = 0; // 0=View, 1=Add, 2=Modify, 3=Delete
        public Procedures()
        {
            InitializeComponent();
        }

        public Procedures(Form f)
        {
            InitializeComponent();
            f.Close();
        }

        private void Procedures_Load(object sender, EventArgs e)
        {
            ActivityTracker.LogActivity(
                Global.UserID,
                "Procedures",
                "Visited Procedures Form"
            );

            try
            {
                using (conn = UtilsConnections.MakeConnectionLocal())
                {
                    dt = UtilsProcedures.GetProcedures(conn);

                    lst_procedures.DisplayMember = "ProcedureDescription";
                    lst_procedures.ValueMember = "PatientProcedureId";
                    lst_procedures.DataSource = dt;
                }

                lb_PtName2.Text = Global.PID.ToString() + ", " +
                    Global.FirstName + " " + Global.LastName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            FormMode = 0; // View mode

            LockControls();
            lst_procedures.ClearSelected();
            ClearFields();


            if (lst_procedures.SelectedItem == null)
            {
                return;
            }

            if (FormMode == 1 || FormMode == 2 || FormMode == 3)
            {
                return;
            }

            DataRowView row =
                lst_procedures.SelectedItem as DataRowView;

            if (row != null)
            {
                PopulateFields(row.Row);
            }

        }
        private void LockControls()
        {
            textBox1.ReadOnly = true;
            tb_description.ReadOnly = true;
            tb_notes.ReadOnly = true;

            textBox1.BackColor = Color.LightGray;
            tb_description.BackColor = Color.LightGray;
            tb_notes.BackColor = Color.LightGray;

            tb_DoctorId.ReadOnly = true;
            textBox1.ReadOnly = true;
            tb_ProcedureName.ReadOnly = true;
            tb_EncounterID.ReadOnly = true;

            dtp_PerformedDate.Enabled = false;
            cb_status.Enabled = false;

            tb_DoctorId.BackColor = Color.LightGray;
            textBox1.BackColor = Color.LightGray;
            tb_ProcedureName.BackColor = Color.LightGray;
            tb_EncounterID.BackColor = Color.LightGray;

            cb_status.BackColor = Color.LightGray;
        }

        private void UnlockControls()
        {
            textBox1.ReadOnly = true;
            tb_description.ReadOnly = false;
            tb_notes.ReadOnly = false;

            textBox1.BackColor = Color.LightGray;
            tb_description.BackColor = Color.White;
            tb_notes.BackColor = Color.White;

            tb_DoctorId.ReadOnly = false;
            textBox1.ReadOnly = false;
            tb_ProcedureName.ReadOnly = false;
            tb_EncounterID.ReadOnly = false;

            dtp_PerformedDate.Enabled = true;
            cb_status.Enabled = true;

            tb_DoctorId.BackColor = Color.White;
            textBox1.BackColor = Color.White;
            tb_ProcedureName.BackColor = Color.White;
            tb_EncounterID.BackColor = Color.White;

            cb_status.BackColor = Color.White;
        }

        private void ClearFields()
        {
            textBox1.Text = "";
            tb_description.Text = "";
            tb_notes.Text = "";
            tb_DoctorId.Text = "";
            tb_ProcedureName.Text = "";
            tb_EncounterID.Text = "";

            dtp_PerformedDate.Value = System.DateTime.Now;
            cb_status.SelectedIndex = -1;
        }

        private void PopulateFields(DataRow row)
        {
            textBox1.Text = row["PatientProcedureId"].ToString();
            tb_description.Text = row["ProcedureDescription"].ToString();
            tb_notes.Text = row["Notes"].ToString();
            tb_DoctorId.Text = row["DoctorId"].ToString();

            tb_ProcedureName.Text = row["ProcedureName"].ToString();

            tb_EncounterID.Text = row["EncounterId"].ToString();

            if (row["PerformedDate"] != DBNull.Value)
            {
                dtp_PerformedDate.Value =
                    Convert.ToDateTime(row["PerformedDate"]);
            }

            cb_status.Text = row["Status"].ToString();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            FormMode = 1; // Add mode

            lst_procedures.ClearSelected();
            ClearFields();
            UnlockControls();
        }

        private void btn_modify_Click(object sender, EventArgs e)
        {
            if (lst_procedures.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a procedure to modify.");
                return;
            }

            DataRowView row = lst_procedures.SelectedItem as DataRowView;

            if (row == null)
            {
                return;
            }

            FormMode = 2; // Modify mode

            PopulateFields(row.Row);
            UnlockControls();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (lst_procedures.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a procedure to delete.");
                return;
            }

            DataRowView row = lst_procedures.SelectedItem as DataRowView;

            if (row == null)
            {
                return;
            }

            FormMode = 3; // Delete mode

            PopulateFields(row.Row);
            LockControls();

            MessageBox.Show(
                "Click Save to mark this procedure as deleted.");
        }

        private void btn_undo_Click(object sender, EventArgs e)
        {
            FormMode = 0; // View mode

            LockControls();
            ClearFields();

            try
            {
                using (conn = UtilsConnections.MakeConnectionLocal())
                {
                    dt = UtilsProcedures.GetProcedures(conn);
                }

                lst_procedures.DataSource = null;
                lst_procedures.DisplayMember = "ProcedureDescription";
                lst_procedures.ValueMember = "PatientProcedureId";
                lst_procedures.DataSource = dt;

                lst_procedures.ClearSelected();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void RefreshProcedures()
        {
            using (conn = UtilsConnections.MakeConnectionLocal())
            {
                dt = UtilsProcedures.GetProcedures(conn);
            }

            lst_procedures.DataSource = null;
            lst_procedures.DisplayMember = "ProcedureDescription";
            lst_procedures.ValueMember = "PatientProcedureId";
            lst_procedures.DataSource = dt;

            lst_procedures.ClearSelected();
            ClearFields();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (FormMode == 0)
            {
                MessageBox.Show(
                    "Cannot save changes in View mode.");
                return;
            }

            try
            {
                if (FormMode == 1 || FormMode == 2)
                {
                    if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                        string.IsNullOrWhiteSpace(tb_DoctorId.Text) ||
                        string.IsNullOrWhiteSpace(tb_description.Text) ||
                        cb_status.SelectedIndex == -1)
                    {
                        MessageBox.Show(
                            "Please complete all required fields.");
                        return;
                    }
                }
                if (textBox1.Text.Length > 10 ||
                       tb_DoctorId.Text.Length > 75 ||
                       tb_ProcedureName.Text.Length > 128 ||
                       tb_description.Text.Length > 256 ||
                       tb_notes.Text.Length > 1000)
                {
                    MessageBox.Show(
                        "One or more entries are too long.");
                    return;
                }

                int encounterId = 0;

                if (!string.IsNullOrWhiteSpace(tb_EncounterID.Text))
                {
                    if (!int.TryParse(
                        tb_EncounterID.Text, out encounterId))
                    {
                        MessageBox.Show(
                            "Please enter a valid Encounter ID.");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
            






