namespace GustoMotoApp
{
    partial class UC_AdminUsers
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
            this.btn_deactivateUser = new System.Windows.Forms.Button();
            this.btn_activateUser = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgv_users = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_users)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_deactivateUser
            // 
            this.btn_deactivateUser.BackColor = System.Drawing.Color.DarkRed;
            this.btn_deactivateUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_deactivateUser.FlatAppearance.BorderSize = 0;
            this.btn_deactivateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_deactivateUser.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_deactivateUser.ForeColor = System.Drawing.Color.White;
            this.btn_deactivateUser.Location = new System.Drawing.Point(553, 553);
            this.btn_deactivateUser.Name = "btn_deactivateUser";
            this.btn_deactivateUser.Padding = new System.Windows.Forms.Padding(10);
            this.btn_deactivateUser.Size = new System.Drawing.Size(188, 56);
            this.btn_deactivateUser.TabIndex = 15;
            this.btn_deactivateUser.Text = "Deactivate User";
            this.btn_deactivateUser.UseVisualStyleBackColor = false;
            this.btn_deactivateUser.Click += new System.EventHandler(this.btn_deactivateUser_Click);
            // 
            // btn_activateUser
            // 
            this.btn_activateUser.BackColor = System.Drawing.Color.DarkRed;
            this.btn_activateUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_activateUser.FlatAppearance.BorderSize = 0;
            this.btn_activateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_activateUser.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_activateUser.ForeColor = System.Drawing.Color.White;
            this.btn_activateUser.Location = new System.Drawing.Point(331, 553);
            this.btn_activateUser.Name = "btn_activateUser";
            this.btn_activateUser.Padding = new System.Windows.Forms.Padding(10);
            this.btn_activateUser.Size = new System.Drawing.Size(183, 56);
            this.btn_activateUser.TabIndex = 14;
            this.btn_activateUser.Text = "Activate User";
            this.btn_activateUser.UseVisualStyleBackColor = false;
            this.btn_activateUser.Click += new System.EventHandler(this.btn_activateUser_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkRed;
            this.label1.Location = new System.Drawing.Point(428, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(216, 41);
            this.label1.TabIndex = 13;
            this.label1.Text = "Manage Users";
            // 
            // dgv_users
            // 
            this.dgv_users.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_users.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv_users.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_users.Location = new System.Drawing.Point(113, 83);
            this.dgv_users.Name = "dgv_users";
            this.dgv_users.RowHeadersWidth = 51;
            this.dgv_users.RowTemplate.Height = 24;
            this.dgv_users.Size = new System.Drawing.Size(810, 440);
            this.dgv_users.TabIndex = 16;
            // 
            // UC_AdminUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgv_users);
            this.Controls.Add(this.btn_deactivateUser);
            this.Controls.Add(this.btn_activateUser);
            this.Controls.Add(this.label1);
            this.Name = "UC_AdminUsers";
            this.Size = new System.Drawing.Size(1050, 650);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_users)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_deactivateUser;
        private System.Windows.Forms.Button btn_activateUser;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgv_users;
    }
}
