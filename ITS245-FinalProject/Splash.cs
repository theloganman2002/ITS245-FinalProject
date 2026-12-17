using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ITS245_FinalProject
{
    public partial class Splash : Form
    {
        public Splash()
        {
            InitializeComponent();
        }

        private void btn_GoToLogin_Click(object sender, EventArgs e)
        {
            // Bypass to PatientSelection form for testing:
            // Form form = new PatientSelection();
            Form form = new Login();
            form.Show();
            this.Hide();
        }
    }
}
