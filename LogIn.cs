
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace prison_systm
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            using (SqlConnection con = Database.GetConnection())
            {
                if (con == null) return;

                string query = @"
            SELECT Password
            FROM AuthorizedUsers
            WHERE Username = @Username
            AND IsActive = 1";
                try {

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string stored = reader["Password"].ToString();
                                if (password == stored)
                                {
                                    MessageBox.Show(
                                        "Login Successful!",
                                        "Success",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information
                                    );

                                    this.Hide();
                                    MainForm mainForm = new MainForm();
                                    mainForm.FormClosed += MainForm_FormClosed;
                                    mainForm.Show();
                                }
                                else
                                {
                                    throw new Exception();
                                }
                            }
                            else
                            {
                                throw new Exception();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                   "Invalid Username or Password!",
                   "Login Failed",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error
               );
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }

        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            MainForm main = (MainForm)sender;

            if (main.LoggedOut)
            {
                txtUsername.Clear();
                txtPassword.Clear();
                this.Show();
                txtUsername.Focus();
            }
            else
            {
                this.Close();
            }
        }


        public void ShowLoginError()
        {
            MessageBox.Show(
                   "Invalid Username or Password!",
                   "Login Failed",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error
               );
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}




