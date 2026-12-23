namespace MyDVLD
{
    partial class frm_Issue_Driver_License_First_Time
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Driving_License_Application_Info ctrlDrivingLicenseApplicationInfo1;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnIssueLicense;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlDrivingLicenseApplicationInfo1 = new ctrl_Driving_License_Application_Info();
            this.txtNotes = new System.Windows.Forms.TextBox { Multiline = true };
            this.btnIssueLicense = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlDrivingLicenseApplicationInfo1.Location = new System.Drawing.Point(16, 16);
            this.txtNotes.Location = new System.Drawing.Point(100, 312);
            this.txtNotes.Size = new System.Drawing.Size(600, 68);

            this.btnIssueLicense.Location = new System.Drawing.Point(450, 396);
            this.btnIssueLicense.Size = new System.Drawing.Size(140, 36);
            this.btnIssueLicense.Tag = "success";
            this.btnIssueLicense.Text = "Issue License";
            this.btnIssueLicense.Click += new System.EventHandler(this.btnIssueLicense_Click);

            this.btnClose.Location = new System.Drawing.Point(600, 396);
            this.btnClose.Size = new System.Drawing.Size(100, 36);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(728, 452);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.ctrlDrivingLicenseApplicationInfo1,
                new System.Windows.Forms.Label { Text = "Notes:", AutoSize = true, Location = new System.Drawing.Point(24, 316) },
                this.txtNotes, this.btnIssueLicense, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Issue Driver License (First Time)";
            this.Load += new System.EventHandler(this.frm_Issue_Driver_License_First_Time_Load);
        }
    }
}
