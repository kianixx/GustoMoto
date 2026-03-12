using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.AccessControl;
using System.Data.SqlClient;

namespace GustoMotoApp
{

    public partial class RentalCard : UserControl
    {
        public string MotorID { get; set; }

        private string _rentalID;

        private string rentalStatusFromDB; // holds "Booked", "Active", "Completed", "Canceled"

        public string RentalStatusFromDB
        {
            get => rentalStatusFromDB;
            set
            {
                rentalStatusFromDB = value;
                UpdateStatus(); // automatically update the visual when set
            }
        }

        public string RentalID
        {
            get => _rentalID;
            set
            {
                _rentalID = value;
                lb_rentalID.Text = "Booking No.: " + value;
            }
        }

        public string MotorName
        {
            get => lb_name.Text;
            set => lb_name.Text = value;
        }

        public string Description
        {
            get => lb_description.Text;
            set => lb_description.Text = value;
        }

        //motor table
        public string Status
        {
            get => lb_status.Text;
            set
            {
                lb_status.Text = "Status: " + value;
                //UpdateStatus();
            }
        }

        public string RentDate
        {
            get => lb_rentDate.Text;
            set => lb_rentDate.Text = "Rent date: " + value;
        }

        public string ReturnDate
        {
            get => lb_returnDate.Text;
            set => lb_returnDate.Text = "Return date: " + value;
        }

        public string Duration
        {
            get => lb_duration.Text;
            set => lb_duration.Text = "Duration: " + value + " day(s)";
        }

        public string Cost
        {
            get => lb_total.Text;
            set => lb_total.Text = "Total Cost: ₱" + value;
        }

        public Image MotorImage
        {
            get => pb_bike.Image;
            set => pb_bike.Image = value;
        }

        public RentalCard()
        {
            InitializeComponent();
        }

        private void RentalCard_Load(object sender, EventArgs e)
        {

        }

