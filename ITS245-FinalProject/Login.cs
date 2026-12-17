using ITS245_FinalProject.Models;
using ITS245_FinalProject.Utils;
using MySql.Data.MySqlClient;
using Mysqlx.Session;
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
        MySqlConnection conn;

        public Login()
        {
            InitializeComponent();
        }

        public Login(Form f)
        {
            InitializeComponent();
            f.Close();
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            conn = UtilsConnections.MakeConnectionLocal();
            ActivityTracker.LogActivity(
            Global.UserID,
            "Login",
            "User successfully logged in"
             );

            try
            {
                string username = tb_User.Text;
                string password = tb_Password.Text;

                Models.Login newLogin = new Models.Login()
                {
                    UserName = username,
                    Password = password
                };

                if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Please enter both username and password.");
                    return;
                }
                else if (string.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show("Please enter username.");
                    return;
                }
                else if (string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Please enter password.");
                    return;
                }
                else if (UtilsLogin.AuthenticateLogin(conn, newLogin))
                {
                    MessageBox.Show("Login successful!");
                    Form form = new PatientSelection();
                    form.Show();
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
