namespace GustoMotoApp
{
    partial class UC_AdminRentals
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
            this.dgv_rentals = new System.Windows.Forms.DataGridView();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_penalty = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_rentals)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkRed;
            this.label1.Location = new System.Drawing.Point(418, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(243, 41);
            this.label1.TabIndex = 14;
            this.label1.Text = "Manage Rentals";
            // 
            // dgv_rentals
            // 
            this.dgv_rentals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_rentals.Location = new System.Drawing.Point(20, 71);
            this.dgv_rentals.Name = "dgv_rentals";
            this.dgv_rentals.RowHeadersWidth = 51;
            this.dgv_rentals.RowTemplate.Height = 24;
            this.dgv_rentals.Size = new System.Drawing.Size(1007, 487);
            this.dgv_rentals.TabIndex = 15;
            this.dgv_rentals.SelectionChanged += new System.EventHandler(this.dgv_rentals_SelectionChanged);
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.Color.DarkRed;
            this.btn_cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_cancel.FlatAppearance.BorderSize = 0;
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.ForeColor = System.Drawing.Color.White;
            this.btn_cancel.Location = new System.Drawing.Point(360, 573);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Padding = new System.Windows.Forms.Padding(10);
            this.btn_cancel.Size = new System.Drawing.Size(126, 56);
            this.btn_cancel.TabIndex = 17;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = false;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_penalty
            // 
            this.btn_penalty.BackColor = System.Drawing.Color.DarkRed;
            this.btn_penalty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_penalty.FlatAppearance.BorderSize = 0;
            this.btn_penalty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_penalty.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_penalty.ForeColor = System.Drawing.Color.White;
            this.btn_penalty.Location = new System.Drawing.Point(530, 573);
            this.btn_penalty.Name = "btn_penalty";
            this.btn_penalty.Padding = new System.Windows.Forms.Padding(10);
            this.btn_penalty.Size = new System.Drawing.Size(200, 56);
            this.btn_penalty.TabIndex = 18;
            this.btn_penalty.Text = "Add Penalty";
            this.btn_penalty.UseVisualStyleBackColor = false;
            this.btn_penalty.Click += new System.EventHandler(this.btn_penalty_Click);
            // 
            // UC_AdminRentals
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btn_penalty);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.dgv_rentals);
            this.Controls.Add(this.label1);
            this.Name = "UC_AdminRentals";
            this.Size = new System.Drawing.Size(1050, 650);
            this.Load += new System.EventHandler(this.UC_AdminRentals_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_rentals)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgv_rentals;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_penalty;
    }
}
