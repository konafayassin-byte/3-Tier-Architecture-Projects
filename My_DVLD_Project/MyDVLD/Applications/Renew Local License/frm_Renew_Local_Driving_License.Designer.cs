namespace MyDVLD
{
    partial class frm_Renew_Local_Driving_License
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Driver_License_Info_With_Filter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.GroupBox gbApplicationNewLicense;
        private System.Windows.Forms.Label lblApplicationID;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.Label lblIssueDate;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.Label lblLicenseFees;
        private System.Windows.Forms.Label lblTotalFees;
        private System.Windows.Forms.Label lblOldLicenseID;
        private System.Windows.Forms.Label lblRenewedLicenseID;
        private System.Windows.Forms.Label lblExpirationDate;
        private System.Windows.Forms.Label lblCreatedByUser;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.LinkLabel llShowLicenseHistory;
        private System.Windows.Forms.LinkLabel llShowLicenseInfo;
        private System.Windows.Forms.Button btnRenewLicense;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlDriverLicenseInfoWithFilter1 = new ctrl_Driver_License_Info_With_Filter();
            this.gbApplicationNewLicense = new System.Windows.Forms.GroupBox();
            this.lblApplicationID = new System.Windows.Forms.Label();
            this.lblApplicationDate = new System.Windows.Forms.Label();
            this.lblIssueDate = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.lblLicenseFees = new System.Windows.Forms.Label();
            this.lblTotalFees = new System.Windows.Forms.Label();
            this.lblOldLicenseID = new System.Windows.Forms.Label();
            this.lblRenewedLicenseID = new System.Windows.Forms.Label();
            this.lblExpirationDate = new System.Windows.Forms.Label();
            this.lblCreatedByUser = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox { Multiline = true };
            this.llShowLicenseHistory = new System.Windows.Forms.LinkLabel { AutoSize = true, Enabled = false, Text = "Show License History" };
            this.llShowLicenseInfo = new System.Windows.Forms.LinkLabel { AutoSize = true, Enabled = false, Text = "Show New License Info" };
            this.btnRenewLicense = new System.Windows.Forms.Button { Enabled = false };
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(16, 12);
            this.ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += new System.Action<int>(this.ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected);

            this.gbApplicationNewLicense.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbApplicationNewLicense.Location = new System.Drawing.Point(24, 384);
            this.gbApplicationNewLicense.Size = new System.Drawing.Size(700, 198);
            this.gbApplicationNewLicense.Text = "Application New License Info";

            _AddPair("R.L.App ID:", this.lblApplicationID, 20, 28);
            _AddPair("App Date:", this.lblApplicationDate, 20, 58);
            _AddPair("Issue Date:", this.lblIssueDate, 20, 88);
            _AddPair("App Fees:", this.lblApplicationFees, 20, 118);
            _AddPair("License Fees:", this.lblLicenseFees, 20, 148);
            _AddPair("Renewed ID:", this.lblRenewedLicenseID, 260, 28);
            _AddPair("Old License ID:", this.lblOldLicenseID, 260, 58);
            _AddPair("Expiration Date:", this.lblExpirationDate, 260, 88);
            _AddPair("Created By:", this.lblCreatedByUser, 260, 118);
            _AddPair("Total Fees:", this.lblTotalFees, 260, 148);

            this.txtNotes.Location = new System.Drawing.Point(490, 32);
            this.txtNotes.Size = new System.Drawing.Size(192, 134);
            this.gbApplicationNewLicense.Controls.Add(this.txtNotes);

            this.llShowLicenseHistory.Location = new System.Drawing.Point(24, 598);
            this.llShowLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseHistory_LinkClicked);
            this.llShowLicenseInfo.Location = new System.Drawing.Point(170, 598);
            this.llShowLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseInfo_LinkClicked);

            this.btnRenewLicense.Location = new System.Drawing.Point(474, 592);
            this.btnRenewLicense.Size = new System.Drawing.Size(140, 34);
            this.btnRenewLicense.Tag = "primary";
            this.btnRenewLicense.Text = "Renew License";
            this.btnRenewLicense.Click += new System.EventHandler(this.btnRenewLicense_Click);

            this.btnClose.Location = new System.Drawing.Point(624, 592);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(748, 642);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.ctrlDriverLicenseInfoWithFilter1, this.gbApplicationNewLicense,
                this.llShowLicenseHistory, this.llShowLicenseInfo, this.btnRenewLicense, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Renew Local Driving License";
            this.Load += new System.EventHandler(this.frm_Renew_Local_Driving_License_Load);
        }

        private void _AddPair(string label, System.Windows.Forms.Label val, int x, int y)
        {
            this.gbApplicationNewLicense.Controls.Add(new System.Windows.Forms.Label { Text = label, AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(x, y) });
            val.AutoSize = true;
            val.Location = new System.Drawing.Point(x + 115, y);
            val.Text = "[????]";
            this.gbApplicationNewLicense.Controls.Add(val);
        }
    }
}
