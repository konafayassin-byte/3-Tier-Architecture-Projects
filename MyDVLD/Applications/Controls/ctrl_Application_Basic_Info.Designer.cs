namespace MyDVLD
{
    partial class ctrl_Application_Basic_Info
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox gbAppBasic;
        private System.Windows.Forms.Label lblApplicationID;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblApplicant;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblStatusDate;
        private System.Windows.Forms.Label lblCreatedByUser;
        private System.Windows.Forms.LinkLabel llViewPersonInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbAppBasic = new System.Windows.Forms.GroupBox();
            this.lblApplicationID = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblFees = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblApplicant = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblStatusDate = new System.Windows.Forms.Label();
            this.lblCreatedByUser = new System.Windows.Forms.Label();
            this.llViewPersonInfo = new System.Windows.Forms.LinkLabel();

            this.gbAppBasic.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbAppBasic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbAppBasic.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.gbAppBasic.Text = "Application Basic Info";

            _AddPair("Application ID:", this.lblApplicationID, 20, 30);
            _AddPair("Status:", this.lblStatus, 20, 62);
            _AddPair("Fees:", this.lblFees, 20, 94);
            _AddPair("Type:", this.lblType, 20, 126);
            _AddPair("Applicant:", this.lblApplicant, 340, 30);
            _AddPair("Date:", this.lblDate, 340, 62);
            _AddPair("Status Date:", this.lblStatusDate, 340, 94);
            _AddPair("Created By:", this.lblCreatedByUser, 340, 126);

            this.llViewPersonInfo.AutoSize = true;
            this.llViewPersonInfo.Enabled = false;
            this.llViewPersonInfo.Location = new System.Drawing.Point(560, 30);
            this.llViewPersonInfo.Text = "View Person";
            this.llViewPersonInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llViewPersonInfo_LinkClicked);
            this.gbAppBasic.Controls.Add(this.llViewPersonInfo);

            this.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.Controls.Add(this.gbAppBasic);
            this.Size = new System.Drawing.Size(680, 168);
        }

        private void _AddPair(string label, System.Windows.Forms.Label valLbl, int x, int y)
        {
            this.gbAppBasic.Controls.Add(new System.Windows.Forms.Label
            {
                AutoSize = true,
                ForeColor = System.Drawing.Color.FromArgb(148, 163, 184),
                Location = new System.Drawing.Point(x, y),
                Text = label
            });
            valLbl.AutoSize = true;
            valLbl.Location = new System.Drawing.Point(x + 115, y);
            valLbl.Text = "[????]";
            this.gbAppBasic.Controls.Add(valLbl);
        }
    }
}
