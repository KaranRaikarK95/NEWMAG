using NewMag.WinApp.Data;
using NewMag.WinApp.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace NewMag.WinApp
{
    public partial class NewspaperForm : Form
    {
        private AppDbContext _db;

        public NewspaperForm()
        {
            InitializeComponent();
            _db = new AppDbContext();
        }

        private void NewspaperForm_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            cmbLanguage.Items.AddRange(new string[] { "English", "Hindi", "Kannada", "Marathi" });
            LoadNewspapers();
        }

        private void LoadNewspapers()
        {
            try
            {
                var newspapers = _db.Newspapers.ToList();
                dgvNewspapers.DataSource = newspapers;
                lblTotal.Text = $"Total: {newspapers.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(cmbLanguage.Text))
            {
                MessageBox.Show("Enter name and language");
                return;
            }

            int qty = int.TryParse(txtQuantity.Text, out int q) ? q : 0;
            int sold = int.TryParse(txtSold.Text, out int s) ? s : 0;
            int waste = int.TryParse(txtWastages.Text, out int w) ? w : 0;

            var news = new Newspaper
            {
                Name = txtName.Text,
                Language = cmbLanguage.Text,
                Quantity = qty,
                Sold = sold,
                Wastages = waste
            };

            _db.Newspapers.Add(news);
            _db.SaveChanges();
            MessageBox.Show("Added!");
            ClearFields();
            LoadNewspapers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvNewspapers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row");
                return;
            }

            var news = (Newspaper)dgvNewspapers.SelectedRows[0].DataBoundItem;
            news.Name = txtName.Text;
            news.Language = cmbLanguage.Text;
            news.Quantity = int.TryParse(txtQuantity.Text, out int q) ? q : news.Quantity;
            news.Sold = int.TryParse(txtSold.Text, out int s) ? s : news.Sold;
            news.Wastages = int.TryParse(txtWastages.Text, out int w) ? w : news.Wastages;

            _db.SaveChanges();
            MessageBox.Show("Updated!");
            ClearFields();
            LoadNewspapers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvNewspapers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row");
                return;
            }

            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var news = (Newspaper)dgvNewspapers.SelectedRows[0].DataBoundItem;
                _db.Newspapers.Remove(news);
                _db.SaveChanges();
                MessageBox.Show("Deleted!");
                ClearFields();
                LoadNewspapers();
            }
        }

        private void dgvNewspapers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var news = (Newspaper)dgvNewspapers.Rows[e.RowIndex].DataBoundItem;
                txtName.Text = news.Name;
                cmbLanguage.Text = news.Language;
                txtQuantity.Text = news.Quantity.ToString();
                txtSold.Text = news.Sold.ToString();
                txtWastages.Text = news.Wastages.ToString();
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            cmbLanguage.SelectedIndex = -1;
            txtQuantity.Clear();
            txtSold.Clear();
            txtWastages.Clear();
        }
    }
}
