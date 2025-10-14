namespace NewMag.WinApp
{
    partial class VendorForm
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
        private System.Windows.Forms.Label lblStartedDate;
        private System.Windows.Forms.DateTimePicker dtpStartedDate;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvVendors;
        private System.Windows.Forms.Label lblTotal;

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
            this.lblStartedDate = new System.Windows.Forms.Label();
            this.dtpStartedDate = new System.Windows.Forms.DateTimePicker();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvVendors = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblName.Location = new System.Drawing.Point(12, 12);
            this.lblName.Text = "Name:";
            this.txtName.Location = new System.Drawing.Point(100, 12);
            this.txtName.Size = new System.Drawing.Size(200, 23);

            this.lblEmail.Location = new System.Drawing.Point(320, 12);
            this.lblEmail.Text = "Email:";
            this.txtEmail.Location = new System.Drawing.Point(400, 12);
            this.txtEmail.Size = new System.Drawing.Size(200, 23);

            this.lblMobileNo.Location = new System.Drawing.Point(12, 50);
            this.lblMobileNo.Text = "Mobile No:";
            this.txtMobileNo.Location = new System.Drawing.Point(100, 50);
            this.txtMobileNo.Size = new System.Drawing.Size(150, 23);

            this.lblAddress.Location = new System.Drawing.Point(320, 50);
            this.lblAddress.Text = "Address:";
            this.txtAddress.Location = new System.Drawing.Point(400, 50);
            this.txtAddress.Size = new System.Drawing.Size(200, 23);

            this.lblStartedDate.Location = new System.Drawing.Point(12, 88);
            this.lblStartedDate.Text = "Started Date:";
            this.dtpStartedDate.Location = new System.Drawing.Point(100, 88);
            this.dtpStartedDate.Size = new System.Drawing.Size(200, 23);

            this.lblAmount.Location = new System.Drawing.Point(320, 88);
            this.lblAmount.Text = "Amount:";
            this.txtAmount.Location = new System.Drawing.Point(400, 88);
            this.txtAmount.Size = new System.Drawing.Size(150, 23);

            this.btnAdd.Location = new System.Drawing.Point(12, 126);
            this.btnAdd.Size = new System.Drawing.Size(80, 30);
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new System.Drawing.Point(100, 126);
            this.btnUpdate.Size = new System.Drawing.Size(80, 30);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(188, 126);
            this.btnDelete.Size = new System.Drawing.Size(80, 30);
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.dgvVendors.Location = new System.Drawing.Point(12, 170);
            this.dgvVendors.Size = new System.Drawing.Size(760, 300);
            this.dgvVendors.AutoGenerateColumns = true;
            this.dgvVendors.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvVendors_RowHeaderMouseClick);

            this.lblTotal.Location = new System.Drawing.Point(12, 480);
            this.lblTotal.Text = "Total Vendors: 0";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 510);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvVendors);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.dtpStartedDate);
            this.Controls.Add(this.lblStartedDate);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtMobileNo);
            this.Controls.Add(this.lblMobileNo);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Name = "VendorForm";
            this.Text = "Vendor Management";
            this.Load += new System.EventHandler(this.VendorForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}