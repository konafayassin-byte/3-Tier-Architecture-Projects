namespace MyDVLD
{
    partial class ctrl_Person_Card
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpPersonInfo;
        private System.Windows.Forms.Label lblPersonID;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblNationalNo;
        private System.Windows.Forms.Label lblGendor;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.PictureBox pbPersonImage;
        private System.Windows.Forms.LinkLabel llEditPersonInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpPersonInfo = new System.Windows.Forms.GroupBox();
            this.lblPersonID = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblNationalNo = new System.Windows.Forms.Label();
            this.lblGendor = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblCountry = new System.Windows.Forms.Label();
            this.pbPersonImage = new System.Windows.Forms.PictureBox();
            this.llEditPersonInfo = new System.Windows.Forms.LinkLabel();
            this.grpPersonInfo.SuspendLayout();
            this.SuspendLayout();

            this.grpPersonInfo.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.grpPersonInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPersonInfo.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.grpPersonInfo.Text = "Person Information";

            _AddPair("Person ID:", this.lblPersonID, 20, 30);
            _AddPair("Full Name:", this.lblFullName, 20, 62);
            _AddPair("National No:", this.lblNationalNo, 20, 94);
            _AddPair("Gender:", this.lblGendor, 20, 126);
            _AddPair("Email:", this.lblEmail, 20, 158);
            _AddPair("Date of Birth:", this.lblDateOfBirth, 320, 30);
            _AddPair("Phone:", this.lblPhone, 320, 62);
            _AddPair("Country:", this.lblCountry, 320, 94);
            _AddPair("Address:", this.lblAddress, 320, 126);

            this.pbPersonImage.BackColor = System.Drawing.Color.FromArgb(35, 41, 54);
            this.pbPersonImage.Location = new System.Drawing.Point(560, 28);
            this.pbPersonImage.Size = new System.Drawing.Size(110, 130);
            this.pbPersonImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.llEditPersonInfo.AutoSize = true;
            this.llEditPersonInfo.Enabled = false;
            this.llEditPersonInfo.LinkColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.llEditPersonInfo.Location = new System.Drawing.Point(560, 166);
            this.llEditPersonInfo.Text = "Edit Person Info";
            this.llEditPersonInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llEditPersonInfo_LinkClicked);

            this.grpPersonInfo.Controls.Add(this.pbPersonImage);
            this.grpPersonInfo.Controls.Add(this.llEditPersonInfo);

            this.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.Controls.Add(this.grpPersonInfo);
            this.Size = new System.Drawing.Size(700, 210);
            this.grpPersonInfo.ResumeLayout(false);
            this.grpPersonInfo.PerformLayout();
            this.ResumeLayout(false);
        }

        private void _AddPair(string title, System.Windows.Forms.Label valLbl, int x, int y)
        {
            var titleLbl = new System.Windows.Forms.Label
            {
                AutoSize = true,
                ForeColor = System.Drawing.Color.FromArgb(148, 163, 184),
                Location = new System.Drawing.Point(x, y),
                Text = title
            };
            valLbl.AutoSize = true;
            valLbl.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            valLbl.Location = new System.Drawing.Point(x + 110, y);
            valLbl.Text = "[????]";
            this.grpPersonInfo.Controls.Add(titleLbl);
            this.grpPersonInfo.Controls.Add(valLbl);
        }
    }
}
