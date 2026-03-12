namespace GustoMotoApp
{
    partial class RentalCard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pb_bike = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_return = new System.Windows.Forms.Button();
            this.lb_rentalID = new System.Windows.Forms.Label();
            this.lb_total = new System.Windows.Forms.Label();
            this.lb_duration = new System.Windows.Forms.Label();
            this.lb_returnDate = new System.Windows.Forms.Label();
            this.lb_rentDate = new System.Windows.Forms.Label();
            this.lb_status = new System.Windows.Forms.Label();
            this.lb_description = new System.Windows.Forms.Label();
            this.lb_name = new System.Windows.Forms.Label();
            this.btn_cancelBooking = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pb_bike)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pb_bike
            // 
            this.pb_bike.BackColor = System.Drawing.Color.LightGray;
            this.pb_bike.Location = new System.Drawing.Point(-2, 0);
            this.pb_bike.Margin = new System.Windows.Forms.Padding(0);
            this.pb_bike.Name = "pb_bike";
            this.pb_bike.Size = new System.Drawing.Size(346, 335);
            this.pb_bike.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_bike.TabIndex = 0;
            this.pb_bike.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.btn_cancelBooking);
            this.panel1.Controls.Add(this.btn_return);
            this.panel1.Controls.Add(this.lb_rentalID);
            this.panel1.Controls.Add(this.lb_total);
            this.panel1.Controls.Add(this.lb_duration);
            this.panel1.Controls.Add(this.lb_returnDate);
            this.panel1.Controls.Add(this.lb_rentDate);
            this.panel1.Controls.Add(this.lb_status);
            this.panel1.Controls.Add(this.lb_description);
            this.panel1.Controls.Add(this.lb_name);
            this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(345, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(475, 335);
            this.panel1.TabIndex = 1;
            // 
            // btn_return
            // 
            this.btn_return.BackColor = System.Drawing.Color.DarkRed;
            this.btn_return.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_return.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_return.ForeColor = System.Drawing.Color.White;
            this.btn_return.Location = new System.Drawing.Point(280, 272);
            this.btn_return.Name = "btn_return";
            this.btn_return.Size = new System.Drawing.Size(169, 43);
            this.btn_return.TabIndex = 8;
            this.btn_return.Text = "Return Motorcycle";
            this.btn_return.UseVisualStyleBackColor = false;
            this.btn_return.Visible = false;
            this.btn_return.Click += new System.EventHandler(this.btn_return_Click);
            // 
            // lb_rentalID
            // 
            this.lb_rentalID.AutoSize = true;
            this.lb_rentalID.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_rentalID.Location = new System.Drawing.Point(12, 69);
            this.lb_rentalID.Name = "lb_rentalID";
            this.lb_rentalID.Size = new System.Drawing.Size(83, 23);
            this.lb_rentalID.TabIndex = 7;
            this.lb_rentalID.Text = "booking#";
            // 
            // lb_total
            // 
            this.lb_total.AutoSize = true;
            this.lb_total.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_total.Location = new System.Drawing.Point(12, 282);
            this.lb_total.Name = "lb_total";
            this.lb_total.Size = new System.Drawing.Size(46, 23);
            this.lb_total.TabIndex = 6;
            this.lb_total.Text = "Total";
            // 
            // lb_duration
            // 
            this.lb_duration.AutoSize = true;
            this.lb_duration.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_duration.Location = new System.Drawing.Point(12, 243);
            this.lb_duration.Name = "lb_duration";
            this.lb_duration.Size = new System.Drawing.Size(75, 23);
            this.lb_duration.TabIndex = 5;
            this.lb_duration.Text = "duration";
            // 
            // lb_returnDate
            // 
            this.lb_returnDate.AutoSize = true;
            this.lb_returnDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_returnDate.Location = new System.Drawing.Point(12, 208);
            this.lb_returnDate.Name = "lb_returnDate";
            this.lb_returnDate.Size = new System.Drawing.Size(93, 23);
            this.lb_returnDate.TabIndex = 4;
            this.lb_returnDate.Text = "returnDate";
            // 
            // lb_rentDate
            // 
            this.lb_rentDate.AutoSize = true;
            this.lb_rentDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_rentDate.Location = new System.Drawing.Point(12, 174);
            this.lb_rentDate.Name = "lb_rentDate";
            this.lb_rentDate.Size = new System.Drawing.Size(77, 23);
            this.lb_rentDate.TabIndex = 3;
            this.lb_rentDate.Text = "rentDate";
            // 
            // lb_status
            // 
            this.lb_status.AutoSize = true;
            this.lb_status.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_status.Location = new System.Drawing.Point(12, 141);
            this.lb_status.Name = "lb_status";
            this.lb_status.Size = new System.Drawing.Size(55, 23);
            this.lb_status.TabIndex = 2;
            this.lb_status.Text = "status";
            // 
            // lb_description
            // 
            this.lb_description.AutoSize = true;
            this.lb_description.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_description.Location = new System.Drawing.Point(12, 106);
            this.lb_description.Name = "lb_description";
            this.lb_description.Size = new System.Drawing.Size(94, 23);
            this.lb_description.TabIndex = 1;
            this.lb_description.Text = "description";
            // 
            // lb_name
            // 
            this.lb_name.AutoSize = true;
            this.lb_name.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_name.Location = new System.Drawing.Point(9, 17);
            this.lb_name.Name = "lb_name";
            this.lb_name.Size = new System.Drawing.Size(95, 38);
            this.lb_name.TabIndex = 0;
            this.lb_name.Text = "Name";
            // 
            // btn_cancelBooking
            // 
            this.btn_cancelBooking.BackColor = System.Drawing.Color.DarkRed;
            this.btn_cancelBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancelBooking.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancelBooking.ForeColor = System.Drawing.Color.White;
            this.btn_cancelBooking.Location = new System.Drawing.Point(280, 272);
            this.btn_cancelBooking.Name = "btn_cancelBooking";
            this.btn_cancelBooking.Size = new System.Drawing.Size(169, 43);
            this.btn_cancelBooking.TabIndex = 9;
            this.btn_cancelBooking.Text = "Cancel Booking";
            this.btn_cancelBooking.UseVisualStyleBackColor = false;
            this.btn_cancelBooking.Visible = false;
            this.btn_cancelBooking.Click += new System.EventHandler(this.btn_cancelBooking_Click);
            // 
            // RentalCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Silver;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pb_bike);
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "RentalCard";
            this.Size = new System.Drawing.Size(823, 338);
            this.Load += new System.EventHandler(this.RentalCard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_bike)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pb_bike;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lb_status;
        private System.Windows.Forms.Label lb_description;
        private System.Windows.Forms.Label lb_name;
        private System.Windows.Forms.Label lb_total;
        private System.Windows.Forms.Label lb_duration;
        private System.Windows.Forms.Label lb_returnDate;
        private System.Windows.Forms.Label lb_rentDate;
        private System.Windows.Forms.Label lb_rentalID;
        private System.Windows.Forms.Button btn_return;
        private System.Windows.Forms.Button btn_cancelBooking;
    }
}
