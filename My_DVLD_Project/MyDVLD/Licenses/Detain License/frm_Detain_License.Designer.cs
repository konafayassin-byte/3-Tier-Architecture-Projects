namespace MyDVLD
{
    partial class frm_Detain_License
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Driver_License_Info_With_Filter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.GroupBox gbDetainInfo;
        private System.Windows.Forms.Label lblDetainID;
        private System.Windows.Forms.Label lblDetainDate;
        private System.Windows.Forms.Label lblLicenseID;
        private System.Windows.Forms.Label lblCreatedByUser;
        private System.Windows.Forms.TextBox txtFineFees;
        private System.Windows.Forms.LinkLabel llShowLicenseHistory;
        private System.Windows.Forms.LinkLabel llShowLicenseInfo;
        private System.Windows.Forms.Button btnDetain;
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
            this.txtFineFees = new System.Windows.Forms.TextBox();
            this.llShowLicenseHistory = new System.Windows.Forms.LinkLabel { AutoSize = true, Enabled = false, Text = "Show License History" };
            this.llShowLicenseInfo = new System.Windows.Forms.LinkLabel { AutoSize = true, Enabled = false, Text = "Show License Info" };
            this.btnDetain = new System.Windows.Forms.Button { Enabled = false };
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(16, 12);
            this.ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += new System.Action<int>(this.ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected);

            this.gbDetainInfo.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbDetainInfo.Location = new System.Drawing.Point(24, 384);
            this.gbDetainInfo.Size = new System.Drawing.Size(700, 120);
            this.gbDetainInfo.Text = "Detain Info";
            _AddPair("Detain ID:", this.lblDetainID, 20, 30);
            _AddPair("Detain Date:", this.lblDetainDate, 20, 62);
            _AddPair("License ID:", this.lblLicenseID, 280, 30);
            _AddPair("Created By:", this.lblCreatedByUser, 280, 62);
            this.gbDetainInfo.Controls.Add(new System.Windows.Forms.Label { Text = "Fine Fees:", AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(480, 30) });
            this.txtFineFees.Location = new System.Drawing.Point(480, 56);
            this.txtFineFees.Size = new System.Drawing.Size(190, 28);
            this.gbDetainInfo.Controls.Add(this.txtFineFees);

            this.llShowLicenseHistory.Location = new System.Drawing.Point(24, 524);
            this.llShowLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseHistory_LinkClicked);
            this.llShowLicenseInfo.Location = new System.Drawing.Point(170, 524);
            this.llShowLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseInfo_LinkClicked);

            this.btnDetain.Location = new System.Drawing.Point(494, 518);
            this.btnDetain.Size = new System.Drawing.Size(120, 34);
            this.btnDetain.Tag = "danger";
            this.btnDetain.Text = "Detain";
            this.btnDetain.Click += new System.EventHandler(this.btnDetain_Click);

            this.btnClose.Location = new System.Drawing.Point(624, 518);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(748, 572);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.ctrlDriverLicenseInfoWithFilter1, this.gbDetainInfo,
                this.llShowLicenseHistory, this.llShowLicenseInfo, this.btnDetain, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Detain Driving License";
            this.Load += new System.EventHandler(this.frm_Detain_License_Load);
        }

        private void _AddPair(string label, System.Windows.Forms.Label val, int x, int y)
        {
            this.gbDetainInfo.Controls.Add(new System.Windows.Forms.Label { Text = label, AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(x, y) });
            val.AutoSize = true;
            val.Location = new System.Drawing.Point(x + 95, y);
            val.Text = "[????]";
            this.gbDetainInfo.Controls.Add(val);
        }
    }
}
