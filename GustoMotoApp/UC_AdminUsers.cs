using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GustoMotoApp
{
    public partial class UC_AdminUsers: UserControl
    {
        public UC_AdminUsers()
        {
            InitializeComponent();
            LoadUsers();
        }

        public void LoadUsers()
        {
            dgv_users.AutoGenerateColumns = false;
            dgv_users.Rows.Clear();
            dgv_users.Columns.Clear();

            dgv_users.Columns.Add("UserID", "User ID");
            dgv_users.Columns.Add("Email", "Email");
            dgv_users.Columns.Add("Role", "Role");
            dgv_users.Columns.Add("Status", "Status");

            using (SqlConnection conn = new SqlConnection(@"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
            {
                conn.Open();

                string query = @"
            SELECT 
                U.UserID,
                U.Email,
                R.RoleName AS Role,
                U.UserStatus AS Status
            FROM Users U
            INNER JOIN Roles R ON U.RoleID = R.RoleID
            WHERE R.RoleName <> 'Admin'
        ";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dgv_users.Rows.Add(
                            reader["UserID"].ToString(),
                            reader["Email"].ToString(),
                            reader["Role"].ToString(),
                            reader["Status"].ToString()
                        );
                    }
                }
            }
        }
        private void btn_activateUser_Click(object sender, EventArgs e)
        {
            if (dgv_users.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            int userID = Convert.ToInt32(dgv_users.SelectedRows[0].Cells["UserID"].Value);
            string status = dgv_users.SelectedRows[0].Cells["Status"].Value.ToString();

            if (status == "Active")
            {
                MessageBox.Show("User is already active.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(@"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
            {
                conn.Open();
                string query = "UPDATE Users SET UserStatus = 'Active' WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("User activated successfully.");
            LoadUsers();
        }

        private void btn_deactivateUser_Click(object sender, EventArgs e)
        {
            if (dgv_users.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            int userID = Convert.ToInt32(dgv_users.SelectedRows[0].Cells["UserID"].Value);
            string status = dgv_users.SelectedRows[0].Cells["Status"].Value.ToString();

            if (status == "Inactive")
            {
                MessageBox.Show("User is already inactive.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(@"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
            {
                conn.Open();

                // check if renter has active rentals
                string checkRentalQuery = @"
                    SELECT COUNT(*) 
                    FROM Rentals 
                    WHERE UserID = @UserID 
                    AND RentalStatus = 'Active'";

                using (SqlCommand checkCmd = new SqlCommand(checkRentalQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@UserID", userID);
                    int activeRentals = (int)checkCmd.ExecuteScalar();

                    if (activeRentals > 0)
                    {
                        MessageBox.Show("This renter cannot be deactivated because they have an active rental.");
                        return;
                    }
                }

                //deactivate user
                string query = "UPDATE Users SET UserStatus = 'Inactive' WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("User deactivated successfully.");
            LoadUsers();
        }

        private void dgv_users_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
