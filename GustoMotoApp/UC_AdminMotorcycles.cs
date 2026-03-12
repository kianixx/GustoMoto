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
using System.Xml.Linq;

namespace GustoMotoApp
{
    public partial class UC_AdminMotorcycles: UserControl
    {
        public UC_AdminMotorcycles()
        {
            InitializeComponent();
            SetupGrid();
            LoadMotorcycles();
            dgv_motorcycles.DataError += Dgv_motorcycles_DataError;
        }

        string connectionString = @"Server=MSI\SQLEXPRESS;Initial Catalog=GustoMotoDB;Integrated Security=True";

        private void Dgv_motorcycles_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Ignore image format errors
            if (e.Exception is InvalidCastException)
            {
                e.ThrowException = false;
            }
        }

        private void UC_AdminMotorcycles_Load(object sender, EventArgs e)
        {

        }

        private void btn_uploadimg_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pb_motorcycle.Image = Image.FromFile(ofd.FileName);
                pb_motorcycle.Tag = ofd.FileName; // store file path temporarily
            }
        }

        private void LoadMotorcycles()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT MotorID, Name, Engine, Seats, Transmission, Fuel, PricePerDay, Status, ImagePath FROM Motorcycles";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgv_motorcycles.Rows.Clear();

                    foreach (DataRow row in dt.Rows)
                    {
                        // Load image thumbnail
                        Image img = null;
                        string imgPath = row["ImagePath"].ToString();

                        if (System.IO.File.Exists(imgPath))
                        {
                            img = Image.FromFile(imgPath); // convert string path to Image
                        }

                        // Assign Image object, not string, to the Image column
                        dgv_motorcycles.Rows.Add(
                            row["MotorID"],
                            row["Name"],
                            row["Engine"],
                            row["Seats"],
                            row["Transmission"],
                            row["Fuel"],
                            row["PricePerDay"],
                            row["Status"],
                            img,       
                            imgPath    
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading motorcycles: " + ex.Message);
            }
        }

        private void SetupGrid()
        {
            dgv_motorcycles.ColumnCount = 8;
            dgv_motorcycles.Columns[0].Name = "MotorID";
            dgv_motorcycles.Columns[1].Name = "Name";
            dgv_motorcycles.Columns[2].Name = "Engine";
            dgv_motorcycles.Columns[3].Name = "Seats";
            dgv_motorcycles.Columns[4].Name = "Transmission";
            dgv_motorcycles.Columns[5].Name = "Fuel";
            dgv_motorcycles.Columns[6].Name = "PricePerDay";
            dgv_motorcycles.Columns[7].Name = "Status";

            // Add image column
            DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
            imgCol.Name = "Image";
            imgCol.HeaderText = "Image";
            imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dgv_motorcycles.Columns.Add(imgCol);

            //hidden column for image path
            DataGridViewTextBoxColumn imgPathCol = new DataGridViewTextBoxColumn();
            imgPathCol.Name = "ImagePath";
            imgPathCol.Visible = false;
            dgv_motorcycles.Columns.Add(imgPathCol);

            dgv_motorcycles.RowTemplate.Height = 80;
            dgv_motorcycles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgv_motorcycles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_motorcycles.Rows[e.RowIndex];
                tb_name.Text = row.Cells["Name"].Value?.ToString() ?? "";
                tb_engine.Text = row.Cells["Engine"].Value?.ToString() ?? "";
                tb_seats.Text = row.Cells["Seats"].Value?.ToString() ?? "";
                tb_transmission.Text = row.Cells["Transmission"].Value?.ToString() ?? "";
                tb_fuel.Text = row.Cells["Fuel"].Value?.ToString() ?? "";
                tb_price.Text = row.Cells["PricePerDay"].Value?.ToString() ?? "";

                // set image only if ImagePath is not null or empty
                string imgPath = row.Cells["ImagePath"].Value?.ToString();
                if (!string.IsNullOrEmpty(imgPath) && System.IO.File.Exists(imgPath))
                {
                    pb_motorcycle.ImageLocation = imgPath;
                }
                else
                {
                    pb_motorcycle.Image = null; // 
                }
            }
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            if (dgv_motorcycles.SelectedRows.Count > 0)
            {
                string name = tb_name.Text.Trim();
                decimal pricePerDay;
                string rawPrice = tb_price.Text.Trim();

                //rawPrice = System.Text.RegularExpressions.Regex.Replace(rawPrice, @"[^\d.]", "");

                if (!decimal.TryParse(rawPrice, out pricePerDay))
                {
                    MessageBox.Show("Please enter a valid numeric price.");
                    tb_price.Focus();
                    return;
                }

                string imagePath = pb_motorcycle.Tag?.ToString() ?? pb_motorcycle.ImageLocation;

                string engine = tb_engine.Text.Trim();
                string seats = tb_seats.Text.Trim();
                string transmission = tb_transmission.Text.Trim();
                string fuel = tb_fuel.Text.Trim();

                int motorId = Convert.ToInt32(dgv_motorcycles.SelectedRows[0].Cells["MotorID"].Value);

                string query = @"UPDATE Motorcycles SET 
                         Name=@Name, 
                         PricePerDay=@PricePerDay, 
                         ImagePath=@ImagePath,
                         Engine=@Engine,
                         Seats=@Seats,
                         Transmission=@Transmission,
                         Fuel=@Fuel
                         WHERE MotorID=@MotorID";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@PricePerDay", pricePerDay);
                    cmd.Parameters.AddWithValue("@ImagePath", imagePath);
                    cmd.Parameters.AddWithValue("@Engine", engine);
                    cmd.Parameters.AddWithValue("@Seats", seats);
                    cmd.Parameters.AddWithValue("@Transmission", transmission);
                    cmd.Parameters.AddWithValue("@Fuel", fuel);
                    cmd.Parameters.AddWithValue("@MotorID", motorId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                MessageBox.Show("Motorcycle updated successfully!");
                LoadMotorcycles(); // Refresh DataGridView

                Form1 mainForm = this.ParentForm as Form1;
                if (mainForm != null)
                {
                    mainForm.LoadMotorcycles(); 
                }
            }
            else
            {
                MessageBox.Show("Please select a motorcycle to edit.");
            }
        }

        private void ClearFields()
        {
            tb_name.Clear();
            tb_price.Clear();
            tb_engine.Clear();
            tb_seats.Clear();
            tb_transmission.Clear();
            tb_fuel.Clear();
            pb_motorcycle.Image = null;
            pb_motorcycle.Tag = null;
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
