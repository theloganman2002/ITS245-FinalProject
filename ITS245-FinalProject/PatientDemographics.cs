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
    }
}
