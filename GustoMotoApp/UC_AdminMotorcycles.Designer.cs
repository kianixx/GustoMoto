namespace GustoMotoApp
{
    partial class UC_AdminMotorcycles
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
            this.label1 = new System.Windows.Forms.Label();
            this.dgv_motorcycles = new System.Windows.Forms.DataGridView();
            this.lb_name = new System.Windows.Forms.Label();
            this.tb_name = new System.Windows.Forms.TextBox();
            this.tb_price = new System.Windows.Forms.TextBox();
            this.lb_price = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_uploadimg = new System.Windows.Forms.Button();
            this.pb_motorcycle = new System.Windows.Forms.PictureBox();
            this.btn_edit = new System.Windows.Forms.Button();
            this.btn_clear = new System.Windows.Forms.Button();
            this.tb_engine = new System.Windows.Forms.TextBox();
            this.lb_engine = new System.Windows.Forms.Label();
            this.tb_seats = new System.Windows.Forms.TextBox();
            this.lb_seats = new System.Windows.Forms.Label();
            this.tb_transmission = new System.Windows.Forms.TextBox();
            this.lb_transmission = new System.Windows.Forms.Label();
            this.tb_fuel = new System.Windows.Forms.TextBox();
            this.lb_fuel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_motorcycles)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_motorcycle)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkRed;
            this.label1.Location = new System.Drawing.Point(365, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(311, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "Manage Motorcycles";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dgv_motorcycles
            // 
            this.dgv_motorcycles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_motorcycles.Location = new System.Drawing.Point(23, 103);
            this.dgv_motorcycles.Name = "dgv_motorcycles";
            this.dgv_motorcycles.RowHeadersWidth = 51;
            this.dgv_motorcycles.RowTemplate.Height = 24;
            this.dgv_motorcycles.Size = new System.Drawing.Size(806, 371);
            this.dgv_motorcycles.TabIndex = 1;
            this.dgv_motorcycles.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_motorcycles_CellClick);
            // 
            // lb_name
            // 
            this.lb_name.AutoSize = true;
            this.lb_name.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_name.Location = new System.Drawing.Point(835, 93);
            this.lb_name.Name = "lb_name";
            this.lb_name.Size = new System.Drawing.Size(66, 28);
            this.lb_name.TabIndex = 2;
            this.lb_name.Text = "Name";
            // 
            // tb_name
            // 
            this.tb_name.Location = new System.Drawing.Point(840, 124);
            this.tb_name.Multiline = true;
            this.tb_name.Name = "tb_name";
            this.tb_name.Size = new System.Drawing.Size(209, 32);
            this.tb_name.TabIndex = 3;
            // 
            // tb_price
            // 
            this.tb_price.Location = new System.Drawing.Point(840, 440);
            this.tb_price.Multiline = true;
            this.tb_price.Name = "tb_price";
            this.tb_price.Size = new System.Drawing.Size(209, 32);
            this.tb_price.TabIndex = 7;
            // 
            // lb_price
            // 
            this.lb_price.AutoSize = true;
            this.lb_price.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_price.Location = new System.Drawing.Point(835, 409);
            this.lb_price.Name = "lb_price";
            this.lb_price.Size = new System.Drawing.Size(132, 28);
            this.lb_price.TabIndex = 6;
            this.lb_price.Text = "Price per Day";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.btn_uploadimg);
            this.panel1.Controls.Add(this.pb_motorcycle);
            this.panel1.Location = new System.Drawing.Point(747, 490);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(301, 126);
            this.panel1.TabIndex = 8;
            // 
            // btn_uploadimg
            // 
            this.btn_uploadimg.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_uploadimg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_uploadimg.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_uploadimg.ForeColor = System.Drawing.Color.DarkRed;
            this.btn_uploadimg.Location = new System.Drawing.Point(148, 43);
            this.btn_uploadimg.Name = "btn_uploadimg";
            this.btn_uploadimg.Size = new System.Drawing.Size(139, 41);
            this.btn_uploadimg.TabIndex = 36;
            this.btn_uploadimg.Text = "Upload Image";
            this.btn_uploadimg.UseVisualStyleBackColor = true;
            this.btn_uploadimg.Click += new System.EventHandler(this.btn_uploadimg_Click);
            // 
            // pb_motorcycle
            // 
            this.pb_motorcycle.Location = new System.Drawing.Point(3, 3);
            this.pb_motorcycle.Name = "pb_motorcycle";
            this.pb_motorcycle.Size = new System.Drawing.Size(133, 120);
            this.pb_motorcycle.TabIndex = 0;
            this.pb_motorcycle.TabStop = false;
            // 
            // btn_edit
            // 
            this.btn_edit.BackColor = System.Drawing.Color.DarkRed;
            this.btn_edit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_edit.FlatAppearance.BorderSize = 0;
            this.btn_edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_edit.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_edit.ForeColor = System.Drawing.Color.White;
            this.btn_edit.Location = new System.Drawing.Point(277, 524);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Padding = new System.Windows.Forms.Padding(10);
            this.btn_edit.Size = new System.Drawing.Size(126, 56);
            this.btn_edit.TabIndex = 10;
            this.btn_edit.Text = "Edit";
            this.btn_edit.UseVisualStyleBackColor = false;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            // 
            // btn_clear
            // 
            this.btn_clear.BackColor = System.Drawing.Color.DarkRed;
            this.btn_clear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_clear.FlatAppearance.BorderSize = 0;
            this.btn_clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_clear.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_clear.ForeColor = System.Drawing.Color.White;
            this.btn_clear.Location = new System.Drawing.Point(452, 524);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Padding = new System.Windows.Forms.Padding(10);
            this.btn_clear.Size = new System.Drawing.Size(126, 56);
            this.btn_clear.TabIndex = 12;
            this.btn_clear.Text = "Clear";
            this.btn_clear.UseVisualStyleBackColor = false;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
            // 
            // tb_engine
            // 
            this.tb_engine.Location = new System.Drawing.Point(840, 188);
            this.tb_engine.Multiline = true;
            this.tb_engine.Name = "tb_engine";
            this.tb_engine.Size = new System.Drawing.Size(209, 32);
            this.tb_engine.TabIndex = 14;
            // 
            // lb_engine
            // 
            this.lb_engine.AutoSize = true;
            this.lb_engine.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_engine.Location = new System.Drawing.Point(835, 157);
            this.lb_engine.Name = "lb_engine";
            this.lb_engine.Size = new System.Drawing.Size(74, 28);
            this.lb_engine.TabIndex = 13;
            this.lb_engine.Text = "Engine";
            // 
            // tb_seats
            // 
            this.tb_seats.Location = new System.Drawing.Point(840, 252);
            this.tb_seats.Multiline = true;
            this.tb_seats.Name = "tb_seats";
            this.tb_seats.Size = new System.Drawing.Size(209, 32);
            this.tb_seats.TabIndex = 16;
            // 
            // lb_seats
            // 
            this.lb_seats.AutoSize = true;
            this.lb_seats.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_seats.Location = new System.Drawing.Point(835, 221);
            this.lb_seats.Name = "lb_seats";
            this.lb_seats.Size = new System.Drawing.Size(60, 28);
            this.lb_seats.TabIndex = 15;
            this.lb_seats.Text = "Seats";
            // 
            // tb_transmission
            // 
            this.tb_transmission.Location = new System.Drawing.Point(840, 316);
            this.tb_transmission.Multiline = true;
            this.tb_transmission.Name = "tb_transmission";
            this.tb_transmission.Size = new System.Drawing.Size(209, 32);
            this.tb_transmission.TabIndex = 18;
            // 
            // lb_transmission
            // 
            this.lb_transmission.AutoSize = true;
            this.lb_transmission.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_transmission.Location = new System.Drawing.Point(835, 285);
            this.lb_transmission.Name = "lb_transmission";
            this.lb_transmission.Size = new System.Drawing.Size(129, 28);
            this.lb_transmission.TabIndex = 17;
            this.lb_transmission.Text = "Transmission";
            // 
            // tb_fuel
            // 
            this.tb_fuel.Location = new System.Drawing.Point(840, 380);
            this.tb_fuel.Multiline = true;
            this.tb_fuel.Name = "tb_fuel";
            this.tb_fuel.Size = new System.Drawing.Size(209, 32);
            this.tb_fuel.TabIndex = 20;
            // 
            // lb_fuel
            // 
            this.lb_fuel.AutoSize = true;
            this.lb_fuel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_fuel.Location = new System.Drawing.Point(835, 349);
            this.lb_fuel.Name = "lb_fuel";
            this.lb_fuel.Size = new System.Drawing.Size(50, 28);
            this.lb_fuel.TabIndex = 19;
            this.lb_fuel.Text = "Fuel";
            // 
            // UC_AdminMotorcycles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.Controls.Add(this.tb_fuel);
            this.Controls.Add(this.lb_fuel);
            this.Controls.Add(this.tb_transmission);
            this.Controls.Add(this.lb_transmission);
            this.Controls.Add(this.tb_seats);
            this.Controls.Add(this.lb_seats);
            this.Controls.Add(this.tb_engine);
            this.Controls.Add(this.lb_engine);
            this.Controls.Add(this.btn_clear);
            this.Controls.Add(this.btn_edit);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tb_price);
            this.Controls.Add(this.lb_price);
            this.Controls.Add(this.tb_name);
            this.Controls.Add(this.lb_name);
            this.Controls.Add(this.dgv_motorcycles);
            this.Controls.Add(this.label1);
            this.Name = "UC_AdminMotorcycles";
            this.Size = new System.Drawing.Size(1068, 639);
            this.Load += new System.EventHandler(this.UC_AdminMotorcycles_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_motorcycles)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pb_motorcycle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgv_motorcycles;
        private System.Windows.Forms.Label lb_name;
        private System.Windows.Forms.TextBox tb_name;
        private System.Windows.Forms.TextBox tb_price;
        private System.Windows.Forms.Label lb_price;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pb_motorcycle;
        private System.Windows.Forms.Button btn_uploadimg;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.TextBox tb_engine;
        private System.Windows.Forms.Label lb_engine;
        private System.Windows.Forms.TextBox tb_seats;
        private System.Windows.Forms.Label lb_seats;
        private System.Windows.Forms.TextBox tb_transmission;
        private System.Windows.Forms.Label lb_transmission;
        private System.Windows.Forms.TextBox tb_fuel;
        private System.Windows.Forms.Label lb_fuel;
    }
}
