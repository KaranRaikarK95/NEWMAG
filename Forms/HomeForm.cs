using System;
using System.Windows.Forms;

namespace NewMag.WinApp
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
        }

        private void btnMagazines_Click(object sender, EventArgs e)
        {
            new MagazineForm().ShowDialog();
        }

        private void btnNewspapers_Click(object sender, EventArgs e)
        {
            new NewspaperForm().ShowDialog();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            new CustomerForm().ShowDialog();
        }

        private void btnVendors_Click(object sender, EventArgs e)
        {
            new VendorForm().ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SessionManager.CurrentUser = null;
            this.Close();
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {
            this.Text = $"NewMag - Home ({SessionManager.CurrentUser?.Name})";
            this.StartPosition = FormStartPosition.CenterScreen;
            lblWelcome.Text = $"Welcome, {SessionManager.CurrentUser?.Name}!";
        }
    }
}