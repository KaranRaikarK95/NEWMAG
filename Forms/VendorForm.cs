using NewMag.WinApp.Data;
using NewMag.WinApp.Models;
using NewMag.WinApp.Utils;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace NewMag.WinApp
{
    public partial class VendorForm : Form
    {
        private AppDbContext _db;

        public VendorForm()
        {
            InitializeComponent();
            _db = new AppDbContext();
        }

        private void VendorForm_Load(object sender, EventArgs e)
        {
            this.Text = "Vendor Management";
            this.StartPosition = FormStartPosition.CenterScreen;
            LoadVendors();
        }

        private void LoadVendors()
        {
            try
            {
                var vendors = _db.Vendors.ToList();
                dgvVendors.DataSource = vendors;
                lblTotal.Text = $"Total Vendors: {vendors.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading vendors: {ex.Message}");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidationHelper.IsEmpty(txtName.Text) || ValidationHelper.IsEmpty(txtEmail.Text))
            {
                MessageBox.Show("Name and Email are required", "Validation Error");
                return;
            }

            if (!ValidationHelper.IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Invalid email format", "Validation Error");
                return;
            }

            if (!ValidationHelper.IsValidMobileNo(txtMobileNo.Text))
            {
                MessageBox.Show("Mobile number must be 10 digits", "Validation Error");
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount < 0)
            {
                MessageBox.Show("Invalid amount", "Validation Error");
                return;
            }

            var vendor = new Vendor
            {
                Name = txtName.Text,
                Email = txtEmail.Text,
                MobileNo = txtMobileNo.Text,
                Address = txtAddress.Text,
                StartedDate = dtpStartedDate.Value,
                Amount = amount
            };

            try
            {
                _db.Vendors.Add(vendor);
                _db.SaveChanges();
                MessageBox.Show("Vendor added successfully");
                ClearFields();
                LoadVendors();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvVendors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a vendor to update");
                return;
            }

            var selectedVendor = (Vendor)dgvVendors.SelectedRows[0].DataBoundItem;
            selectedVendor.Name = txtName.Text;
            selectedVendor.Email = txtEmail.Text;
            selectedVendor.MobileNo = txtMobileNo.Text;
            selectedVendor.Address = txtAddress.Text;
            selectedVendor.StartedDate = dtpStartedDate.Value;
            selectedVendor.Amount = decimal.TryParse(txtAmount.Text, out decimal amount) ? amount : selectedVendor.Amount;

            try
            {
                _db.SaveChanges();
                MessageBox.Show("Vendor updated successfully");
                ClearFields();
                LoadVendors();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvVendors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a vendor to delete");
                return;
            }

            if (MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var selectedVendor = (Vendor)dgvVendors.SelectedRows[0].DataBoundItem;
                try
                {
                    _db.Vendors.Remove(selectedVendor);
                    _db.SaveChanges();
                    MessageBox.Show("Vendor deleted successfully");
                    ClearFields();
                    LoadVendors();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void dgvVendors_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var vendor = (Vendor)dgvVendors.Rows[e.RowIndex].DataBoundItem;
            txtName.Text = vendor.Name;
            txtEmail.Text = vendor.Email;
            txtMobileNo.Text = vendor.MobileNo;
            txtAddress.Text = vendor.Address;
            dtpStartedDate.Value = vendor.StartedDate;
            txtAmount.Text = vendor.Amount.ToString();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtEmail.Clear();
            txtMobileNo.Clear();
            txtAddress.Clear();
            txtAmount.Clear();
            dtpStartedDate.Value = DateTime.Now;
        }
    }
}
