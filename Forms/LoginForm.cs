using NewMag.WinApp.Data;
using NewMag.WinApp.Forms;
using NewMag.WinApp.Utils;
using System;
using System.Linq;
using System.Windows.Forms;

namespace NewMag.WinApp.Forms
{
    public partial class LoginForm : Form
    {
        private AppDbContext _db;

        public LoginForm()
        {
            InitializeComponent();
            _db = new AppDbContext();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (ValidationHelper.IsEmpty(username) || ValidationHelper.IsEmpty(password))
            {
                MessageBox.Show("Please enter username and password", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = _db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                SessionManager.CurrentUser = user;
                this.Hide();
                new HomeForm().ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            new RegisterForm().ShowDialog();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.Text = "NewMag - Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }
    }
}