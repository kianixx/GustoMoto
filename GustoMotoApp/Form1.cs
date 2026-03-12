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
using static System.Collections.Specialized.BitVector32;
using System.IO;

namespace GustoMotoApp
{
    public partial class Form1: Form
    {
        SqlConnection sqlConnection = new SqlConnection(@"Server = MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True");

        public Form1()
        {
            InitializeComponent();

            //assign motor tag
            btn_rentCick125.Tag = 1;
            btn_rentBeat.Tag = 2;
            btn_rentADV.Tag = 3;
            btn_rentGravis.Tag = 4;
            btn_rentPG1.Tag = 5;
            btn_rentFazzio.Tag = 6;

            sqlConnection.Open();
            LoadMotorcycles();
            UpdateRentalStatuses();
            UpdateMotorStatuses();
            LoadControl(ucDashboard);
        }

        private void lb_brand_Click(object sender, EventArgs e)
        {

        }

        //buttons hover
        private void btn_login_MouseEnter(object sender, EventArgs e)
        {
            btn_login.BackColor = Color.Firebrick;
        }

        private void btn_login_MouseLeave(object sender, EventArgs e)
        {
            btn_login.BackColor = Color.DarkRed;
        }
        private void btn_rentNow_MouseEnter(object sender, EventArgs e)
        {
            btn_rentNow.BackColor = Color.Firebrick;
        }

        private void btn_rentNow_MouseLeave(object sender, EventArgs e)
        {
            btn_login.BackColor = Color.DarkRed;
        }


//link labels hover
        private void lnk_home_MouseEnter(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.Red;
        }

        private void lnk_home_MouseLeave(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.White;
        }

        private void lnk_motorcycles_MouseEnter(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.Red;
        }

        private void lnk_motorcycles_MouseLeave(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.White;
        }

        private void lnk_about_MouseEnter(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.Red;
        }

        private void lnk_about_MouseLeave(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.White;
        }

        private void lnk_contact_MouseEnter(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.Red;
        }

        private void lnk_contact_MouseLeave(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.White;
        }

        private void lnk_signIn_MouseEnter(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.Red;
        }

        private void lnk_signIn_MouseLeave(object sender, EventArgs e)
        {
            (sender as LinkLabel).LinkColor = Color.White;
        }

        //Form load
        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateRentalStatuses();
            UpdateMotorStatuses();
            lnk_home.LinkColor = Color.Red;

            lnk_myRentals.Visible = false;
        }

