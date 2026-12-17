using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ITS245_FinalProject.Models;
using ITS245_FinalProject.Utils;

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

                    lst_procedures.DisplayMember = "Description";
                    lst_procedures.ValueMember = "ProcedureID";
                    lst_procedures.DataSource = dt;
                }

                lb_PtName2.Text = Global.PID.ToString() + ", " +
                    Global.FirstName + " " + Global.LastName;
            }
        }
    }
}

