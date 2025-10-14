namespace NewMag.WinApp
{
    partial class NewspaperForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cmbLanguage;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblSold;
        private System.Windows.Forms.TextBox txtSold;
        private System.Windows.Forms.Label lblWastages;
        private System.Windows.Forms.TextBox txtWastages;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvNewspapers;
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
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cmbLanguage = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblSold = new System.Windows.Forms.Label();
            this.txtSold = new System.Windows.Forms.TextBox();
            this.lblWastages = new System.Windows.Forms.Label();
            this.txtWastages = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvNewspapers = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblName.Location = new System.Drawing.Point(12, 12);
            this.lblName.Text = "Name:";
            this.txtName.Location = new System.Drawing.Point(100, 12);
            this.txtName.Size = new System.Drawing.Size(200, 23);

            this.lblLanguage.Location = new System.Drawing.Point(320, 12);
            this.lblLanguage.Text = "Language:";
            this.cmbLanguage.Location = new System.Drawing.Point(420, 12);
            this.cmbLanguage.Size = new System.Drawing.Size(150, 23);

            this.lblQuantity.Location = new System.Drawing.Point(12, 50);
            this.lblQuantity.Text = "Quantity:";
            this.txtQuantity.Location = new System.Drawing.Point(100, 50);
            this.txtQuantity.Size = new System.Drawing.Size(150, 23);

            this.lblSold.Location = new System.Drawing.Point(320, 50);
            this.lblSold.Text = "Sold:";
            this.txtSold.Location = new System.Drawing.Point(420, 50);
            this.txtSold.Size = new System.Drawing.Size(150, 23);

            this.lblWastages.Location = new System.Drawing.Point(12, 88);
            this.lblWastages.Text = "Wastages:";
            this.txtWastages.Location = new System.Drawing.Point(100, 88);
            this.txtWastages.Size = new System.Drawing.Size(150, 23);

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

            this.dgvNewspapers.Location = new System.Drawing.Point(12, 170);
            this.dgvNewspapers.Size = new System.Drawing.Size(760, 300);
            this.dgvNewspapers.AutoGenerateColumns = true;
            this.dgvNewspapers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNewspapers_CellClick);

            this.lblTotal.Location = new System.Drawing.Point(12, 480);
            this.lblTotal.Text = "Total: 0";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 510);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvNewspapers);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtWastages);
            this.Controls.Add(this.lblWastages);
            this.Controls.Add(this.txtSold);
            this.Controls.Add(this.lblSold);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.cmbLanguage);
            this.Controls.Add(this.lblLanguage);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Name = "NewspaperForm";
            this.Text = "Newspaper Management";
            this.Load += new System.EventHandler(this.NewspaperForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}