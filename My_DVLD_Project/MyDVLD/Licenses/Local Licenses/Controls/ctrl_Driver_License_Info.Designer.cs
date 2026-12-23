namespace MyDVLD
{
    partial class ctrl_Driver_License_Info
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox gbLicenseInfo;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblLicenseID;
        private System.Windows.Forms.Label lblNationalNo;
        private System.Windows.Forms.Label lblGendor;
        private System.Windows.Forms.Label lblIssueDate;
        private System.Windows.Forms.Label lblIssueReason;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label lblIsActive;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.Label lblDriverID;
        private System.Windows.Forms.Label lblExpirationDate;
        private System.Windows.Forms.Label lblIsDetained;
        private System.Windows.Forms.PictureBox pbPersonImage;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbLicenseInfo = new System.Windows.Forms.GroupBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblLicenseID = new System.Windows.Forms.Label();
            this.lblNationalNo = new System.Windows.Forms.Label();
            this.lblGendor = new System.Windows.Forms.Label();
            this.lblIssueDate = new System.Windows.Forms.Label();
            this.lblIssueReason = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.lblIsActive = new System.Windows.Forms.Label();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.lblDriverID = new System.Windows.Forms.Label();
            this.lblExpirationDate = new System.Windows.Forms.Label();
            this.lblIsDetained = new System.Windows.Forms.Label();
            this.pbPersonImage = new System.Windows.Forms.PictureBox();

            this.gbLicenseInfo.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbLicenseInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbLicenseInfo.Text = "Driver License Info";

            _AddPair("Class:", this.lblClass, 20, 30);
            _AddPair("Name:", this.lblFullName, 20, 60);
            _AddPair("License ID:", this.lblLicenseID, 20, 90);
            _AddPair("National No:", this.lblNationalNo, 20, 120);
            _AddPair("Gender:", this.lblGendor, 20, 150);
            _AddPair("Issue Date:", this.lblIssueDate, 20, 180);
            _AddPair("Issue Reason:", this.lblIssueReason, 20, 210);
            _AddPair("Notes:", this.lblNotes, 20, 240);

            _AddPair("Is Active:", this.lblIsActive, 320, 30);
            _AddPair("Date of Birth:", this.lblDateOfBirth, 320, 60);
            _AddPair("Driver ID:", this.lblDriverID, 320, 90);
            _AddPair("Expiration Date:", this.lblExpirationDate, 320, 120);
            _AddPair("Is Detained:", this.lblIsDetained, 320, 150);

            this.pbPersonImage.BackColor = System.Drawing.Color.FromArgb(35, 41, 54);
            this.pbPersonImage.Location = new System.Drawing.Point(560, 30);
            this.pbPersonImage.Size = new System.Drawing.Size(110, 130);
            this.pbPersonImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.gbLicenseInfo.Controls.Add(this.pbPersonImage);

            this.Controls.Add(this.gbLicenseInfo);
            this.Size = new System.Drawing.Size(700, 278);
        }

        private void _AddPair(string label, System.Windows.Forms.Label val, int x, int y)
        {
            this.gbLicenseInfo.Controls.Add(new System.Windows.Forms.Label { Text = label, AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(x, y) });
            val.AutoSize = true;
            val.Location = new System.Drawing.Point(x + 115, y);
            val.Text = "[????]";
            this.gbLicenseInfo.Controls.Add(val);
        }
    }
}
