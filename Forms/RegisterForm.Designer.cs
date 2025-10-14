namespace NewMag.WinApp
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblMobileNo;
        private System.Windows.Forms.TextBox txtMobileNo;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.TextBox txtState;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.TextBox txtCountry;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.DateTimePicker dtpDateOfBirth;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cmbGender;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblMobileNo = new System.Windows.Forms.Label();
            this.txtMobileNo = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblState = new System.Windows.Forms.Label();
            this.txtState = new System.Windows.Forms.TextBox();
            this.lblCountry = new System.Windows.Forms.Label();
            this.txtCountry = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.dtpDateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();

            int y = 12;
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, y);
            this.lblName.Text = "Name:";
            this.txtName.Location = new System.Drawing.Point(150, y);
            this.txtName.Size = new System.Drawing.Size(250, 23);

            y += 40;
            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.Location = new System.Drawing.Point(12, y);
            this.lblDateOfBirth.Text = "DOB:";
            this.dtpDateOfBirth.Location = new System.Drawing.Point(150, y);
            this.dtpDateOfBirth.Size = new System.Drawing.Size(250, 23);

            y += 40;
            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(12, y);
            this.lblGender.Text = "Gender:";
            this.cmbGender.Location = new System.Drawing.Point(150, y);
            this.cmbGender.Size = new System.Drawing.Size(250, 23);

            y += 40;
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(12, y);
            this.lblEmail.Text = "Email:";
            this.txtEmail.Location = new System.Drawing.Point(150, y);
            this.txtEmail.Size = new System.Drawing.Size(250, 23);

            y += 40;
            this.lblMobileNo.AutoSize = true;
            this.lblMobileNo.Location = new System.Drawing.Point(12, y);
            this.lblMobileNo.Text = "Mobile:";
            this.txtMobileNo.Location = new System.Drawing.Point(150, y);
            this.txtMobileNo.Size = new System.Drawing.Size(250, 23);

            y += 40;
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(12, y);
            this.lblAddress.Text = "Address:";
            this.txtAddress.Location = new System.Drawing.Point(150, y);
            this.txtAddress.Size = new System.Drawing.Size(250, 23);

            y += 40;
            this.lblCity.AutoSize = true;
            this.lblCity.Location = new System.Drawing.Point(12, y);
            this.lblCity.Text = "City:";
            this.txtCity.Location = new System.Drawing.Point(150, y);
            this.txtCity.Size = new System.Drawing.Size(250, 23);

            y += 40;
            this.lblState.AutoSize = true;
            this.lblState.Location = new System.Drawing.Point(12, y);
            this.lblState.Text = "State:";
            this.txtState.Location = new System.Drawing.Point(150, y);
            this.txtState.Size = new System.Drawing.Size(250, 23);

            y += 40;
            this.lblCountry.AutoSize = true;
            this.lblCountry.Location = new System.Drawing.Point(12, y);
            this.lblCountry.Text = "Country:";
            this.txtCountry.Location = new System.Drawing.Point(150, y);
            this.txtCountry.Size = new System.Drawing.Size(250, 23);

            y += 40;
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(12, y);
            this.lblUsername.Text = "Username:";
            this.txtUsername.Location = new System.Drawing.Point(150, y);
            this.txtUsername.Size = new System.Drawing.Size(250, 23);

            y += 40;
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(12, y);
            this.lblPassword.Text = "Password:";
            this.txtPassword.Location = new System.Drawing.Point(150, y);
            this.txtPassword.Size = new System.Drawing.Size(250, 23);
            this.txtPassword.UseSystemPasswordChar = true;

            y += 40;
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Location = new System.Drawing.Point(12, y);
            this.lblConfirmPassword.Text = "Confirm:";
            this.txtConfirmPassword.Location = new System.Drawing.Point(150, y);
            this.txtConfirmPassword.Size = new System.Drawing.Size(250, 23);
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            y += 50;
            this.btnRegister.Location = new System.Drawing.Point(150, y);
            this.btnRegister.Size = new System.Drawing.Size(100, 35);
            this.btnRegister.Text = "Register";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            this.btnCancel.Location = new System.Drawing.Point(260, y);
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, y + 80);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblDateOfBirth);
            this.Controls.Add(this.dtpDateOfBirth);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.cmbGender);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblMobileNo);
            this.Controls.Add(this.txtMobileNo);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblCity);
            this.Controls.Add(this.txtCity);
            this.Controls.Add(this.lblState);
            this.Controls.Add(this.txtState);
            this.Controls.Add(this.lblCountry);
            this.Controls.Add(this.txtCountry);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirmPassword);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnCancel);
            this.Name = "RegisterForm";
            this.Text = "NewMag - Register";
            this.Load += new System.EventHandler(this.RegisterForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
