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


namespace GustoMotoApp
{
    public partial class SignupForm: Form
    {
        public SignupForm()
        {
            InitializeComponent();
        }

        private void SignupForm_Load(object sender, EventArgs e)
        {

        }

        private void btn_signup_Click(object sender, EventArgs e)
        {
            string fname = tb_fname.Text.Trim();
            string lname = tb_lname.Text.Trim();
            string email = tb_email.Text.Trim();
            string phone = tb_phone.Text.Trim();
            string address = tb_address.Text.Trim();
            string password = tb_password.Text.Trim();
            string confirm = tb_confirmPassword.Text.Trim();
            
            if(string.IsNullOrEmpty(fname) ||
               string.IsNullOrEmpty(lname) ||
               string.IsNullOrEmpty(email) ||
               string.IsNullOrEmpty(phone) ||
               string.IsNullOrEmpty(address) ||
               string.IsNullOrEmpty(password)) 
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.");
                tb_password.Focus();
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Password do not match.");
                return;
            }
            
            using(SqlConnection conn = new SqlConnection(@"Server = MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
            {
                conn.Open();
                string query = "INSERT INTO Users (Email, Password, FirstName, LastName, PhoneNumber, Address) VALUES (@Email, @Password, @FirstName, @LastName, @PhoneNumber, @Address)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FirstName", fname);
                cmd.Parameters.AddWithValue("@LastName", lname);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.AddWithValue("@PhoneNumber", phone);
                cmd.Parameters.AddWithValue("@Address", address);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Account created successfully!");
                    this.Close();

                    LoginForm login = new LoginForm();
                    login.Show();
                    this.Hide();
                }
                catch (SqlException ex)
                {
                    if(ex.Number == 2627)
                    {
                        MessageBox.Show("This email is already registered.");
                    } 
                    else
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }

        }

        private void lnk_toLogIn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (LoginForm login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    // When login succeeds, update navbar
                    Form1 main = Application.OpenForms["Form1"] as Form1;
                    if (main != null)
                    {
                        main.UpdateNavbar();
                        main.Show();
                    }
                }
            }
            this.Close();
        }

        private void tb_email_TextChanged(object sender, EventArgs e)
        {

        }

        private void lb_email_Click(object sender, EventArgs e)
        {

        }

        private void lb_newPassword_Click(object sender, EventArgs e)
        {

        }

        private void tb_password_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_confirmPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void lb_confirm_Click(object sender, EventArgs e)
        {

        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
