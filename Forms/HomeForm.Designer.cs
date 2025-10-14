namespace NewMag.WinApp
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnMagazines;
        private System.Windows.Forms.Button btnNewspapers;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnVendors;
        private System.Windows.Forms.Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnMagazines = new System.Windows.Forms.Button();
            this.btnNewspapers = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnVendors = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(150, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "NewMag System";

            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblWelcome.Location = new System.Drawing.Point(50, 80);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(100, 21);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome!";

            this.btnMagazines.Location = new System.Drawing.Point(50, 140);
            this.btnMagazines.Name = "btnMagazines";
            this.btnMagazines.Size = new System.Drawing.Size(150, 60);
            this.btnMagazines.TabIndex = 2;
            this.btnMagazines.Text = "Magazines";
            this.btnMagazines.UseVisualStyleBackColor = true;
            this.btnMagazines.Click += new System.EventHandler(this.btnMagazines_Click);

            this.btnNewspapers.Location = new System.Drawing.Point(250, 140);
            this.btnNewspapers.Name = "btnNewspapers";
            this.btnNewspapers.Size = new System.Drawing.Size(150, 60);
            this.btnNewspapers.TabIndex = 3;
            this.btnNewspapers.Text = "Newspapers";
            this.btnNewspapers.UseVisualStyleBackColor = true;
            this.btnNewspapers.Click += new System.EventHandler(this.btnNewspapers_Click);

            this.btnCustomers.Location = new System.Drawing.Point(50, 230);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(150, 60);
            this.btnCustomers.TabIndex = 4;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.UseVisualStyleBackColor = true;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);

            this.btnVendors.Location = new System.Drawing.Point(250, 230);
            this.btnVendors.Name = "btnVendors";
            this.btnVendors.Size = new System.Drawing.Size(150, 60);
            this.btnVendors.TabIndex = 5;
            this.btnVendors.Text = "Vendors";
            this.btnVendors.UseVisualStyleBackColor = true;
            this.btnVendors.Click += new System.EventHandler(this.btnVendors_Click);

            this.btnLogout.Location = new System.Drawing.Point(150, 330);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(150, 40);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 400);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnVendors);
            this.Controls.Add(this.btnCustomers);
            this.Controls.Add(this.btnNewspapers);
            this.Controls.Add(this.btnMagazines);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Name = "HomeForm";
            this.Text = "NewMag - Home";
            this.Load += new System.EventHandler(this.HomeForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
