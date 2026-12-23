namespace MyDVLD
{
    partial class frm_List_Local_Driving_License_Applications
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Button btnAddNewApplication;
        private System.Windows.Forms.DataGridView dgvLocalDrivingLicenseApplications;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsApplications;
        private System.Windows.Forms.ToolStripMenuItem miShowAppDetails;
        private System.Windows.Forms.ToolStripMenuItem miEditApp;
        private System.Windows.Forms.ToolStripMenuItem miDeleteApp;
        private System.Windows.Forms.ToolStripMenuItem miCancelApp;
        private System.Windows.Forms.ToolStripMenuItem miScheduleTests;
        private System.Windows.Forms.ToolStripMenuItem miScheduleVisionTest;
        private System.Windows.Forms.ToolStripMenuItem miScheduleWrittenTest;
        private System.Windows.Forms.ToolStripMenuItem miScheduleStreetTest;
        private System.Windows.Forms.ToolStripMenuItem miIssueLicenseFirstTime;
        private System.Windows.Forms.ToolStripMenuItem miShowLicense;
        private System.Windows.Forms.ToolStripMenuItem miShowPersonLicenseHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.btnAddNewApplication = new System.Windows.Forms.Button();
            this.dgvLocalDrivingLicenseApplications = new System.Windows.Forms.DataGridView();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmsApplications = new System.Windows.Forms.ContextMenuStrip(this.components);

            this.miShowAppDetails = new System.Windows.Forms.ToolStripMenuItem("Show Application Details", null, this.miShowAppDetails_Click);
            this.miEditApp = new System.Windows.Forms.ToolStripMenuItem("Edit Application", null, this.miEditApp_Click);
            this.miDeleteApp = new System.Windows.Forms.ToolStripMenuItem("Delete Application", null, this.miDeleteApp_Click);
            this.miCancelApp = new System.Windows.Forms.ToolStripMenuItem("Cancel Application", null, this.miCancelApp_Click);
            this.miScheduleTests = new System.Windows.Forms.ToolStripMenuItem("Schedule Tests");
            this.miScheduleVisionTest = new System.Windows.Forms.ToolStripMenuItem("Schedule Vision Test", null, this.miScheduleVisionTest_Click);
            this.miScheduleWrittenTest = new System.Windows.Forms.ToolStripMenuItem("Schedule Written Test", null, this.miScheduleWrittenTest_Click);
            this.miScheduleStreetTest = new System.Windows.Forms.ToolStripMenuItem("Schedule Street Test", null, this.miScheduleStreetTest_Click);
            this.miScheduleTests.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miScheduleVisionTest, this.miScheduleWrittenTest, this.miScheduleStreetTest
            });
            this.miIssueLicenseFirstTime = new System.Windows.Forms.ToolStripMenuItem("Issue Driving License (First Time)", null, this.miIssueLicenseFirstTime_Click);
            this.miShowLicense = new System.Windows.Forms.ToolStripMenuItem("Show License", null, this.miShowLicense_Click);
            this.miShowPersonLicenseHistory = new System.Windows.Forms.ToolStripMenuItem("Show Person License History", null, this.miShowPersonLicenseHistory_Click);

            this.cmsApplications.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miShowAppDetails, this.miEditApp, this.miDeleteApp, this.miCancelApp,
                new System.Windows.Forms.ToolStripSeparator(),
                this.miScheduleTests,
                new System.Windows.Forms.ToolStripSeparator(),
                this.miIssueLicenseFirstTime, this.miShowLicense, this.miShowPersonLicenseHistory
            });
            this.cmsApplications.Opening += new System.ComponentModel.CancelEventHandler(this.cmsApplications_Opening);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblTitle.Location = new System.Drawing.Point(24, 20);
            this.lblTitle.Text = "Local Driving License Applications";

            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.Items.AddRange(new object[] { "None", "LocalDrivingLicenseApplicationID", "NationalNo", "FullName", "Status" });
            this.cbFilterBy.Location = new System.Drawing.Point(24, 68);
            this.cbFilterBy.Size = new System.Drawing.Size(210, 28);

            this.txtFilterValue.Location = new System.Drawing.Point(246, 68);
            this.txtFilterValue.Size = new System.Drawing.Size(260, 28);
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);

            this.btnAddNewApplication.Location = new System.Drawing.Point(850, 64);
            this.btnAddNewApplication.Size = new System.Drawing.Size(160, 34);
            this.btnAddNewApplication.Tag = "primary";
            this.btnAddNewApplication.Text = "+ New Application";
            this.btnAddNewApplication.Click += new System.EventHandler(this.btnAddNewApplication_Click);

            this.dgvLocalDrivingLicenseApplications.ContextMenuStrip = this.cmsApplications;
            this.dgvLocalDrivingLicenseApplications.Location = new System.Drawing.Point(24, 114);
            this.dgvLocalDrivingLicenseApplications.ReadOnly = true;
            this.dgvLocalDrivingLicenseApplications.Size = new System.Drawing.Size(986, 420);

            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblRecordsCount.Location = new System.Drawing.Point(24, 550);
            this.lblRecordsCount.Text = "Records: 0";

            this.btnClose.Location = new System.Drawing.Point(910, 544);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(1034, 598);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.cbFilterBy, this.txtFilterValue, this.btnAddNewApplication,
                this.dgvLocalDrivingLicenseApplications, this.lblRecordsCount, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DVLD — Local Driving License Applications";
            this.Load += new System.EventHandler(this.frm_List_Local_Driving_License_Applications_Load);
        }
    }
}
