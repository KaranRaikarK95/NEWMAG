using System;
using System.Linq;
using System.Windows.Forms;
using NewMag.WinApp.Data;
using NewMag.WinApp.Models;
using NewMag.WinApp.Utils;

namespace NewMag.WinApp
{
    public partial class RegisterForm : Form
    {
        private AppDbContext _db;

        public RegisterForm()
        {
            InitializeComponent();
            _db = new AppDbContext();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (ValidationHelper.IsEmpty(txtName.Text))
            {
                MessageBox.Show("Name is required", "Error"); return;
            }
            if (!ValidationHelper.IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Invalid email", "Error"); return;
            }
            if (!ValidationHelper.IsValidUsername(txtUsername.Text))
            {
                MessageBox.Show("Username: min 5 chars, alphanumeric", "Error"); return;
            }
            if (_db.Users.Any(u => u.Username == txtUsername.Text))
            {
                MessageBox.Show("Username exists", "Error"); return;
            }
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords don't match", "Error"); return;
            }
            if (!ValidationHelper.IsValidMobileNo(txtMobileNo.Text))
            {
                MessageBox.Show("Mobile: 10 digits", "Error"); return;
            }

            var user = new User
            {
                Name = txtName.Text,
                Email = txtEmail.Text,
                Username = txtUsername.Text,
                Password = txtPassword.Text,
                MobileNo = txtMobileNo.Text,
                Address = txtAddress.Text,
                City = txtCity.Text,
                State = txtState.Text,
                Country = txtCountry.Text,
                DateOfBirth = dtpDateOfBirth.Value,
                Gender = cmbGender.SelectedItem?.ToString() ?? "Other"
            };

            try
            {
                _db.Users.Add(user);
                _db.SaveChanges();
                MessageBox.Show("Registration successful!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            cmbGender.Items.AddRange(new string[] { "Male", "Female", "Other" });
            cmbGender.SelectedIndex = 0;
        }
    }
}