        private void btn_return_Click(object sender, EventArgs e)
        {
            ReturnMotorcycle();
        }
        private void btn_cancelBooking_Click(object sender, EventArgs e)
        {
            btn_cancelBooking.Visible = (lb_status.Text.Contains("Booked"));

            DialogResult confirm = MessageBox.Show("Are you sure you want to cancel this booking?",
                                           "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(@"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
                {
                    conn.Open();

                    // 1️ Update Rentals table
                    string updateRental = "UPDATE Rentals SET RentalStatus = 'Cancelled' WHERE RentalID = @RentalID";
                    using (SqlCommand cmd = new SqlCommand(updateRental, conn))
                    {
                        cmd.Parameters.AddWithValue("@RentalID", RentalID);
                        cmd.ExecuteNonQuery();
                    }

                    // 2️ Update Motorcycle status
                    string updateMotor = "UPDATE Motorcycles SET Status = 'Available' WHERE MotorID = @MotorID";
                    using (SqlCommand cmd = new SqlCommand(updateMotor, conn))
                    {
                        cmd.Parameters.AddWithValue("@MotorID", MotorID);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Booking cancelled successfully!", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    UpdateStatus();

                    // Refresh main form
                    Form1 mainForm = this.FindForm() as Form1;
                    mainForm?.LoadMyrentals();
                    mainForm?.LoadMotorcycles();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cancelling booking: " + ex.Message);
            }
        }

        public void ReturnMotorcycle()
        {
            // Ask user for confirmation
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to return this motorcycle?",
                "Confirm Return",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(@"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
                {
                    conn.Open();

                    // -------------------------------
                    // 1. Compute late days and penalty
                    // -------------------------------
                    DateTime actualReturnDate = DateTime.Today;
                    DateTime expectedReturnDate = DateTime.Parse(lb_returnDate.Text.Replace("Return date: ", ""));

                    int lateDays = (actualReturnDate - expectedReturnDate).Days;
                    if (lateDays < 0) lateDays = 0;

                    string penaltyStatus = (lateDays > 0) ? "Late-Paid" : "None";

                    // Get price per day
                    decimal dailyRate = 0;
                    string getPriceQuery = "SELECT PricePerDay FROM Motorcycles WHERE MotorID = @MotorID";
                    using (SqlCommand priceCmd = new SqlCommand(getPriceQuery, conn))
                    {
                        priceCmd.Parameters.AddWithValue("@MotorID", MotorID);
                        object result = priceCmd.ExecuteScalar();
                        if (result != null) dailyRate = Convert.ToDecimal(result);
                    }

                    decimal latePenaltyRate = 1.25m; // multiplier for late days
                    decimal latePenaltyCost = lateDays * dailyRate * latePenaltyRate;

                    // -------------------------------
                    // 2. Get existing manual penalty (if any)
                    // -------------------------------
                    decimal manualPenalty = 0;
                    string getManualQuery = "SELECT ISNULL(PenaltyCost, 0) FROM Rentals WHERE RentalID = @RentalID";
                    using (SqlCommand manualCmd = new SqlCommand(getManualQuery, conn))
                    {
                        manualCmd.Parameters.AddWithValue("@RentalID", RentalID);
                        object manualResult = manualCmd.ExecuteScalar();
                        if (manualResult != null) manualPenalty = Convert.ToDecimal(manualResult);
                    }

                    // -------------------------------
                    // 3. Calculate total cost (base + penalties)
                    // -------------------------------
                    decimal baseCost = 0;
                    string getBaseQuery = "SELECT TotalCost FROM Rentals WHERE RentalID = @RentalID";
                    using (SqlCommand baseCmd = new SqlCommand(getBaseQuery, conn))
                    {
                        baseCmd.Parameters.AddWithValue("@RentalID", RentalID);
                        object baseResult = baseCmd.ExecuteScalar();
                        if (baseResult != null) baseCost = Convert.ToDecimal(baseResult);
                    }

                    decimal newTotalCost = baseCost + manualPenalty + latePenaltyCost;

                    // -------------------------------
                    // 4. Update Rentals table
                    // -------------------------------
                    string updateRental = @"
                UPDATE Rentals
                SET 
                    RentalStatus = 'Completed',
                    PenaltyStatus = @PenaltyStatus,
                    ActualReturnDate = @ActualReturnDate,
                    LateDays = @LateDays,
                    PenaltyCost = ISNULL(PenaltyCost, 0) + @LatePenalty,
                    TotalCost = @NewTotalCost,
                    PaymentStatus = CASE 
                                        WHEN PaymentMethod = 'Cash' THEN 'Paid' 
                                        ELSE PaymentStatus 
                                    END
                WHERE RentalID = @RentalID";

                    using (SqlCommand cmd = new SqlCommand(updateRental, conn))
                    {
                        cmd.Parameters.AddWithValue("@RentalID", RentalID);
                        cmd.Parameters.AddWithValue("@PenaltyStatus", penaltyStatus);
                        cmd.Parameters.AddWithValue("@ActualReturnDate", actualReturnDate);
                        cmd.Parameters.AddWithValue("@LateDays", lateDays);
                        cmd.Parameters.AddWithValue("@LatePenalty", latePenaltyCost);
                        cmd.Parameters.AddWithValue("@NewTotalCost", newTotalCost);
                        cmd.ExecuteNonQuery();
                    }

                    // -------------------------------
                    // 5. Update motorcycle status to available
                    // -------------------------------
                    string updateMotor = "UPDATE Motorcycles SET Status = 'Available' WHERE MotorID = @MotorID";
                    using (SqlCommand cmd2 = new SqlCommand(updateMotor, conn))
                    {
                        cmd2.Parameters.AddWithValue("@MotorID", MotorID);
                        cmd2.ExecuteNonQuery();
                    }

                    // -------------------------------
                    // 6. Notifications
                    // -------------------------------
                    if (lateDays > 0)
                    {
                        MessageBox.Show(
                            $"This return is {lateDays} day(s) late.\nLate Penalty Cost: ₱{latePenaltyCost:N2}",
                            "Late Return",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }

                    MessageBox.Show("Motorcycle returned successfully!", "Return Completed",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // -------------------------------
                    // 7. Refresh UI
                    // -------------------------------
                    Form1 mainForm = this.FindForm() as Form1;
                    if (mainForm != null)
                    {
                        mainForm.LoadMyrentals();
                        mainForm.LoadMotorcycles();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error returning the motorcycle: " + ex.Message);
            }
        }




        public void UpdateStatus()
        {
            DateTime rentDate = DateTime.Parse(lb_rentDate.Text.Replace("Rent date: ", ""));
            DateTime returnDate = DateTime.Parse(lb_returnDate.Text.Replace("Return date: ", ""));
            DateTime today = DateTime.Today;

            string status = rentalStatusFromDB; // Start with the status from DB

            //  Handle canceled rentals first
            if (status.Equals("Canceled", StringComparison.OrdinalIgnoreCase) ||
                status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                lb_status.Text = "Status: Canceled";
                lb_status.ForeColor = Color.Gray;
                btn_return.Visible = false;
                btn_cancelBooking.Visible = false;
                return;
            }

            //  Handle booked rentals (rent starts in the future)
            if (status.Equals("Booked", StringComparison.OrdinalIgnoreCase))
            {
                // If today is already rent date or later, switch to Active
                if (today >= rentDate && today <= returnDate)
                {
                    status = "Active";
                }
                else if (today > returnDate)
                {
                    // If rent and return dates are in the past without being active → Completed
                    status = "Completed";
                }
                else
                {
                    // Still future → Booked
                    lb_status.Text = "Status: Booked";
                    lb_status.ForeColor = Color.Blue;
                    btn_return.Visible = false;
                    btn_cancelBooking.Visible = true;
                    return;
                }
            }

            //  Handle active rentals
            if (status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                if (today > returnDate)
                {
                    // Past due → Late
                    lb_status.Text = "Status: Late - Please Return";
                    lb_status.ForeColor = Color.DarkRed;
                }
                else
                {
                    lb_status.Text = "Status: Active";
                    lb_status.ForeColor = Color.OrangeRed;
                }

                btn_return.Visible = true;
                btn_cancelBooking.Visible = false;
                return;
            }

            //  Handle completed rentals
            if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase))
            {
                lb_status.Text = "Status: Completed";
                lb_status.ForeColor = Color.Green;
                btn_return.Visible = false;
                btn_cancelBooking.Visible = false;
                return;
            }

            // fallback for unexpected statuses
            lb_status.Text = "Status: " + status;
            lb_status.ForeColor = Color.Black;
            btn_return.Visible = false;
            btn_cancelBooking.Visible = false;
        }

    }
}
