namespace GustoMotoApp
{
    partial class SignupForm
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
            this.lb_signupTitle = new System.Windows.Forms.Label();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_signup = new System.Windows.Forms.Button();
            this.tb_email = new System.Windows.Forms.TextBox();
            this.lb_email = new System.Windows.Forms.Label();
            this.lb_fname = new System.Windows.Forms.Label();
            this.tb_confirmPassword = new System.Windows.Forms.TextBox();
            this.lb_confirm = new System.Windows.Forms.Label();
            this.tb_password = new System.Windows.Forms.TextBox();
            this.lb_newPassword = new System.Windows.Forms.Label();
            this.lnk_toLogIn = new System.Windows.Forms.LinkLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_fname = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tb_lname = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_address = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tb_phone = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lb_signupTitle
            // 
            this.lb_signupTitle.AutoSize = true;
            this.lb_signupTitle.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_signupTitle.Location = new System.Drawing.Point(125, 15);
            this.lb_signupTitle.Name = "lb_signupTitle";
            this.lb_signupTitle.Size = new System.Drawing.Size(183, 31);
            this.lb_signupTitle.TabIndex = 0;
            this.lb_signupTitle.Text = "Create  Account";
            // 
            // btn_cancel
            // 
            this.btn_cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancel.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.ForeColor = System.Drawing.Color.DarkRed;
            this.btn_cancel.Location = new System.Drawing.Point(104, 360);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(87, 41);
            this.btn_cancel.TabIndex = 34;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_signup
            // 
            this.btn_signup.BackColor = System.Drawing.Color.DarkRed;
            this.btn_signup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_signup.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_signup.ForeColor = System.Drawing.Color.White;
            this.btn_signup.Location = new System.Drawing.Point(221, 360);
            this.btn_signup.Name = "btn_signup";
            this.btn_signup.Size = new System.Drawing.Size(87, 41);
            this.btn_signup.TabIndex = 33;
            this.btn_signup.Text = "Sign Up";
            this.btn_signup.UseVisualStyleBackColor = false;
            this.btn_signup.Click += new System.EventHandler(this.btn_signup_Click);
            // 
            // tb_email
            // 
            this.tb_email.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_email.Location = new System.Drawing.Point(190, 138);
            this.tb_email.Name = "tb_email";
            this.tb_email.Size = new System.Drawing.Size(194, 30);
            this.tb_email.TabIndex = 24;
            // 
            // lb_email
            // 
            this.lb_email.AutoSize = true;
            this.lb_email.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_email.Location = new System.Drawing.Point(25, 140);
            this.lb_email.Name = "lb_email";
            this.lb_email.Size = new System.Drawing.Size(60, 25);
            this.lb_email.TabIndex = 23;
            this.lb_email.Text = "Email:";
            this.lb_email.Click += new System.EventHandler(this.lb_email_Click);
            // 
            // lb_fname
            // 
            this.lb_fname.AutoSize = true;
            this.lb_fname.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_fname.Location = new System.Drawing.Point(25, 88);
            this.lb_fname.Name = "lb_fname";
            this.lb_fname.Size = new System.Drawing.Size(0, 25);
            this.lb_fname.TabIndex = 7;
            // 
            // tb_confirmPassword
            // 
            this.tb_confirmPassword.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_confirmPassword.Location = new System.Drawing.Point(190, 309);
            this.tb_confirmPassword.Name = "tb_confirmPassword";
            this.tb_confirmPassword.PasswordChar = '•';
            this.tb_confirmPassword.Size = new System.Drawing.Size(194, 30);
            this.tb_confirmPassword.TabIndex = 32;
            this.tb_confirmPassword.UseSystemPasswordChar = true;
            this.tb_confirmPassword.TextChanged += new System.EventHandler(this.tb_confirmPassword_TextChanged);
            // 
            // lb_confirm
            // 
            this.lb_confirm.AutoSize = true;
            this.lb_confirm.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_confirm.Location = new System.Drawing.Point(25, 311);
            this.lb_confirm.Name = "lb_confirm";
            this.lb_confirm.Size = new System.Drawing.Size(166, 25);
            this.lb_confirm.TabIndex = 31;
            this.lb_confirm.Text = "Confirm Password:";
            this.lb_confirm.Click += new System.EventHandler(this.lb_confirm_Click);
            // 
            // tb_password
            // 
            this.tb_password.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_password.Location = new System.Drawing.Point(190, 267);
            this.tb_password.Name = "tb_password";
            this.tb_password.PasswordChar = '•';
            this.tb_password.Size = new System.Drawing.Size(194, 30);
            this.tb_password.TabIndex = 30;
            this.tb_password.UseSystemPasswordChar = true;
            this.tb_password.TextChanged += new System.EventHandler(this.tb_password_TextChanged);
            // 
            // lb_newPassword
            // 
            this.lb_newPassword.AutoSize = true;
            this.lb_newPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_newPassword.Location = new System.Drawing.Point(25, 269);
            this.lb_newPassword.Name = "lb_newPassword";
            this.lb_newPassword.Size = new System.Drawing.Size(94, 25);
            this.lb_newPassword.TabIndex = 29;
            this.lb_newPassword.Text = "Password:";
            this.lb_newPassword.Click += new System.EventHandler(this.lb_newPassword_Click);
            // 
            // lnk_toLogIn
            // 
            this.lnk_toLogIn.AutoSize = true;
            this.lnk_toLogIn.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnk_toLogIn.Location = new System.Drawing.Point(250, 420);
            this.lnk_toLogIn.Name = "lnk_toLogIn";
            this.lnk_toLogIn.Size = new System.Drawing.Size(44, 17);
            this.lnk_toLogIn.TabIndex = 18;
            this.lnk_toLogIn.TabStop = true;
            this.lnk_toLogIn.Text = "Log in";
            this.lnk_toLogIn.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnk_toLogIn_LinkClicked);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(100, 420);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 17);
            this.label2.TabIndex = 17;
            this.label2.Text = "Already have an account?";
            // 
            // tb_fname
            // 
            this.tb_fname.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_fname.Location = new System.Drawing.Point(190, 58);
            this.tb_fname.Name = "tb_fname";
            this.tb_fname.Size = new System.Drawing.Size(194, 30);
            this.tb_fname.TabIndex = 20;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 25);
            this.label1.TabIndex = 19;
            this.label1.Text = "First Name:";
            // 
            // tb_lname
            // 
            this.tb_lname.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_lname.Location = new System.Drawing.Point(190, 98);
            this.tb_lname.Name = "tb_lname";
            this.tb_lname.Size = new System.Drawing.Size(194, 30);
            this.tb_lname.TabIndex = 22;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(25, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 25);
            this.label3.TabIndex = 21;
            this.label3.Text = "Last Name:";
            // 
            // tb_address
            // 
            this.tb_address.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_address.Location = new System.Drawing.Point(189, 222);
            this.tb_address.Name = "tb_address";
            this.tb_address.Size = new System.Drawing.Size(194, 30);
            this.tb_address.TabIndex = 28;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(24, 224);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 25);
            this.label4.TabIndex = 27;
            this.label4.Text = "Address:";
            // 
            // tb_phone
            // 
            this.tb_phone.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_phone.Location = new System.Drawing.Point(189, 179);
            this.tb_phone.Name = "tb_phone";
            this.tb_phone.Size = new System.Drawing.Size(194, 30);
            this.tb_phone.TabIndex = 26;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(24, 181);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(144, 25);
            this.label5.TabIndex = 25;
            this.label5.Text = "Phone Number:";
            // 
            // SignupForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(414, 454);
            this.Controls.Add(this.tb_phone);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tb_address);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tb_lname);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tb_fname);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lnk_toLogIn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tb_confirmPassword);
            this.Controls.Add(this.lb_confirm);
            this.Controls.Add(this.tb_password);
            this.Controls.Add(this.lb_newPassword);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.btn_signup);
            this.Controls.Add(this.tb_email);
            this.Controls.Add(this.lb_email);
            this.Controls.Add(this.lb_fname);
            this.Controls.Add(this.lb_signupTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "SignupForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SignupForm";
            this.Load += new System.EventHandler(this.SignupForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_signupTitle;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_signup;
        private System.Windows.Forms.TextBox tb_email;
        private System.Windows.Forms.Label lb_email;
        private System.Windows.Forms.Label lb_fname;
        private System.Windows.Forms.TextBox tb_confirmPassword;
        private System.Windows.Forms.Label lb_confirm;
        private System.Windows.Forms.TextBox tb_password;
        private System.Windows.Forms.Label lb_newPassword;
        private System.Windows.Forms.LinkLabel lnk_toLogIn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_fname;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tb_lname;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_address;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tb_phone;
        private System.Windows.Forms.Label label5;
    }
}