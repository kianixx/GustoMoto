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
    public partial class UC_AdminDashboard: UserControl
    {
        private string connectionString = @"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True";
        public UC_AdminDashboard()
        {
            InitializeComponent();
            LoadDashboard();
        }

        public void LoadDashboard()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                lb_totalRentals.Text = ExecuteCount(conn,
                    "SELECT COUNT(*) FROM Rentals").ToString();

                lb_activeRentals.Text = ExecuteCount(conn,
                    "SELECT COUNT(*) FROM Rentals WHERE RentalStatus = 'Active'").ToString();

                lb_availableMotors.Text = ExecuteCount(conn,
                    "SELECT COUNT(*) FROM Motorcycles WHERE Status = 'Available'").ToString();

                decimal totalPenalty = ExecuteDecimal(conn,
                    "SELECT ISNULL(SUM(PenaltyCost), 0) FROM Rentals");

                lb_totalPenalty.Text = "₱" + totalPenalty.ToString("N2");
            }
        }

        private int ExecuteCount(SqlConnection conn, string query)
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private decimal ExecuteDecimal(SqlConnection conn, string query)
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private void UC_AdminDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
