using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ITS245_FinalProject
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tb_User.Text) || string.IsNullOrWhiteSpace(tb_Password.Text))
                {
                    MessageBox.Show("Please enter both username and password.");
                    return;
                }
                else if (tb_User.Text == "admin" && tb_Password.Text == "password")
                {
                    MessageBox.Show("Login successful!");
                    //Form form = new PatientSelectionForm();
                    //form.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }
    }
}
