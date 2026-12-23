namespace MyDVLD
{
    partial class ctrl_Driver_License_Info_With_Filter
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox gbFilter;
        private System.Windows.Forms.TextBox txtLicenseID;
        private System.Windows.Forms.Button btnFind;
        private ctrl_Driver_License_Info ctrlDriverLicenseInfo1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbFilter = new System.Windows.Forms.GroupBox();
            this.txtLicenseID = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.ctrlDriverLicenseInfo1 = new ctrl_Driver_License_Info();

            this.gbFilter.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbFilter.Location = new System.Drawing.Point(8, 6);
            this.gbFilter.Size = new System.Drawing.Size(700, 66);
            this.gbFilter.Text = "Filter by License ID";

            this.gbFilter.Controls.Add(new System.Windows.Forms.Label { Text = "License ID:", AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(20, 28) });
            this.txtLicenseID.Location = new System.Drawing.Point(110, 24);
            this.txtLicenseID.Size = new System.Drawing.Size(180, 28);
            this.btnFind.Location = new System.Drawing.Point(306, 22);
            this.btnFind.Size = new System.Drawing.Size(110, 30);
            this.btnFind.Tag = "primary";
            this.btnFind.Text = "Find License";
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);

            this.gbFilter.Controls.Add(this.txtLicenseID);
            this.gbFilter.Controls.Add(this.btnFind);

            this.ctrlDriverLicenseInfo1.Location = new System.Drawing.Point(8, 78);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.Controls.Add(this.gbFilter);
            this.Controls.Add(this.ctrlDriverLicenseInfo1);
            this.Size = new System.Drawing.Size(716, 364);
        }
    }
}
