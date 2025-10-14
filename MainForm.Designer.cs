namespace NewMag.WinApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxMagazines;
        private System.Windows.Forms.Button btnAddMagazine;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxMagazines = new System.Windows.Forms.ListBox();
            this.btnAddMagazine = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // listBoxMagazines
            this.listBoxMagazines.FormattingEnabled = true;
            this.listBoxMagazines.ItemHeight = 15;
            this.listBoxMagazines.Location = new System.Drawing.Point(12, 12);
            this.listBoxMagazines.Name = "listBoxMagazines";
            this.listBoxMagazines.Size = new System.Drawing.Size(400, 244);
            this.listBoxMagazines.TabIndex = 0;

            // btnAddMagazine
            this.btnAddMagazine.Location = new System.Drawing.Point(12, 270);
            this.btnAddMagazine.Name = "btnAddMagazine";
            this.btnAddMagazine.Size = new System.Drawing.Size(150, 30);
            this.btnAddMagazine.TabIndex = 1;
            this.btnAddMagazine.Text = "Add Magazine";
            this.btnAddMagazine.UseVisualStyleBackColor = true;
            this.btnAddMagazine.Click += new System.EventHandler(this.btnAddMagazine_Click);

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(430, 320);
            this.Controls.Add(this.btnAddMagazine);
            this.Controls.Add(this.listBoxMagazines);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Magazine Management";
            this.ResumeLayout(false);
        }
    }
}
