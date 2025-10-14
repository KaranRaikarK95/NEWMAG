using System;
using System.Linq;
using System.Windows.Forms;
using NewMag.WinApp.Data;
using NewMag.WinApp.Models;
using NewMag.WinApp.Utils;

namespace NewMag.WinApp
{
    public partial class CustomerForm : Form
    {
        private AppDbContext _db;

        public CustomerForm()
        {
            InitializeComponent();
            _db = new AppDbContext();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                var customers = _db.Customers.ToList();
                dgvCustomers.DataSource = customers;
                lblTotal.Text = $"Total: {customers.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Name and Email required");
                return;
            }

            if (!ValidationHelper.IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Invalid email");
                return;
            }

            if (!ValidationHelper.IsValidMobileNo(txtMobileNo.Text))
            {
                MessageBox.Show("Mobile: 10 digits");
                return;
            }

            var cust = new Customer
            {
                Name = txtName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                MobileNo = txtMobileNo.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                StartedDate = dtpStartedDate.Value
            };

            _db.Customers.Add(cust);
            _db.SaveChanges();

            MessageBox.Show("Added!");
            ClearFields();
            LoadCustomers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row");
                return;
            }

            var selected = dgvCustomers.SelectedRows[0].DataBoundItem as Customer;
            if (selected == null)
            {
                MessageBox.Show("Selected item is not a valid customer");
                return;
            }

            // fetch the tracked entity from context to ensure EF change tracking
            var cust = _db.Customers.FirstOrDefault(c => c.Id == selected.Id);
            if (cust == null)
            {
                MessageBox.Show("Customer not found in database");
                return;
            }

            cust.Name = txtName.Text.Trim();
            cust.Email = txtEmail.Text.Trim();
            cust.MobileNo = txtMobileNo.Text.Trim();
            cust.Address = txtAddress.Text.Trim();
            cust.StartedDate = dtpStartedDate.Value;

            _db.SaveChanges();
            MessageBox.Show("Updated!");
            ClearFields();
            LoadCustomers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row");
                return;
            }

            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var selected = dgvCustomers.SelectedRows[0].DataBoundItem as Customer;
                if (selected == null)
                {
                    MessageBox.Show("Selected item is not a valid customer");
                    return;
                }

                var cust = _db.Customers.FirstOrDefault(c => c.Id == selected.Id);
                if (cust == null)
                {
                    MessageBox.Show("Customer not found in database");
                    return;
                }

                _db.Customers.Remove(cust);
                _db.SaveChanges();
                MessageBox.Show("Deleted!");
                ClearFields();
                LoadCustomers();
            }
        }

        // This was missing — designer wires RowHeaderMouseClick, so implement it
        private void dgvCustomers_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvCustomers.Rows[e.RowIndex];
            var cust = row.DataBoundItem as Customer;
            if (cust == null) return;

            txtName.Text = cust.Name;
            txtEmail.Text = cust.Email;
            txtMobileNo.Text = cust.MobileNo;
            txtAddress.Text = cust.Address;
            dtpStartedDate.Value = cust.StartedDate == DateTime.MinValue ? DateTime.Now : cust.StartedDate;
        }

        // You can keep this if you also wired CellClick somewhere — it's safe to have both
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var cust = dgvCustomers.Rows[e.RowIndex].DataBoundItem as Customer;
            if (cust == null) return;

            txtName.Text = cust.Name;
            txtEmail.Text = cust.Email;
            txtMobileNo.Text = cust.MobileNo;
            txtAddress.Text = cust.Address;
            dtpStartedDate.Value = cust.StartedDate == DateTime.MinValue ? DateTime.Now : cust.StartedDate;
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtEmail.Clear();
            txtMobileNo.Clear();
            txtAddress.Clear();
            dtpStartedDate.Value = DateTime.Now;
        }
    }
}
