namespace MyDVLD
{
    partial class frm_Replace_Lost_Or_Damaged_License
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Driver_License_Info_With_Filter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.GroupBox gbReplacementFor;
        private System.Windows.Forms.RadioButton rbDamagedLicense;
        private System.Windows.Forms.RadioButton rbLostLicense;
        private System.Windows.Forms.GroupBox gbApplicationInfo;
        private System.Windows.Forms.Label lblApplicationID;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.Label lblOldLicenseID;
        private System.Windows.Forms.Label lblRreplacedLicenseID;
        private System.Windows.Forms.Label lblCreatedByUser;
        private System.Windows.Forms.LinkLabel llShowLicenseHistory;
        private System.Windows.Forms.LinkLabel llShowLicenseInfo;
        private System.Windows.Forms.Button btnIssueReplacement;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlDriverLicenseInfoWithFilter1 = new ctrl_Driver_License_Info_With_Filter();
            this.gbReplacementFor = new System.Windows.Forms.GroupBox();
            this.rbDamagedLicense = new System.Windows.Forms.RadioButton { AutoSize = true, Text = "Damaged License" };
            this.rbLostLicense = new System.Windows.Forms.RadioButton { AutoSize = true, Text = "Lost License" };
            this.gbApplicationInfo = new System.Windows.Forms.GroupBox();
            this.lblApplicationID = new System.Windows.Forms.Label();
            this.lblApplicationDate = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.lblOldLicenseID = new System.Windows.Forms.Label();
            this.lblRreplacedLicenseID = new System.Windows.Forms.Label();
            this.lblCreatedByUser = new System.Windows.Forms.Label();
            this.llShowLicenseHistory = new System.Windows.Forms.LinkLabel { AutoSize = true, Enabled = false, Text = "Show License History" };
            this.llShowLicenseInfo = new System.Windows.Forms.LinkLabel { AutoSize = true, Enabled = false, Text = "Show New License Info" };
            this.btnIssueReplacement = new System.Windows.Forms.Button { Enabled = false };
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(16, 12);
            this.ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += new System.Action<int>(this.ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected);

            this.gbReplacementFor.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbReplacementFor.Location = new System.Drawing.Point(24, 384);
            this.gbReplacementFor.Size = new System.Drawing.Size(220, 120);
            this.gbReplacementFor.Text = "Replacement For";
            this.rbDamagedLicense.Location = new System.Drawing.Point(18, 34);
            this.rbDamagedLicense.CheckedChanged += new System.EventHandler(this.rbReplacementType_CheckedChanged);
            this.rbLostLicense.Location = new System.Drawing.Point(18, 70);
            this.rbLostLicense.CheckedChanged += new System.EventHandler(this.rbReplacementType_CheckedChanged);
            this.gbReplacementFor.Controls.Add(this.rbDamagedLicense);
            this.gbReplacementFor.Controls.Add(this.rbLostLicense);

            this.gbApplicationInfo.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbApplicationInfo.Location = new System.Drawing.Point(258, 384);
            this.gbApplicationInfo.Size = new System.Drawing.Size(466, 140);
            this.gbApplicationInfo.Text = "Application Info";
            _AddPair("App ID:", this.lblApplicationID, 20, 28);
            _AddPair("App Date:", this.lblApplicationDate, 20, 58);
            _AddPair("App Fees:", this.lblApplicationFees, 20, 88);
            _AddPair("Replaced ID:", this.lblRreplacedLicenseID, 240, 28);
            _AddPair("Old ID:", this.lblOldLicenseID, 240, 58);
            _AddPair("Created By:", this.lblCreatedByUser, 240, 88);

            this.llShowLicenseHistory.Location = new System.Drawing.Point(24, 548);
            this.llShowLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseHistory_LinkClicked);
            this.llShowLicenseInfo.Location = new System.Drawing.Point(170, 548);
            this.llShowLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseInfo_LinkClicked);

            this.btnIssueReplacement.Location = new System.Drawing.Point(454, 542);
            this.btnIssueReplacement.Size = new System.Drawing.Size(160, 34);
            this.btnIssueReplacement.Tag = "primary";
            this.btnIssueReplacement.Text = "Issue Replacement";
            this.btnIssueReplacement.Click += new System.EventHandler(this.btnIssueReplacement_Click);

            this.btnClose.Location = new System.Drawing.Point(624, 542);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(748, 596);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.ctrlDriverLicenseInfoWithFilter1, this.gbReplacementFor, this.gbApplicationInfo,
                this.llShowLicenseHistory, this.llShowLicenseInfo, this.btnIssueReplacement, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Replace Lost or Damaged License";
            this.Load += new System.EventHandler(this.frm_Replace_Lost_Or_Damaged_License_Load);
        }

        private void _AddPair(string label, System.Windows.Forms.Label val, int x, int y)
        {
            this.gbApplicationInfo.Controls.Add(new System.Windows.Forms.Label { Text = label, AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(x, y) });
            val.AutoSize = true;
            val.Location = new System.Drawing.Point(x + 95, y);
            val.Text = "[????]";
            this.gbApplicationInfo.Controls.Add(val);
        }
    }
}
