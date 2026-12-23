namespace MyDVLD
{
    partial class frm_New_International_License
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Driver_License_Info_With_Filter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.GroupBox gbAppInfo;
        private System.Windows.Forms.Label lblApplicationID;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.Label lblIssueDate;
        private System.Windows.Forms.Label lblExpirationDate;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.Label lblInternationalLicenseID;
        private System.Windows.Forms.Label lblLocalLicenseID;
        private System.Windows.Forms.Label lblCreatedByUser;
        private System.Windows.Forms.LinkLabel llShowLicenseHistory;
        private System.Windows.Forms.LinkLabel llShowLicenseInfo;
        private System.Windows.Forms.Button btnIssueLicense;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlDriverLicenseInfoWithFilter1 = new ctrl_Driver_License_Info_With_Filter();
            this.gbAppInfo = new System.Windows.Forms.GroupBox();
            this.lblApplicationID = new System.Windows.Forms.Label();
            this.lblApplicationDate = new System.Windows.Forms.Label();
            this.lblIssueDate = new System.Windows.Forms.Label();
            this.lblExpirationDate = new System.Windows.Forms.Label();
            this.lblFees = new System.Windows.Forms.Label();
            this.lblInternationalLicenseID = new System.Windows.Forms.Label();
            this.lblLocalLicenseID = new System.Windows.Forms.Label();
            this.lblCreatedByUser = new System.Windows.Forms.Label();
            this.llShowLicenseHistory = new System.Windows.Forms.LinkLabel { AutoSize = true, Enabled = false, Text = "Show License History" };
            this.llShowLicenseInfo = new System.Windows.Forms.LinkLabel { AutoSize = true, Enabled = false, Text = "Show International Info" };
            this.btnIssueLicense = new System.Windows.Forms.Button { Enabled = false };
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(16, 12);
            this.ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += new System.Action<int>(this.ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected);

            this.gbAppInfo.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbAppInfo.Location = new System.Drawing.Point(24, 384);
            this.gbAppInfo.Size = new System.Drawing.Size(700, 148);
            this.gbAppInfo.Text = "International Application Info";
            _AddPair("I.L.App ID:", this.lblApplicationID, 20, 28);
            _AddPair("App Date:", this.lblApplicationDate, 20, 58);
            _AddPair("Issue Date:", this.lblIssueDate, 20, 88);
            _AddPair("Fees:", this.lblFees, 20, 118);
            _AddPair("I.L. License ID:", this.lblInternationalLicenseID, 340, 28);
            _AddPair("Local License ID:", this.lblLocalLicenseID, 340, 58);
            _AddPair("Expiration Date:", this.lblExpirationDate, 340, 88);
            _AddPair("Created By:", this.lblCreatedByUser, 340, 118);

            this.llShowLicenseHistory.Location = new System.Drawing.Point(24, 550);
            this.llShowLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseHistory_LinkClicked);
            this.llShowLicenseInfo.Location = new System.Drawing.Point(170, 550);
            this.llShowLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseInfo_LinkClicked);

            this.btnIssueLicense.Location = new System.Drawing.Point(474, 544);
            this.btnIssueLicense.Size = new System.Drawing.Size(140, 34);
            this.btnIssueLicense.Tag = "primary";
            this.btnIssueLicense.Text = "Issue License";
            this.btnIssueLicense.Click += new System.EventHandler(this.btnIssueLicense_Click);

            this.btnClose.Location = new System.Drawing.Point(624, 544);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(748, 598);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.ctrlDriverLicenseInfoWithFilter1, this.gbAppInfo,
                this.llShowLicenseHistory, this.llShowLicenseInfo, this.btnIssueLicense, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "New International Driving License";
            this.Load += new System.EventHandler(this.frm_New_International_License_Load);
        }

        private void _AddPair(string label, System.Windows.Forms.Label val, int x, int y)
        {
            this.gbAppInfo.Controls.Add(new System.Windows.Forms.Label { Text = label, AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(x, y) });
            val.AutoSize = true;
            val.Location = new System.Drawing.Point(x + 120, y);
            val.Text = "[????]";
            this.gbAppInfo.Controls.Add(val);
        }
    }
}
