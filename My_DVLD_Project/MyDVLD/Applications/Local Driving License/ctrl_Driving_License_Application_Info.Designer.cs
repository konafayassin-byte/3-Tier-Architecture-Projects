namespace MyDVLD
{
    partial class ctrl_Driving_License_Application_Info
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox gbLocalApp;
        private System.Windows.Forms.Label lblLocalAppID;
        private System.Windows.Forms.Label lblAppliedForClass;
        private System.Windows.Forms.Label lblPassedTests;
        private System.Windows.Forms.LinkLabel llShowLicenseInfo;
        private ctrl_Application_Basic_Info ctrlApplicationBasicInfo1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbLocalApp = new System.Windows.Forms.GroupBox();
            this.lblLocalAppID = new System.Windows.Forms.Label();
            this.lblAppliedForClass = new System.Windows.Forms.Label();
            this.lblPassedTests = new System.Windows.Forms.Label();
            this.llShowLicenseInfo = new System.Windows.Forms.LinkLabel();
            this.ctrlApplicationBasicInfo1 = new ctrl_Application_Basic_Info();

            this.gbLocalApp.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbLocalApp.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.gbLocalApp.Location = new System.Drawing.Point(8, 8);
            this.gbLocalApp.Size = new System.Drawing.Size(680, 96);
            this.gbLocalApp.Text = "Driving License Application Info";

            this.gbLocalApp.Controls.Add(new System.Windows.Forms.Label { Text = "D.L.App ID:", AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(20, 30) });
            this.lblLocalAppID.AutoSize = true;
            this.lblLocalAppID.Location = new System.Drawing.Point(110, 30);
            this.lblLocalAppID.Text = "[????]";

            this.gbLocalApp.Controls.Add(new System.Windows.Forms.Label { Text = "License Class:", AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(200, 30) });
            this.lblAppliedForClass.AutoSize = true;
            this.lblAppliedForClass.Location = new System.Drawing.Point(300, 30);
            this.lblAppliedForClass.Text = "[????]";

            this.gbLocalApp.Controls.Add(new System.Windows.Forms.Label { Text = "Passed Tests:", AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(20, 62) });
            this.lblPassedTests.AutoSize = true;
            this.lblPassedTests.Location = new System.Drawing.Point(110, 62);
            this.lblPassedTests.Text = "0/3";

            this.llShowLicenseInfo.AutoSize = true;
            this.llShowLicenseInfo.Enabled = false;
            this.llShowLicenseInfo.Location = new System.Drawing.Point(540, 62);
            this.llShowLicenseInfo.Text = "Show License Info";
            this.llShowLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseInfo_LinkClicked);

            this.gbLocalApp.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblLocalAppID, this.lblAppliedForClass, this.lblPassedTests, this.llShowLicenseInfo
            });

            this.ctrlApplicationBasicInfo1.Location = new System.Drawing.Point(8, 110);
            this.ctrlApplicationBasicInfo1.Size = new System.Drawing.Size(680, 168);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.Controls.Add(this.gbLocalApp);
            this.Controls.Add(this.ctrlApplicationBasicInfo1);
            this.Size = new System.Drawing.Size(696, 286);
        }
    }
}
