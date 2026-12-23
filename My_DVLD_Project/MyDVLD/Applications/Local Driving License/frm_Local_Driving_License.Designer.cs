namespace MyDVLD
{
    partial class frm_Local_Driving_License
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tcApplicationInfo;
        private System.Windows.Forms.TabPage tpPersonalInfo;
        private System.Windows.Forms.TabPage tpApplicationInfo;
        private ctrl_Person_Card_With_Filter ctrlPersonCardWithFilter1;
        private System.Windows.Forms.Button btnApplicationInfoNext;
        private System.Windows.Forms.Label lblLocalDrivingLicebseApplicationID;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.ComboBox cbLicenseClass;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.Label lblCreatedByUser;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.tcApplicationInfo = new System.Windows.Forms.TabControl();
            this.tpPersonalInfo = new System.Windows.Forms.TabPage("Personal Info");
            this.tpApplicationInfo = new System.Windows.Forms.TabPage("Application Info");
            this.ctrlPersonCardWithFilter1 = new ctrl_Person_Card_With_Filter();
            this.btnApplicationInfoNext = new System.Windows.Forms.Button();
            this.lblLocalDrivingLicebseApplicationID = new System.Windows.Forms.Label();
            this.lblApplicationDate = new System.Windows.Forms.Label();
            this.cbLicenseClass = new System.Windows.Forms.ComboBox();
            this.lblFees = new System.Windows.Forms.Label();
            this.lblCreatedByUser = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Text = "New Local Driving License Application";

            this.tpPersonalInfo.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(6, 6);
            this.ctrlPersonCardWithFilter1.OnPersonSelected += new System.Action<int>(this.ctrlPersonCardWithFilter1_OnPersonSelected);
            this.btnApplicationInfoNext.Location = new System.Drawing.Point(610, 312);
            this.btnApplicationInfoNext.Size = new System.Drawing.Size(110, 34);
            this.btnApplicationInfoNext.Tag = "primary";
            this.btnApplicationInfoNext.Text = "Next  ▸";
            this.btnApplicationInfoNext.Click += new System.EventHandler(this.btnApplicationInfoNext_Click);
            this.tpPersonalInfo.Controls.Add(this.ctrlPersonCardWithFilter1);
            this.tpPersonalInfo.Controls.Add(this.btnApplicationInfoNext);

            this.tpApplicationInfo.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.lblLocalDrivingLicebseApplicationID.Location = new System.Drawing.Point(200, 32);
            this.lblLocalDrivingLicebseApplicationID.Text = "[????]";
            this.lblApplicationDate.Location = new System.Drawing.Point(200, 74);
            this.lblApplicationDate.Text = "[Date]";
            this.cbLicenseClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLicenseClass.Location = new System.Drawing.Point(200, 114);
            this.cbLicenseClass.Size = new System.Drawing.Size(320, 28);
            this.lblFees.Location = new System.Drawing.Point(200, 158);
            this.lblFees.Text = "15.00";
            this.lblCreatedByUser.Location = new System.Drawing.Point(200, 198);
            this.lblCreatedByUser.Text = "[User]";

            this.tpApplicationInfo.Controls.AddRange(new System.Windows.Forms.Control[] {
                new System.Windows.Forms.Label { Text = "D.L. Application ID:", AutoSize = true, Location = new System.Drawing.Point(32, 32) },
                this.lblLocalDrivingLicebseApplicationID,
                new System.Windows.Forms.Label { Text = "Application Date:", AutoSize = true, Location = new System.Drawing.Point(32, 74) },
                this.lblApplicationDate,
                new System.Windows.Forms.Label { Text = "License Class:", AutoSize = true, Location = new System.Drawing.Point(32, 118) },
                this.cbLicenseClass,
                new System.Windows.Forms.Label { Text = "Application Fees:", AutoSize = true, Location = new System.Drawing.Point(32, 158) },
                this.lblFees,
                new System.Windows.Forms.Label { Text = "Created By:", AutoSize = true, Location = new System.Drawing.Point(32, 198) },
                this.lblCreatedByUser
            });

            this.tcApplicationInfo.Location = new System.Drawing.Point(20, 56);
            this.tcApplicationInfo.Size = new System.Drawing.Size(740, 385);
            this.tcApplicationInfo.Controls.Add(this.tpPersonalInfo);
            this.tcApplicationInfo.Controls.Add(this.tpApplicationInfo);

            this.btnSave.Enabled = false;
            this.btnSave.Location = new System.Drawing.Point(530, 456);
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.Tag = "success";
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnClose.Location = new System.Drawing.Point(650, 456);
            this.btnClose.Size = new System.Drawing.Size(110, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(780, 508);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.tcApplicationInfo, this.btnSave, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DVLD — Local Driving License Application";
            this.Load += new System.EventHandler(this.frm_Local_Driving_License_Load);
        }
    }
}
