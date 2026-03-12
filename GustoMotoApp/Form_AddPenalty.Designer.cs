namespace GustoMotoApp
{
    partial class Form_AddPenalty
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.gb_userInfo = new System.Windows.Forms.GroupBox();
            this.tb_penaltyAmount = new System.Windows.Forms.TextBox();
            this.lb_phone = new System.Windows.Forms.Label();
            this.tb_penaltyReason = new System.Windows.Forms.TextBox();
            this.lb_fname = new System.Windows.Forms.Label();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.gb_userInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkRed;
            this.label1.Location = new System.Drawing.Point(12, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 38);
            this.label1.TabIndex = 1;
            this.label1.Text = "Add Penalty";
            // 
            // gb_userInfo
            // 
            this.gb_userInfo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gb_userInfo.Controls.Add(this.tb_penaltyAmount);
            this.gb_userInfo.Controls.Add(this.lb_phone);
            this.gb_userInfo.Controls.Add(this.tb_penaltyReason);
            this.gb_userInfo.Controls.Add(this.lb_fname);
            this.gb_userInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_userInfo.ForeColor = System.Drawing.Color.Maroon;
            this.gb_userInfo.Location = new System.Drawing.Point(10, 57);
            this.gb_userInfo.Name = "gb_userInfo";
            this.gb_userInfo.Size = new System.Drawing.Size(346, 200);
            this.gb_userInfo.TabIndex = 3;
            this.gb_userInfo.TabStop = false;
            this.gb_userInfo.Text = "Penalty Information";
            // 
            // tb_penaltyAmount
            // 
            this.tb_penaltyAmount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_penaltyAmount.Location = new System.Drawing.Point(21, 136);
            this.tb_penaltyAmount.Name = "tb_penaltyAmount";
            this.tb_penaltyAmount.Size = new System.Drawing.Size(306, 34);
            this.tb_penaltyAmount.TabIndex = 5;
            // 
            // lb_phone
            // 
            this.lb_phone.AutoSize = true;
            this.lb_phone.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_phone.ForeColor = System.Drawing.Color.Black;
            this.lb_phone.Location = new System.Drawing.Point(17, 110);
            this.lb_phone.Name = "lb_phone";
            this.lb_phone.Size = new System.Drawing.Size(136, 23);
            this.lb_phone.TabIndex = 4;
            this.lb_phone.Text = "Penalty Amount:";
            // 
            // tb_penaltyReason
            // 
            this.tb_penaltyReason.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_penaltyReason.Location = new System.Drawing.Point(21, 62);
            this.tb_penaltyReason.Name = "tb_penaltyReason";
            this.tb_penaltyReason.Size = new System.Drawing.Size(306, 34);
            this.tb_penaltyReason.TabIndex = 1;
            // 
            // lb_fname
            // 
            this.lb_fname.AutoSize = true;
            this.lb_fname.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_fname.ForeColor = System.Drawing.Color.Black;
            this.lb_fname.Location = new System.Drawing.Point(17, 36);
            this.lb_fname.Name = "lb_fname";
            this.lb_fname.Size = new System.Drawing.Size(129, 23);
            this.lb_fname.TabIndex = 0;
            this.lb_fname.Text = "Penalty Reason:";
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.DarkRed;
            this.btn_save.FlatAppearance.BorderSize = 0;
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ForeColor = System.Drawing.Color.White;
            this.btn_save.Location = new System.Drawing.Point(185, 273);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(156, 58);
            this.btn_save.TabIndex = 11;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.ForeColor = System.Drawing.Color.DarkRed;
            this.btn_cancel.Location = new System.Drawing.Point(22, 273);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(156, 58);
            this.btn_cancel.TabIndex = 10;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // Form_AddPenalty
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(368, 344);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.gb_userInfo);
            this.Controls.Add(this.label1);
            this.Name = "Form_AddPenalty";
            this.Text = "Form_AddPenalty";
            this.gb_userInfo.ResumeLayout(false);
            this.gb_userInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gb_userInfo;
        private System.Windows.Forms.TextBox tb_penaltyAmount;
        private System.Windows.Forms.Label lb_phone;
        private System.Windows.Forms.TextBox tb_penaltyReason;
        private System.Windows.Forms.Label lb_fname;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_cancel;
    }
}