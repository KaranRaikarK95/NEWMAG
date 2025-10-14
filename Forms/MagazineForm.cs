using System;
using System.Linq;
using System.Windows.Forms;
using NewMag.WinApp.Data;
using NewMag.WinApp.Models;
using NewMag.WinApp.Utils;

namespace NewMag.WinApp
{
    public partial class MagazineForm : Form
    {
        private AppDbContext _db;

        public MagazineForm()
        {
            InitializeComponent();
            _db = new AppDbContext();
        }

        private void MagazineForm_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            cmbLanguage.Items.AddRange(new string[] { "English", "Hindi", "Kannada", "Marathi" });
            cmbType.Items.AddRange(new string[] { "Educational", "Entertainment", "Fashion", "Ethnic" });
            LoadMagazines();
        }

        private void LoadMagazines()
        {
            try
            {
                var magazines = _db.Magazines.ToList();
                dgvMagazines.DataSource = magazines;
                lblTotal.Text = $"Total: {magazines.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbLanguage.Text) || string.IsNullOrEmpty(cmbType.Text))
            {
                MessageBox.Show("Select language and type");
                return;
            }

            int qty = int.TryParse(txtQuantity.Text, out int q) ? q : 0;
            int sold = int.TryParse(txtSold.Text, out int s) ? s : 0;
            int waste = int.TryParse(txtWastages.Text, out int w) ? w : 0;

            var mag = new Magazine
            {
                Language = cmbLanguage.Text,
                Type = cmbType.Text,
                Quantity = qty,
                Sold = sold,
                Wastages = waste
            };

            _db.Magazines.Add(mag);
            _db.SaveChanges();
            MessageBox.Show("Added!");
            ClearFields();
            LoadMagazines();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvMagazines.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row");
                return;
            }

            var mag = (Magazine)dgvMagazines.SelectedRows[0].DataBoundItem;
            mag.Language = cmbLanguage.Text;
            mag.Type = cmbType.Text;
            mag.Quantity = int.TryParse(txtQuantity.Text, out int q) ? q : mag.Quantity;
            mag.Sold = int.TryParse(txtSold.Text, out int s) ? s : mag.Sold;
            mag.Wastages = int.TryParse(txtWastages.Text, out int w) ? w : mag.Wastages;

            _db.SaveChanges();
            MessageBox.Show("Updated!");
            ClearFields();
            LoadMagazines();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMagazines.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row");
                return;
            }

            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var mag = (Magazine)dgvMagazines.SelectedRows[0].DataBoundItem;
                _db.Magazines.Remove(mag);
                _db.SaveChanges();
                MessageBox.Show("Deleted!");
                ClearFields();
                LoadMagazines();
            }
        }

        private void dgvMagazines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var mag = (Magazine)dgvMagazines.Rows[e.RowIndex].DataBoundItem;
                cmbLanguage.Text = mag.Language;
                cmbType.Text = mag.Type;
                txtQuantity.Text = mag.Quantity.ToString();
                txtSold.Text = mag.Sold.ToString();
                txtWastages.Text = mag.Wastages.ToString();
            }
        }

        private void ClearFields()
        {
            cmbLanguage.SelectedIndex = -1;
            cmbType.SelectedIndex = -1;
            txtQuantity.Clear();
            txtSold.Clear();
            txtWastages.Clear();
        }
    }
}
