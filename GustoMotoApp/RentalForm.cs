using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GustoMotoApp
{
    public partial class RentalForm: Form
    {
        public string MotorcycleName { get; set; }
        public int MotorcycleID { get; set; }
        public string MotocycleDescription { get; set; }
        public string MotorcycleEngine{ get; set; }
        public string MotorcycleSeat { get; set; }
        public string MotorcycleTrans { get; set; }
        public string MotorcycleFuel { get; set; }
        public string MotorcyclePrice { get; set; }
        public decimal MotorcyclePricePerDay { get; set; }
        public string MotorcycleImageName { get; set; }

        // renter info
        public string RenterFirstName { get; set; }
        public string RenterLastName { get; set; }
        public string RenterPhone { get; set; }
        public string RenterLicense { get; set; }
        public string RenterAddress { get; set; }

        public RentalForm()
        {
            InitializeComponent();
        }

        private void lnk_termsNcon_MouseEnter(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.DarkRed;
        }

        private void lnk_termsNcon_MouseLeave(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.Red;
        }

        private void lnk_rentAgreement_MouseEnter(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.DarkRed;
        }

        private void lnk_rentAgreement_MouseLeave(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.Red;
        }

        private void RentalForm_Load(object sender, EventArgs e)
        {
            lb_motorName.Text = MotorcycleName;
            lb_engine.Text = "Engine:                        " + MotorcycleEngine;
            lb_seat.Text = "Seats:                           " + MotorcycleSeat;
            lb_transmission.Text = "Transmission:               " + MotorcycleTrans;
            lb_fuel.Text = "Fuel:                            " + MotorcycleFuel;
            lb_price.Text = "Price:                         " + MotorcyclePrice;

            string basePath = @"C:\Users\KIANA KAE\source\repos\GustoMotoApp\";
            string fullPath = Path.Combine(basePath, MotorcycleImageName);

            if (File.Exists(fullPath))
            {
                pictureBox1.Image = Image.FromFile(fullPath);
            }

            if (!string.IsNullOrEmpty(Session.CurrentUserEmail))
            {
                using (SqlConnection conn = new SqlConnection(@"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
                {
                    conn.Open();
                    string query = "SELECT FirstName, LastName, PhoneNumber, Address FROM Users WHERE Email = @Email";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", Session.CurrentUserEmail);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        tb_fname.Text = reader["FirstName"].ToString();
                        tb_lname.Text = reader["LastName"].ToString();
                        tb_phone.Text = reader["PhoneNumber"].ToString();
                        tb_address.Text = reader["Address"].ToString();
                    }
                }
            }

            //Fetch the latest price from the database
            using (SqlConnection conn = new SqlConnection(@"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
            {
                conn.Open();
                string priceQuery = "SELECT PricePerDay FROM Motorcycles WHERE MotorID = @MotorID";
                using (SqlCommand cmd = new SqlCommand(priceQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@MotorID", MotorcycleID);
                    object result = cmd.ExecuteScalar();
                    if (result != null && decimal.TryParse(result.ToString(), out decimal latestPrice))
                    {
                        MotorcyclePricePerDay = latestPrice;
                        lb_price.Text = "Price:                         ₱" + MotorcyclePricePerDay.ToString("N2");
                    }
                }
            }

            UpdateRentalSummary();
        }

        private bool isUpdatingDates = false;

        public void UpdateRentalPeriod()
        {
            if (isUpdatingDates) return;
            isUpdatingDates = true;

            DateTime rentDate = dt_rentDate.Value;
            DateTime returnDate = dt_returnDate.Value;
            DateTime today = DateTime.Today;

            // Prevent selecting past rent date
            if (rentDate < today)
            {
                MessageBox.Show("Rent date cannot be in the past.", "Invalid Date",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                dt_rentDate.Value = today;
                isUpdatingDates = false;
                return;
            }

            // Validate return date
            if (returnDate <= rentDate)
            {
                MessageBox.Show("Return date must be after the rent date.", "Invalid Dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                dt_returnDate.Value = rentDate.AddDays(1);
                returnDate = dt_returnDate.Value;
            }

            // Calculate rental duration
            int rentDays = (returnDate - rentDate).Days;

            lb_rentDays.Text = "Rent Duration:\t" + rentDays + " day(s)";

            isUpdatingDates = false;
        }

        private void UpdateRentalSummary()
        {
            DateTime rentDate = dt_rentDate.Value;
            DateTime returnDate = dt_returnDate.Value;

            int rentDays = (returnDate - rentDate).Days;
            lb_motorSum.Text = "Motor:                " + MotorcycleName;
            lb_periodSum.Text = "Period:                " + rentDays + " day(s)";
            if (rentDays == 0)
            {
                lb_totalCost.Text = "Total Cost: ₱0";
                return;
            }

            decimal totalCost = MotorcyclePricePerDay * rentDays;
            lb_totalCost.Text = "Total Cost:           ₱" + totalCost.ToString("N2");

        }

        private void dt_rentDate_ValueChanged(object sender, EventArgs e)
        {
            if (isUpdatingDates) return;
            UpdateRentalPeriod();
            UpdateRentalSummary();
        }

        private void dt_returnDate_ValueChanged(object sender, EventArgs e)
        {
            if (isUpdatingDates) return;
            UpdateRentalPeriod();
            UpdateRentalSummary();
        }

        private void lnk_termsNcon_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string terms =
            @"TERMS AND CONDITIONS

            1. The renter must be at least 18 years old and hold a valid driver’s license.
            2. The renter is responsible for any damage, loss, or theft during the rental period.
            3. The motorcycle must be returned on or before the agreed return date.
            4. Late returns may result in additional charges.
            5. The motorcycle must be returned in good condition and with a full fuel tank.
            6. The renter must obey all traffic laws and is responsible for any violations.
            7. Payment is required in full before the motorcycle is released.
            8. The company is not liable for accidents, injuries, or loss of personal property.
            9. By confirming, the renter agrees to all the above terms and conditions.";

            MessageBox.Show(terms, "Terms and Conditions", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lnk_rentAgreement_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string agreement =
            @"RENTAL AGREEMENT

            This agreement is made between GustoMoto (the 'Lessor') and the customer (the 'Renter').

            1. The renter acknowledges that the motorcycle is in good condition upon release.
            2. The renter agrees to return the motorcycle on or before the return date.
            3. Any damage, loss, or accident during the rental period is the renter’s responsibility.
            4. The total cost is based on the daily rate multiplied by the number of rental days.
            5. The renter agrees to pay any penalties for late return or damage.
            6. The renter has read and agrees to the Terms and Conditions.
            7. Both parties acknowledge this as a binding agreement.";

            MessageBox.Show(agreement, "Rental Agreement", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_confirm_Click(object sender, EventArgs e)
        {   
            if (string.IsNullOrWhiteSpace(tb_fname.Text) ||
               string.IsNullOrWhiteSpace(tb_lname.Text) ||
               string.IsNullOrWhiteSpace(tb_phone.Text) ||
               string.IsNullOrWhiteSpace(tb_license.Text) ||
               string.IsNullOrWhiteSpace(tb_address.Text))
            {
                MessageBox.Show("Please complete all you information before proceeding.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (tb_fname.Text.Any(char.IsDigit) || tb_lname.Text.Any(char.IsDigit))
            {
                MessageBox.Show("Name cannot contain numbers.",
                    "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb_fname.Focus();
                return;
            }

            if (!tb_phone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Phone number must contain numbers only.",
                    "Invalid Phone Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb_phone.Focus();
                return;
            }

            if (!checkBox_agree.Checked)
            {
                MessageBox.Show("You must agree to the Terms and Conditions and Rental Agreement before proceeding.", "Agreement Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RenterFirstName = tb_fname.Text;
            RenterLastName = tb_lname.Text;
            RenterPhone = tb_phone.Text;
            RenterLicense = tb_license.Text;
            RenterAddress = tb_address.Text;

            DateTime rentDate = dt_rentDate.Value;
            DateTime returnDate = dt_returnDate.Value;
            int rentDays = (returnDate - rentDate).Days;
            if (rentDays == 0) rentDays = 1;

            //use latest price for calculation
            decimal totalCost = MotorcyclePricePerDay * rentDays;

            string paymentMethod = cb_paymentMethod.Text;
            string paymentStatus = (paymentMethod == "Cash") ? "Pending" : "Paid";

            string rentalStatus = rentDate > DateTime.Today ? "Booked" : "Active";

            

            using (SqlConnection conn = new SqlConnection(@"Server = MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
            {
                conn.Open();

                // Check if motorcycle is already booked in that date range
                // Check conflicts
                string conflictQuery = @"
                                    SELECT COUNT(*) 
                                    FROM Rentals 
                                    WHERE MotorID = @MotorID
                                      AND RentalStatus IN ('Active','Booked')
                                      AND NOT (@ReturnDate < RentDate OR @RentDate > ReturnDate)";

                using (SqlCommand cmdCheck = new SqlCommand(conflictQuery, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@MotorID", MotorcycleID);
                    cmdCheck.Parameters.AddWithValue("@RentDate", rentDate);
                    cmdCheck.Parameters.AddWithValue("@ReturnDate", returnDate);

                    int conflicts = (int)cmdCheck.ExecuteScalar();

                    if (conflicts > 0)
                    {
                        // Get next available date
                        string nextAvailableQuery = @"
                                    SELECT MIN(ReturnDate) AS NextAvailable
                                    FROM Rentals
                                    WHERE MotorID = @MotorID
                                      AND RentalStatus IN ('Active','Booked')
                                      AND ReturnDate >= @Today";

                        using (SqlCommand cmdNext = new SqlCommand(nextAvailableQuery, conn))
                        {
                            cmdNext.Parameters.AddWithValue("@MotorID", MotorcycleID);
                            cmdNext.Parameters.AddWithValue("@Today", DateTime.Today);

                            object nextAvailableObj = cmdNext.ExecuteScalar();
                            DateTime nextAvailable = nextAvailableObj != DBNull.Value
                                ? ((DateTime)nextAvailableObj).AddDays(1)
                                : DateTime.Today;

                            MessageBox.Show(
                                $"This motorcycle is already booked during your selected dates.\n" +
                                $"Next available start date: {nextAvailable:MMMM dd, yyyy}",
                                "Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning
                            );
                        }

                        return;
                    }

                    // Build full summary
                    string summary =
                        "RENTAL SUMMARY\n\n" +
                        "Renter Information:\n" +
                        $"  Name: {RenterFirstName} {RenterLastName}\n" +
                        $"  Phone: {RenterPhone}\n" +
                        $"  License: {RenterLicense}\n" +
                        $"  Address: {RenterAddress}\n\n" +

                        "Motorcycle Information:\n" +
                        $"  Model: {MotorcycleName}\n" +
                        $"  Engine: {MotorcycleEngine}\n" +
                        $"  Seats: {MotorcycleSeat}\n" +
                        $"  Transmission: {MotorcycleTrans}\n" +
                        $"  Fuel: {MotorcycleFuel}\n" +
                        $"  Daily Price: ₱{MotorcyclePricePerDay:N0}\n\n" +

                        "Rental Period:\n" +
                        $"  Rent Date: {rentDate:MMMM dd, yyyy}\n" +
                        $"  Return Date: {returnDate:MMMM dd, yyyy}\n" +
                        $"  Duration: {rentDays} day(s)\n\n" +

                        $"Payment Method: {paymentMethod}\n" +
                        $"Payment Status: {paymentStatus}\n\n" +

                        $"TOTAL COST: ₱{totalCost:N0}";

                    MessageBox.Show(summary, "Rental Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


                //insert info to rantals table
                string query = @"
                            INSERT INTO Rentals (
                                MotorID, UserID, RentDate, ReturnDate, TotalDays, TotalCost,
                                PaymentStatus, PaymentMethod, RentalStatus,
                                RenterFirstName, RenterLastName, RenterPhone, RenterLicense, RenterAddress
                            )
                            VALUES (
                                @MotorID, @UserID, @RentDate, @ReturnDate, @TotalDays, @TotalCost,
                                @PaymentStatus, @PaymentMethod, @RentalStatus,
                                @FirstName, @LastName, @PhoneNumber, @LicenseNumber, @Address
                            )";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", Session.CurrentUserID);
                    cmd.Parameters.AddWithValue("@MotorID", MotorcycleID);
                    cmd.Parameters.AddWithValue("@RentDate", rentDate);
                    cmd.Parameters.AddWithValue("@ReturnDate", returnDate);
                    cmd.Parameters.AddWithValue("@TotalDays", rentDays);
                    cmd.Parameters.AddWithValue("@TotalCost", totalCost);
                    cmd.Parameters.AddWithValue("@PaymentStatus", paymentStatus);
                    cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                    cmd.Parameters.AddWithValue("@FirstName", RenterFirstName);
                    cmd.Parameters.AddWithValue("@LastName", RenterLastName);
                    cmd.Parameters.AddWithValue("@PhoneNumber", RenterPhone);
                    cmd.Parameters.AddWithValue("@LicenseNumber", RenterLicense);
                    cmd.Parameters.AddWithValue("@Address", RenterAddress);
                    cmd.Parameters.AddWithValue("@RentalStatus", rentalStatus);
                    cmd.ExecuteNonQuery();
                }

                string newMotorStatus = (rentalStatus == "Active") ? "Rented" : "Booked";

                string updateMotor = "UPDATE Motorcycles SET Status = @Status WHERE MotorID = @MotorID";
                using (SqlCommand cmd2 = new SqlCommand(updateMotor, conn))
                {
                    cmd2.Parameters.AddWithValue("@Status", newMotorStatus);
                    cmd2.Parameters.AddWithValue("@MotorID", MotorcycleID);
                    cmd2.ExecuteNonQuery();
                }

                MessageBox.Show("Rental recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form1 mainForm = Application.OpenForms["Form1"] as Form1;
                if (mainForm != null)
                {
                    mainForm.LoadMotorcycles();
                }

                this.Close(); //rent form
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to cancel the rental process?", "Cancel Rental", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
