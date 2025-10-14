namespace NewMag.WinApp
{
    partial class MagazineForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cmbLanguage;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblSold;
        private System.Windows.Forms.TextBox txtSold;
        private System.Windows.Forms.Label lblWastages;
        private System.Windows.Forms.TextBox txtWastages;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvMagazines;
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
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cmbLanguage = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblSold = new System.Windows.Forms.Label();
            this.txtSold = new System.Windows.Forms.TextBox();
            this.lblWastages = new System.Windows.Forms.Label();
            this.txtWastages = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvMagazines = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblLanguage.Location = new System.Drawing.Point(12, 12);
            this.lblLanguage.Text = "Language:";
            this.cmbLanguage.Location = new System.Drawing.Point(100, 12);
            this.cmbLanguage.Size = new System.Drawing.Size(150, 23);

            this.lblType.Location = new System.Drawing.Point(270, 12);
            this.lblType.Text = "Type:";
            this.cmbType.Location = new System.Drawing.Point(350, 12);
            this.cmbType.Size = new System.Drawing.Size(150, 23);

            this.lblQuantity.Location = new System.Drawing.Point(12, 50);
            this.lblQuantity.Text = "Quantity:";
            this.txtQuantity.Location = new System.Drawing.Point(100, 50);
            this.txtQuantity.Size = new System.Drawing.Size(150, 23);

            this.lblSold.Location = new System.Drawing.Point(270, 50);
            this.lblSold.Text = "Sold:";
            this.txtSold.Location = new System.Drawing.Point(350, 50);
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

            this.dgvMagazines.Location = new System.Drawing.Point(12, 170);
            this.dgvMagazines.Size = new System.Drawing.Size(760, 300);
            this.dgvMagazines.AutoGenerateColumns = true;
            this.dgvMagazines.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMagazines_CellClick);

            this.lblTotal.Location = new System.Drawing.Point(12, 480);
            this.lblTotal.Text = "Total: 0";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 510);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvMagazines);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtWastages);
            this.Controls.Add(this.lblWastages);
            this.Controls.Add(this.txtSold);
            this.Controls.Add(this.lblSold);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.cmbLanguage);
            this.Controls.Add(this.lblLanguage);
            this.Name = "MagazineForm";
            this.Text = "Magazine Management";
            this.Load += new System.EventHandler(this.MagazineForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
