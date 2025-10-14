using System;
using System.Linq;
using System.Windows.Forms;
using NewMag.WinApp.Data;
using NewMag.WinApp.Models;

namespace NewMag.WinApp
{
    public partial class MainForm : Form
    {
        private readonly AppDbContext _db;

        public MainForm()
        {
            InitializeComponent();
            _db = new AppDbContext();
            LoadMagazines();
        }

        private void LoadMagazines()
        {
            try
            {
                var mags = _db.Magazines.ToList();
                listBoxMagazines.DataSource = mags;
                listBoxMagazines.DisplayMember = nameof(Magazine.Title);
                listBoxMagazines.ValueMember = nameof(Magazine.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading magazines: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddMagazine_Click(object sender, EventArgs e)
        {
            try
            {
                var m = new Magazine
                {
                    Title = $"Magazine {DateTime.Now:HHmmss}",
                    CreatedAt = DateTime.UtcNow
                };

                _db.Magazines.Add(m);
                _db.SaveChanges();
                LoadMagazines();
                MessageBox.Show("Magazine added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding magazine: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
