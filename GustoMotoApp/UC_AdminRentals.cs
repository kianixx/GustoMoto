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
    public partial class UC_AdminRentals: UserControl
    {
        public UC_AdminRentals()
        {
            InitializeComponent();
            LoadRentals();
        }

        private string connectionString = @"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True";

        public void LoadRentals()
        {
            dgv_rentals.AutoGenerateColumns = false;
            dgv_rentals.Rows.Clear();
            dgv_rentals.Columns.Clear();

            dgv_rentals.Columns.Add("RentalID", "Rental ID");
            dgv_rentals.Columns.Add("RenterName", "Renter");
            dgv_rentals.Columns.Add("MotorcycleName", "Motorcycle");
            dgv_rentals.Columns.Add("StartDate", "Start Date");
            dgv_rentals.Columns.Add("EndDate", "End Date");
            dgv_rentals.Columns.Add("ReturnDate", "Returned At");
            dgv_rentals.Columns.Add("Status", "Status");
            dgv_rentals.Columns.Add("TotalPrice", "Total");
            dgv_rentals.Columns.Add("Penalty", "Penalty");
            dgv_rentals.Columns.Add("FinalAmount", "Final Amount");

            string query = @"
                        SELECT 
                            r.RentalID,
                            CONCAT(u.FirstName, ' ', u.LastName) AS RenterName,
                            m.Name AS MotorcycleName,
                            r.RentDate,
                            r.ReturnDate,
                            r.ActualReturnDate,
                            r.RentalStatus,
                            r.TotalCost,
                            r.PenaltyCost,
                            (r.TotalCost + r.PenaltyCost) AS FinalAmount
                        FROM Rentals r
                        JOIN Users u ON r.UserID = u.UserID
                        JOIN Motorcycles m ON r.MotorID = m.MotorID
                        ORDER BY r.RentalID DESC;
                             ";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    dgv_rentals.Rows.Add(
                        r["RentalID"],
                        r["RenterName"],
                        r["MotorcycleName"],
                        Convert.ToDateTime(r["RentDate"]).ToString("MM/dd/yyyy"),
                        Convert.ToDateTime(r["ReturnDate"]).ToString("MM/dd/yyyy"),
                        r["ActualReturnDate"] == DBNull.Value ? "—"
                            : Convert.ToDateTime(r["ActualReturnDate"]).ToString("MM/dd/yyyy"),
                        r["RentalStatus"],
                        r["TotalCost"],
                        r["PenaltyCost"],
                        r["FinalAmount"]
                    );
                }
            }
        }


        private void btn_cancel_Click(object sender, EventArgs e)
        {
            if (dgv_rentals.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a rental.");
                return;
            }

            string status = dgv_rentals.SelectedRows[0].Cells["Status"].Value.ToString();
            int rentalID = Convert.ToInt32(dgv_rentals.SelectedRows[0].Cells["RentalID"].Value);

            
            

            if (status == "Active")
            {
                MessageBox.Show("Active rentals cannot be cancelled.");
                return;
            }
            else if (status == "Completed")
            {
                MessageBox.Show("Completed rentals cannot be cancelled.");
                return;
            }
            else if (status == "Canceled")
            {
                MessageBox.Show("Rental is already cancelled.");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to cancel this rental?", "Confirm Cancellation", MessageBoxButtons.OKCancel);
            if (confirm != DialogResult.OK) return;

            if (status == "Booked")
            {
                string query = @"UPDATE Rentals SET RentalStatus = 'Canceled' WHERE RentalID = @RentalID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@RentalID", rentalID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            
            MessageBox.Show("Rental cancelled.");
            LoadRentals();
        }

        private void btn_penalty_Click(object sender, EventArgs e)
        {
            if (dgv_rentals.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a rental.");
                return;
            }

            int rentalID = Convert.ToInt32(
                dgv_rentals.SelectedRows[0].Cells["RentalID"].Value
            );

            Form_AddPenalty frm = new Form_AddPenalty();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                UPDATE Rentals
                SET 
                    PenaltyCost = ISNULL(PenaltyCost, 0) + @PenaltyCost,
                    PenaltyReason = @PenaltyReason
                WHERE RentalID = @RentalID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PenaltyCost", frm.PenaltyAmount);
                        cmd.Parameters.AddWithValue("@PenaltyReason", frm.PenaltyReason);
                        cmd.Parameters.AddWithValue("@RentalID", rentalID);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows == 0)
                        {
                            MessageBox.Show("Penalty update failed.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Penalty updated successfully.");
                LoadRentals();
            }
        }

        private void UC_AdminRentals_Load(object sender, EventArgs e)
        {

        }

        private void dgv_rentals_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_rentals.SelectedRows.Count == 0)
            {
                btn_penalty.Enabled = false;
                btn_penalty.Text = "Add Penalty";
                return;
            }

            string status = dgv_rentals.SelectedRows[0]
                            .Cells["Status"]
                            .Value
                            .ToString();

            // lock penalty button
            btn_penalty.Enabled = (status == "Active");
            btn_penalty.Text = (status == "Active")
                                ? "Add Penalty"
                                : "Penalty Locked";

            btn_penalty.BackColor = (status == "Active")
                                ? Color.DarkRed
                                : Color.Gray;
        }
    }
}
