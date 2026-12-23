namespace MyDVLD
{
    partial class frm_Local_Driving_License_Application_Info
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Driving_License_Application_Info ctrlDrivingLicenseApplicationInfo1;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlDrivingLicenseApplicationInfo1 = new ctrl_Driving_License_Application_Info();
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlDrivingLicenseApplicationInfo1.Location = new System.Drawing.Point(16, 16);
            this.btnClose.Location = new System.Drawing.Point(612, 314);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(728, 366);
            this.Controls.Add(this.ctrlDrivingLicenseApplicationInfo1);
            this.Controls.Add(this.btnClose);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Application Info";
            this.Load += new System.EventHandler(this.frm_Local_Driving_License_Application_Info_Load);
        }
    }
}
