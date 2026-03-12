using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Reflection;

namespace GustoMotoApp
{
    public partial class LoginForm: Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string email = tb_email.Text.Trim();
            string password = tb_password.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter email and password.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(@"Server = MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
            {
                conn.Open();
                string query = "SELECT U.UserID, U.Email, U.UserStatus, R.RoleName FROM Users U INNER JOIN Roles R ON U.RoleID = R.RoleID WHERE U.Email = @Email AND U.Password = @Password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string status = reader["UserStatus"].ToString();

                        if (status != "Active")
                        {
                            MessageBox.Show("Your account is deactivated. Please contact an admin.");
                            return; //stops login
                        }

                        // Store user info in Session
                        Session.CurrentUserID = Convert.ToInt32(reader["UserID"]);
                        Session.CurrentUserEmail = reader["Email"].ToString();
                        Session.CurrentUserRole = reader["RoleName"].ToString();

                        MessageBox.Show("Login Successful! Role: " + Session.CurrentUserRole);

                        // Open the correct form based on role
                        if (Session.CurrentUserRole == "Admin")
                        {
                            Form1 mainForm = Application.OpenForms["Form1"] as Form1;
                            if (mainForm != null)
                            {
                                mainForm.ShowAdminPanel();
                            }
                        }
                        else if (Session.CurrentUserRole == "Renter")
                        {
                            Form1 mainForm = Application.OpenForms["Form1"] as Form1;
                            if (mainForm != null)
                            {
                                mainForm.ShowLoggedInUser(Session.CurrentUserName);
                                mainForm.LoadUserProfilePanel();
                            }
                            mainForm.UpdateNavbar();
                        }

                        this.Hide(); // hide login form
                    }
                    else
                    {
                        MessageBox.Show("Invalid email or password.");
                    }
                }
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            return;
        }


        private void lnk_toSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignupForm signup = new SignupForm();
            signup.Show();
            this.Hide();   // hide login form
        }
    }
}
