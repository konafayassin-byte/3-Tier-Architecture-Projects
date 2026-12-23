namespace MyDVLD
{
    partial class frm_Release_Detained_License
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Driver_License_Info_With_Filter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.GroupBox gbDetainInfo;
        private System.Windows.Forms.Label lblDetainID;
        private System.Windows.Forms.Label lblDetainDate;
        private System.Windows.Forms.Label lblLicenseID;
        private System.Windows.Forms.Label lblCreatedByUser;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.Label lblFineFees;
        private System.Windows.Forms.Label lblTotalFees;
        private System.Windows.Forms.Label lblApplicationID;
        private System.Windows.Forms.LinkLabel llShowLicenseHistory;
        private System.Windows.Forms.LinkLabel llShowLicenseInfo;
        private System.Windows.Forms.Button btnRelease;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlDriverLicenseInfoWithFilter1 = new ctrl_Driver_License_Info_With_Filter();
            this.gbDetainInfo = new System.Windows.Forms.GroupBox();
            this.lblDetainID = new System.Windows.Forms.Label();
            this.lblDetainDate = new System.Windows.Forms.Label();
            this.lblLicenseID = new System.Windows.Forms.Label();
            this.lblCreatedByUser = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.lblFineFees = new System.Windows.Forms.Label();
            this.lblTotalFees = new System.Windows.Forms.Label();
            this.lblApplicationID = new System.Windows.Forms.Label();
            this.llShowLicenseHistory = new System.Windows.Forms.LinkLabel { AutoSize = true, Enabled = false, Text = "Show License History" };
            this.llShowLicenseInfo = new System.Windows.Forms.LinkLabel { AutoSize = true, Enabled = false, Text = "Show License Info" };
            this.btnRelease = new System.Windows.Forms.Button { Enabled = false };
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(16, 12);
            this.ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += new System.Action<int>(this.ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected);

            this.gbDetainInfo.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbDetainInfo.Location = new System.Drawing.Point(24, 384);
            this.gbDetainInfo.Size = new System.Drawing.Size(700, 148);
            this.gbDetainInfo.Text = "Detain & Release Info";
            _AddPair("Detain ID:", this.lblDetainID, 20, 28);
            _AddPair("Detain Date:", this.lblDetainDate, 20, 58);
            _AddPair("App Fees:", this.lblApplicationFees, 20, 88);
            _AddPair("Total Fees:", this.lblTotalFees, 20, 118);
            _AddPair("License ID:", this.lblLicenseID, 340, 28);
            _AddPair("Created By:", this.lblCreatedByUser, 340, 58);
            _AddPair("Fine Fees:", this.lblFineFees, 340, 88);
            _AddPair("Release App ID:", this.lblApplicationID, 340, 118);

            this.llShowLicenseHistory.Location = new System.Drawing.Point(24, 550);
            this.llShowLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseHistory_LinkClicked);
            this.llShowLicenseInfo.Location = new System.Drawing.Point(170, 550);
            this.llShowLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseInfo_LinkClicked);

            this.btnRelease.Location = new System.Drawing.Point(494, 544);
            this.btnRelease.Size = new System.Drawing.Size(120, 34);
            this.btnRelease.Tag = "success";
            this.btnRelease.Text = "Release";
            this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);

            this.btnClose.Location = new System.Drawing.Point(624, 544);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(748, 598);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.ctrlDriverLicenseInfoWithFilter1, this.gbDetainInfo,
                this.llShowLicenseHistory, this.llShowLicenseInfo, this.btnRelease, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Release Detained Driving License";
            this.Load += new System.EventHandler(this.frm_Release_Detained_License_Load);
        }

        private void _AddPair(string label, System.Windows.Forms.Label val, int x, int y)
        {
            this.gbDetainInfo.Controls.Add(new System.Windows.Forms.Label { Text = label, AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(x, y) });
            val.AutoSize = true;
            val.Location = new System.Drawing.Point(x + 115, y);
            val.Text = "[????]";
            this.gbDetainInfo.Controls.Add(val);
        }
    }
}