        //event handler
        private void lnk_home_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnl_motorcycles.Visible = false;
            pnl_home.Visible = true;
            pnl_myRentals.Visible = false;
        }
        private void lnk_motorcycles_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            lnk_motorcycles.LinkColor = Color.Red;
            pnl_home.Visible = false;
            pnl_motorcycles.Visible = true;
            pnl_myRentals.Visible = false;
        }

        private void lnk_myRentals_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnl_myRentals.Visible = true;
            UpdateRentalStatuses();
            LoadMyrentals();
            flowLayoutPanel_MyRentals.BringToFront();
            
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        //log in chuchu
        private void btn_login_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Session.CurrentUserEmail))
            {
                // Not logged in, open LoginForm
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        // Login succeeded
                        UpdateNavbar();
                        lb_welcome.Visible = true;
                        pb_userIcon.Visible = true;

                        LoadUserProfilePanel(); // populate the panel with user info
                    }
                }
            }
            else
            {
                // Logged in → log out
                if (MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Session.Clear();
                    UpdateNavbar();
                    MessageBox.Show("You have logged out successfully.");
                    lb_welcome.Visible = false;
                    pb_userIcon.Visible = false;
                    pnl_profile.Visible = false;
                    pnl_myRentals.Visible = false; 
                }
            }


        }

        private void lnk_signIn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignupForm signup = new SignupForm();
            signup.Show();  // open signup form   
        }

        
        private void btn_rentNow_Click(object sender, EventArgs e)
        {
            if (!EnsureLoggedIn()) return;

            pnl_motorcycles.Show();
        }

        //ensure that youre logged in
        private bool EnsureLoggedIn()
        {
            if (string.IsNullOrEmpty(Session.CurrentUserEmail))
            {
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        // Login succeeded
                        UpdateNavbar();
                        return true;
                    }
                    else
                    {
                        // Login canceled
                        return false;
                    }
                }
            }
            return true; // Already logged in
        }



        //motorycles
        public void LoadMotorcycles()
        {
            UpdateRentalStatuses();
            string query = "SELECT * FROM Motorcycles ORDER BY MotorID";

            using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                int count = 1;

                while (reader.Read())
                {
                    string name = reader["Name"].ToString();
                    string price = "₱" + reader["PricePerDay"].ToString() + " / day";
                    string status = reader["Status"].ToString();

                    if (count == 1)
                    {
                        lb_motor1.Text = name;
                        lb_price1.Text = price;

                        // Update button text and enable/disable based on status
                        btn_rentCick125.Enabled = status != "Rented";
                        btn_rentCick125.Text = (status == "Rented") ? "Rented" : "Rent Now";
                        btn_rentCick125.Tag = Convert.ToInt32(reader["MotorID"]);

                        lb_engine1.Text = "Engine: " + reader["Engine"].ToString();
                        lb_seats1.Text = "Seats: " + reader["Seats"].ToString();
                        lb_transmission1.Text = "Transmission: " + reader["Transmission"].ToString();
                        lb_fuel1.Text = "Fuel: " + reader["Fuel"].ToString();

                        string imgPath = reader["ImagePath"].ToString();
                        if (!string.IsNullOrEmpty(imgPath) && System.IO.File.Exists(imgPath))
                        {
                            if (pic_moto1.Image != null) pic_moto1.Image.Dispose();
                            pic_moto1.Image = Image.FromFile(imgPath);  
                            pic_moto1.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                        else
                        {
                            pic_moto1.Image = null; 
                        }
                    }
                    else if (count == 2)
                    {
                        lb_motor2.Text = name;
                        lb_price2.Text = price;

                        btn_rentBeat.Enabled = status != "Rented";
                        btn_rentBeat.Text = (status == "Rented") ? "Rented" : "Rent Now";
                        btn_rentBeat.Tag = Convert.ToInt32(reader["MotorID"]);

                        lb_engine2.Text = "Engine: " + reader["Engine"].ToString();
                        lb_seats2.Text = "Seats: " + reader["Seats"].ToString();
                        lb_transmission2.Text = "Transmission: " + reader["Transmission"].ToString();
                        lb_fuel2.Text = "Fuel: " + reader["Fuel"].ToString();

                        string imgPath = reader["ImagePath"].ToString();
                        if (!string.IsNullOrEmpty(imgPath) && System.IO.File.Exists(imgPath))
                        {
                            if (pic_moto2.Image != null) pic_moto2.Image.Dispose();
                            pic_moto2.Image = Image.FromFile(imgPath);  
                        }
                        else
                        {
                            pic_moto2.Image = null; 
                        }
                    }
                    else if (count == 3)
                    {
                        lb_motor3.Text = name;
                        lb_price3.Text = price;

                        btn_rentADV.Enabled = status != "Rented";
                        btn_rentADV.Text = (status == "Rented") ? "Rented" : "Rent Now";
                        btn_rentADV.Tag = Convert.ToInt32(reader["MotorID"]);

                        lb_engine3.Text = "Engine: " + reader["Engine"].ToString();
                        lb_seats3.Text = "Seats: " + reader["Seats"].ToString();
                        lb_transmission3.Text = "Transmission: " + reader["Transmission"].ToString();
                        lb_fuel3.Text = "Fuel: " + reader["Fuel"].ToString();

                        string imgPath = reader["ImagePath"].ToString();
                        if (!string.IsNullOrEmpty(imgPath) && System.IO.File.Exists(imgPath))
                        {   
                            if (pic_moto3.Image != null) pic_moto3.Image.Dispose();
                            pic_moto3.Image = Image.FromFile(imgPath);  
                        }
                        else
                        {
                            pic_moto3.Image = null; 
                        }
                    }
                    else if (count == 4)
                    {
                        lb_motor4.Text = name;
                        lb_price4.Text = price;

                        btn_rentGravis.Enabled = status != "Rented";
                        btn_rentGravis.Text = (status == "Rented") ? "Rented" : "Rent Now";
                        btn_rentGravis.Tag = Convert.ToInt32(reader["MotorID"]);

                        lb_engine4.Text = "Engine: " + reader["Engine"].ToString();
                        lb_seats4.Text = "Seats: " + reader["Seats"].ToString();
                        lb_transmission4.Text = "Transmission: " + reader["Transmission"].ToString();
                        lb_fuel4.Text = "Fuel: " + reader["Fuel"].ToString();

                        string imgPath = reader["ImagePath"].ToString();
                        if (!string.IsNullOrEmpty(imgPath) && System.IO.File.Exists(imgPath))
                        {
                            if (pic_moto4.Image != null) pic_moto4.Image.Dispose();
                            pic_moto4.Image = Image.FromFile(imgPath); 
                        }
                        else
                        {
                            pic_moto4.Image = null; 
                        }
                    }
                    else if (count == 5)
                    {
                        lb_motor5.Text = name;
                        lb_price5.Text = price;

                        btn_rentPG1.Enabled = status != "Rented";
                        btn_rentPG1.Text = (status == "Rented") ? "Rented" : "Rent Now";
                        btn_rentPG1.Tag = Convert.ToInt32(reader["MotorID"]);

                        lb_engine5.Text = "Engine: " + reader["Engine"].ToString();
                        lb_seats5.Text = "Seats: " + reader["Seats"].ToString();
                        lb_transmission5.Text = "Transmission: " + reader["Transmission"].ToString();
                        lb_fuel5.Text = "Fuel: " + reader["Fuel"].ToString();

                        string imgPath = reader["ImagePath"].ToString();
                        if (!string.IsNullOrEmpty(imgPath) && System.IO.File.Exists(imgPath))
                        {
                            if (pic_moto5.Image != null) pic_moto5.Image.Dispose();
                            pic_moto5.Image = Image.FromFile(imgPath);  
                        }
                        else
                        {
                            pic_moto5.Image = null; 
                        }
                    }
                    else if (count == 6)
                    {
                        lb_motor6.Text = name;
                        lb_price6.Text = price;

                        btn_rentFazzio.Enabled = status != "Rented";
                        btn_rentFazzio.Text = (status == "Rented") ? "Rented" : "Rent Now";
                        btn_rentFazzio.Tag = Convert.ToInt32(reader["MotorID"]);

                        lb_engine6.Text = "Engine: " + reader["Engine"].ToString();
                        lb_seats6.Text = "Seats: " + reader["Seats"].ToString();
                        lb_transmission6.Text = "Transmission: " + reader["Transmission"].ToString();
                        lb_fuel6.Text = "Fuel: " + reader["Fuel"].ToString();

                        string imgPath = reader["ImagePath"].ToString();
                        if (!string.IsNullOrEmpty(imgPath) && System.IO.File.Exists(imgPath))
                        {
                            if (pic_moto6.Image != null) pic_moto6.Image.Dispose();
                            pic_moto6.Image = Image.FromFile(imgPath);  
                            pic_moto6.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                        else
                        {
                            pic_moto6.Image = null; 
                        }
                    }
                    count++;
                }
            }
        }

        //nav bar update
        public void UpdateNavbar()
        {
            if (!string.IsNullOrEmpty(Session.CurrentUserEmail))
            {
                // User is logged in
                lnk_signIn.Visible = false; 
                btn_login.Text = "Log Out"; 
                lnk_myRentals.Visible = true; 
            }
            else
            {
                // User is not logged in
                lnk_signIn.Visible = true;
                btn_login.Text = "Log In";
                lnk_myRentals.Visible = false;
            }
        }

        //for rent buttons
        private void RentMotorcycle(int motorID)
        {
            if (string.IsNullOrEmpty(Session.CurrentUserEmail))
            {
                MessageBox.Show("Please log in before renting.");
                LoginForm login = new LoginForm();
                login.Show();
                return;
            }

            // Check if user has active rental
            using (SqlConnection conn = new SqlConnection(@"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
            {
                conn.Open();
                string checkActive = "SELECT COUNT(*) FROM Rentals WHERE UserID = @UserID AND RentalStatus = 'Active'";
                using (SqlCommand cmd = new SqlCommand(checkActive, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", Session.CurrentUserID);
                    int activeRentals = (int)cmd.ExecuteScalar();
                    if (activeRentals > 0)
                    {
                        MessageBox.Show("You already have an active rental. Please return the motorcycle before renting another.",
                            "Active Rental", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Get motorcycle info from DB
                string query = @"SELECT MotorID, Name, PricePerDay, Status, ImagePath, Engine, Seats, Transmission, Fuel
                 FROM Motorcycles
                 WHERE MotorID = @MotorID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MotorID", motorID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            RentalForm rent = new RentalForm();
                            rent.MotorcycleName = reader["Name"].ToString();
                            rent.MotorcycleEngine = reader["Engine"].ToString();
                            rent.MotorcycleSeat = reader["Seats"].ToString();
                            rent.MotorcycleTrans = reader["Transmission"].ToString();
                            rent.MotorcycleFuel = reader["Fuel"].ToString();
                            rent.MotorcyclePrice = "₱" + reader["PricePerDay"].ToString() + " / day";
                            rent.MotorcycleImageName = reader["ImagePath"].ToString();
                            rent.MotorcycleID = motorID;
                            rent.ShowDialog();
                        }
                    }
                }
            }
        }


        // rent buttons
        private void btn_rentCick125_Click(object sender, EventArgs e)
        {
            RentMotorcycle((int)btn_rentCick125.Tag);
            //if (string.IsNullOrEmpty(Session.CurrentUserEmail))
            //{
            //    MessageBox.Show("Please log in before renting.");
            //    LoginForm login = new LoginForm();
            //    login.Show();
            //    return;
            //}

            ////check if there is an active rental na
            //using (SqlConnection conn = new SqlConnection(@"Server = MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
            //{
            //    conn.Open();

            //    string checkActive = "SELECT COUNT(*) FROM Rentals WHERE UserID = @UserID AND RentalStatus = 'Active'";
            //    using (SqlCommand cmd = new SqlCommand(checkActive, conn))
            //    {
            //        cmd.Parameters.AddWithValue("@UserID", Session.CurrentUserID);
            //        int activeRentals = (int)cmd.ExecuteScalar();

            //        if (activeRentals > 0)
            //        {
            //            MessageBox.Show("You already have an active rental. Please return the motorcycle before renting another.",
            //                "Active Rental", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //            return;
            //        }
            //    }
            //}

            //RentalForm rent = new RentalForm();
            //rent.MotorcycleName = "Honda Click 125";
            //rent.MotorcycleEngine = "125cc";
            //rent.MotorcycleSeat = "2";
            //rent.MotorcycleTrans = "Automatic";
            //rent.MotorcycleFuel = "Gasoline";
            //rent.MotorcyclePrice = "₱500 / day";
            //rent.MotorcycleImageName = "click.png";
            //rent.MotorcycleID = 1;
            //rent.ShowDialog(); // show it as a dialog
        }

        private void btn_rentBeat_Click(object sender, EventArgs e)
        {
            RentMotorcycle((int)btn_rentBeat.Tag);
        }

        private void btn_rentADV_Click(object sender, EventArgs e)
        {
            RentMotorcycle((int)btn_rentADV.Tag);
        }

        private void btn_rentGravis_Click(object sender, EventArgs e)
        {
            RentMotorcycle((int)btn_rentGravis.Tag);
        }

        private void btn_rentPG1_Click(object sender, EventArgs e)
        {
            RentMotorcycle((int)btn_rentPG1.Tag);
        }

        private void btn_rentFazzio_Click(object sender, EventArgs e)
        {
            RentMotorcycle((int)btn_rentFazzio.Tag);
        }

        //wala pa ni nahuman
        public void LoadMyrentals() 
        {
            flowLayoutPanel_MyRentals.Controls.Clear();

            try
            {
                using(SqlConnection conn = new SqlConnection(@"Server = MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
                {
                    conn.Open();
                    string query = @"
                                SELECT 
                                    r.RentalID,
                                    r.MotorID,
                                    r.RentDate,
                                    r.ReturnDate,
                                    r.TotalDays,
                                    r.TotalCost,
                                    r.RentalStatus,
                                    m.Name AS MotorName,
                                    m.Description,
                                    m.ImagePath,
                                    m.Status,
                                    u.Email AS RenterEmail
                                FROM Rentals r
                                INNER JOIN Motorcycles m ON r.MotorID = m.MotorID
                                INNER JOIN Users u ON r.UserID = u.UserID
                                WHERE u.Email = @Email
                                ORDER BY r.RentDate DESC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", Session.CurrentUserEmail);

                    SqlDataReader reader = cmd.ExecuteReader();
                    while(reader.Read())
                    {
                        RentalCard card = new RentalCard();

                        // Assign data to your RentalCard properties
                        card.RentalID = reader["RentalID"].ToString();
                        card.MotorID = reader["MotorID"].ToString();
                        card.MotorName = reader["MotorName"].ToString();
                        card.Description = reader["Description"].ToString();
                        card.RentDate = Convert.ToDateTime(reader["RentDate"]).ToString("MM/dd/yyyy");
                        card.ReturnDate = Convert.ToDateTime(reader["ReturnDate"]).ToString("MM/dd/yyyy");

                        //rent duration
                        TimeSpan duration = Convert.ToDateTime(reader["ReturnDate"]) - Convert.ToDateTime(reader["RentDate"]);
                        card.Duration = duration.Days.ToString();

                        //cost
                        card.Cost = Convert.ToDecimal(reader["TotalCost"]).ToString("N2");

                        string rentalStatus = reader["RentalStatus"].ToString();
                        card.RentalStatusFromDB = rentalStatus;   //triggers UpdateStatus()


                        string imagePath = reader["ImagePath"].ToString();
                        if (File.Exists(imagePath))
                            card.MotorImage = Image.FromFile(imagePath);

                        card.Margin = new Padding(15);
                        flowLayoutPanel_MyRentals.Controls.Add(card); 

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rentals: " + ex.Message);
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pb_userIcon_Click(object sender, EventArgs e)
        {
            pnl_profile.Visible = !pnl_profile.Visible;
            pnl_profile.BringToFront();
        }

        //load user profile(naka panel)
        public void LoadUserProfilePanel()
        {
            if (Session.CurrentUserID == 0) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(@"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
                {
                    conn.Open();
                    string query = @"
                SELECT FirstName, LastName, Email, PhoneNumber, Address 
                FROM Users 
                WHERE UserID = @UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", Session.CurrentUserID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fullName = $"{reader["FirstName"]} {reader["LastName"]}";
                                lb_name.Text = fullName;
                                lb_email.Text = reader["Email"].ToString();
                                lb_phone.Text = reader["PhoneNumber"].ToString();
                                lb_address.Text = reader["Address"].ToString();

                                // Update welcome label
                                lb_welcome.Text = $"Hello, {reader["FirstName"]}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile info: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ShowLoggedInUser(string userName)
        {
            lb_welcome.Text = "Welcome, " + userName;
            lb_welcome.Visible = true;
            pb_userIcon.Visible = true;
        }


        private void UpdateRentalStatuses()
        {
            using (SqlConnection conn = new SqlConnection(@"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
            {
                conn.Open();

                string smartUpdate = @"
                            -- 1️. Booked → Active when rental start date arrives
                            UPDATE Rentals
                            SET RentalStatus = 'Active'
                            WHERE RentalStatus = 'Booked'
                              AND RentDate <= CAST(GETDATE() AS date);

                            -- 2️. Motor becomes Rented when rental becomes Active
                            UPDATE Motorcycles
                            SET Status = 'Rented'
                            WHERE MotorID IN (
                                SELECT MotorID FROM Rentals
                                WHERE RentalStatus = 'Active'
                            );

                            -- DO NOT auto-complete Active rentals even if late!!
                            -- They stay Active until returned manually
                            ";

                SqlCommand cmd = new SqlCommand(smartUpdate, conn);
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateMotorStatuses()
        {
            using (SqlConnection conn = new SqlConnection(@"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True"))
            {
                conn.Open();

                string query = @"
                            -- If rental is Active or Late → Motor is Rented
                            UPDATE Motorcycles
                            SET Status = 'Rented'
                            WHERE MotorID IN (
                                SELECT MotorID FROM Rentals
                                WHERE RentalStatus IN ('Active', 'Late')
                            );

                            -- If no active/late rentals exist → Motor is Available
                            UPDATE Motorcycles
                            SET Status = 'Available'
                            WHERE MotorID NOT IN (
                                SELECT MotorID FROM Rentals
                                WHERE RentalStatus IN ('Active', 'Late')
                            );
                            ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }


        


        //admin user controls
        // instances of UserControls
        UC_AdminDashboard ucDashboard = new UC_AdminDashboard();
        UC_AdminMotorcycles ucMotorcycles = new UC_AdminMotorcycles();
        UC_AdminRentals ucRentals = new UC_AdminRentals();
        UC_AdminUsers ucUsers = new UC_AdminUsers();

        private string connectionString = @"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True";

        private void LoadControl(UserControl uc)
        {
            pnl_adminContainer.Controls.Clear();   
            uc.Dock = DockStyle.Fill;        
            pnl_adminContainer.Controls.Add(uc);   
        }

        private void btn_adminDashboard_Click(object sender, EventArgs e)
        {
            LoadControl(ucDashboard);
            ucDashboard.LoadDashboard(); 
        }

        private void btn_adminMotorcycles_Click(object sender, EventArgs e)
        {
            LoadControl(ucMotorcycles);
        }

        private void btn_adminUsers_Click(object sender, EventArgs e)
        {
            LoadControl(ucUsers);
            ucUsers.LoadUsers();
        }

        private void btn_adminRentals_Click(object sender, EventArgs e)
        {
            LoadControl(ucRentals);
            ucRentals.LoadRentals(); 
        }

        public void ShowAdminPanel()
        {
            pnl_adminSidebar.Visible = true;
            flowLayoutPanel2.Visible = false;   
            pnl_adminContainer.Visible = true;
            flowLayoutPanel3.Visible = false;
        }

        private void btn_adminLogout_Click_1(object sender, EventArgs e)
        {
            Session.Clear();

            UpdateNavbar();

            MessageBox.Show("You have logged out successfully.");
            pnl_adminSidebar.Visible = false;
            pnl_adminContainer.Visible = false;
            flowLayoutPanel2.Visible = true;   
            flowLayoutPanel3.Visible = true;
        }
    }
}
