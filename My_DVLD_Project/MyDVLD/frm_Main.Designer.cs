namespace MyDVLD
{
    partial class frm_Main
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Button btnNavApplications;
        private System.Windows.Forms.Button btnNavPeople;
        private System.Windows.Forms.Button btnNavDrivers;
        private System.Windows.Forms.Button btnNavUsers;
        private System.Windows.Forms.Button btnNavAccount;
        private System.Windows.Forms.Panel pnlStatPeople;
        private System.Windows.Forms.Label lblPeopleTitle;
        private System.Windows.Forms.Label lblPeopleCount;
        private System.Windows.Forms.Panel pnlStatDrivers;
        private System.Windows.Forms.Label lblDriversTitle;
        private System.Windows.Forms.Label lblDriversCount;
        private System.Windows.Forms.Panel pnlStatApps;
        private System.Windows.Forms.Label lblLocalAppsTitle;
        private System.Windows.Forms.Label lblLocalAppsCount;
        private System.Windows.Forms.Panel pnlStatDetained;
        private System.Windows.Forms.Label lblDetainedTitle;
        private System.Windows.Forms.Label lblDetainedCount;
        private System.Windows.Forms.ContextMenuStrip cmsApplications;
        private System.Windows.Forms.ToolStripMenuItem miLocalLicense;
        private System.Windows.Forms.ToolStripMenuItem miInternationalLicense;
        private System.Windows.Forms.ToolStripMenuItem miRenewLicense;
        private System.Windows.Forms.ToolStripMenuItem miReplaceLicense;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripMenuItem miManageLocalApps;
        private System.Windows.Forms.ToolStripMenuItem miManageInternationalApps;
        private System.Windows.Forms.ToolStripSeparator sep2;
        private System.Windows.Forms.ToolStripMenuItem miDetainLicense;
        private System.Windows.Forms.ToolStripMenuItem miReleaseDetained;
        private System.Windows.Forms.ToolStripMenuItem miManageDetained;
        private System.Windows.Forms.ToolStripSeparator sep3;
        private System.Windows.Forms.ToolStripMenuItem miManageAppTypes;
        private System.Windows.Forms.ToolStripMenuItem miManageTestTypes;
        private System.Windows.Forms.ContextMenuStrip cmsAccount;
        private System.Windows.Forms.ToolStripMenuItem miCurrentUserInfo;
        private System.Windows.Forms.ToolStripMenuItem miChangePassword;
        private System.Windows.Forms.ToolStripMenuItem miSignOut;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnNavApplications = new System.Windows.Forms.Button();
            this.btnNavPeople = new System.Windows.Forms.Button();
            this.btnNavDrivers = new System.Windows.Forms.Button();
            this.btnNavUsers = new System.Windows.Forms.Button();
            this.btnNavAccount = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblCurrentUser = new System.Windows.Forms.Label();
            this.pnlStatPeople = new System.Windows.Forms.Panel();
            this.lblPeopleTitle = new System.Windows.Forms.Label();
            this.lblPeopleCount = new System.Windows.Forms.Label();
            this.pnlStatDrivers = new System.Windows.Forms.Panel();
            this.lblDriversTitle = new System.Windows.Forms.Label();
            this.lblDriversCount = new System.Windows.Forms.Label();
            this.pnlStatApps = new System.Windows.Forms.Panel();
            this.lblLocalAppsTitle = new System.Windows.Forms.Label();
            this.lblLocalAppsCount = new System.Windows.Forms.Label();
            this.pnlStatDetained = new System.Windows.Forms.Panel();
            this.lblDetainedTitle = new System.Windows.Forms.Label();
            this.lblDetainedCount = new System.Windows.Forms.Label();
            this.cmsApplications = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miLocalLicense = new System.Windows.Forms.ToolStripMenuItem("New Local Driving License", null, this.miLocalLicense_Click);
            this.miInternationalLicense = new System.Windows.Forms.ToolStripMenuItem("New International License", null, this.miInternationalLicense_Click);
            this.miRenewLicense = new System.Windows.Forms.ToolStripMenuItem("Renew Driving License", null, this.miRenewLicense_Click);
            this.miReplaceLicense = new System.Windows.Forms.ToolStripMenuItem("Replace Lost or Damaged License", null, this.miReplaceLicense_Click);
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.miManageLocalApps = new System.Windows.Forms.ToolStripMenuItem("Manage Local Applications", null, this.miManageLocalApps_Click);
            this.miManageInternationalApps = new System.Windows.Forms.ToolStripMenuItem("Manage International Applications", null, this.miManageInternationalApps_Click);
            this.sep2 = new System.Windows.Forms.ToolStripSeparator();
            this.miDetainLicense = new System.Windows.Forms.ToolStripMenuItem("Detain License", null, this.miDetainLicense_Click);
            this.miReleaseDetained = new System.Windows.Forms.ToolStripMenuItem("Release Detained License", null, this.miReleaseDetained_Click);
            this.miManageDetained = new System.Windows.Forms.ToolStripMenuItem("Manage Detained Licenses", null, this.miManageDetained_Click);
            this.sep3 = new System.Windows.Forms.ToolStripSeparator();
            this.miManageAppTypes = new System.Windows.Forms.ToolStripMenuItem("Manage Application Types", null, this.miManageAppTypes_Click);
            this.miManageTestTypes = new System.Windows.Forms.ToolStripMenuItem("Manage Test Types", null, this.miManageTestTypes_Click);
            this.cmsAccount = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miCurrentUserInfo = new System.Windows.Forms.ToolStripMenuItem("Current User Info", null, this.miCurrentUserInfo_Click);
            this.miChangePassword = new System.Windows.Forms.ToolStripMenuItem("Change Password", null, this.miChangePassword_Click);
            this.miSignOut = new System.Windows.Forms.ToolStripMenuItem("Sign Out", null, this.miSignOut_Click);

            this.cmsApplications.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miLocalLicense, this.miInternationalLicense, this.miRenewLicense, this.miReplaceLicense,
                this.sep1, this.miManageLocalApps, this.miManageInternationalApps,
                this.sep2, this.miDetainLicense, this.miReleaseDetained, this.miManageDetained,
                this.sep3, this.miManageAppTypes, this.miManageTestTypes
            });
            this.cmsAccount.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miCurrentUserInfo, this.miChangePassword, this.miSignOut
            });

            // pnlSidebar
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Size = new System.Drawing.Size(240, 720);
            this.pnlSidebar.Controls.Add(this.btnNavAccount);
            this.pnlSidebar.Controls.Add(this.btnNavUsers);
            this.pnlSidebar.Controls.Add(this.btnNavDrivers);
            this.pnlSidebar.Controls.Add(this.btnNavPeople);
            this.pnlSidebar.Controls.Add(this.btnNavApplications);
            this.pnlSidebar.Controls.Add(this.lblBrand);

            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.lblBrand.Location = new System.Drawing.Point(24, 24);
            this.lblBrand.Size = new System.Drawing.Size(192, 36);
            this.lblBrand.Text = "DVLD Portal";

            this.btnNavApplications.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnNavApplications.ForeColor = System.Drawing.Color.White;
            this.btnNavApplications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavApplications.Location = new System.Drawing.Point(20, 84);
            this.btnNavApplications.Size = new System.Drawing.Size(200, 42);
            this.btnNavApplications.Tag = "primary";
            this.btnNavApplications.Text = "Applications  ▸";
            this.btnNavApplications.Click += new System.EventHandler(this.btnNavApplications_Click);

            this.btnNavPeople.BackColor = System.Drawing.Color.FromArgb(35, 41, 54);
            this.btnNavPeople.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnNavPeople.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPeople.Location = new System.Drawing.Point(20, 138);
            this.btnNavPeople.Size = new System.Drawing.Size(200, 42);
            this.btnNavPeople.Tag = "secondary";
            this.btnNavPeople.Text = "People";
            this.btnNavPeople.Click += new System.EventHandler(this.btnNavPeople_Click);

            this.btnNavDrivers.BackColor = System.Drawing.Color.FromArgb(35, 41, 54);
            this.btnNavDrivers.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnNavDrivers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDrivers.Location = new System.Drawing.Point(20, 192);
            this.btnNavDrivers.Size = new System.Drawing.Size(200, 42);
            this.btnNavDrivers.Tag = "secondary";
            this.btnNavDrivers.Text = "Drivers";
            this.btnNavDrivers.Click += new System.EventHandler(this.btnNavDrivers_Click);

            this.btnNavUsers.BackColor = System.Drawing.Color.FromArgb(35, 41, 54);
            this.btnNavUsers.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnNavUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavUsers.Location = new System.Drawing.Point(20, 246);
            this.btnNavUsers.Size = new System.Drawing.Size(200, 42);
            this.btnNavUsers.Tag = "secondary";
            this.btnNavUsers.Text = "Users";
            this.btnNavUsers.Click += new System.EventHandler(this.btnNavUsers_Click);

            this.btnNavAccount.BackColor = System.Drawing.Color.FromArgb(35, 41, 54);
            this.btnNavAccount.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnNavAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAccount.Location = new System.Drawing.Point(20, 300);
            this.btnNavAccount.Size = new System.Drawing.Size(200, 42);
            this.btnNavAccount.Tag = "secondary";
            this.btnNavAccount.Text = "Account Settings  ▸";
            this.btnNavAccount.Click += new System.EventHandler(this.btnNavAccount_Click);

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(960, 68);
            this.pnlHeader.Controls.Add(this.lblCurrentUser);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblHeaderTitle.Location = new System.Drawing.Point(268, 20);
            this.lblHeaderTitle.Text = "Operations Dashboard";

            this.lblCurrentUser.AutoSize = true;
            this.lblCurrentUser.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblCurrentUser.Location = new System.Drawing.Point(960, 26);
            this.lblCurrentUser.Text = "Signed in";

            // Stat Cards
            _InitStatCard(this.pnlStatPeople, this.lblPeopleTitle, this.lblPeopleCount, 270, "Registered People", System.Drawing.Color.FromArgb(59, 130, 246));
            _InitStatCard(this.pnlStatDrivers, this.lblDriversTitle, this.lblDriversCount, 490, "Licensed Drivers", System.Drawing.Color.FromArgb(16, 185, 129));
            _InitStatCard(this.pnlStatApps, this.lblLocalAppsTitle, this.lblLocalAppsCount, 710, "Local Applications", System.Drawing.Color.FromArgb(245, 158, 11));
            _InitStatCard(this.pnlStatDetained, this.lblDetainedTitle, this.lblDetainedCount, 930, "Detained Records", System.Drawing.Color.FromArgb(239, 68, 68));

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.pnlStatDetained);
            this.Controls.Add(this.pnlStatApps);
            this.Controls.Add(this.pnlStatDrivers);
            this.Controls.Add(this.pnlStatPeople);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DVLD — Driving & Vehicle License Department";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frm_Main_Load);
        }

        private void _InitStatCard(System.Windows.Forms.Panel card, System.Windows.Forms.Label title,
            System.Windows.Forms.Label value, int x, string caption, System.Drawing.Color accent)
        {
            card.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            card.Location = new System.Drawing.Point(x, 100);
            card.Size = new System.Drawing.Size(200, 110);
            card.Tag = "card";

            title.AutoSize = true;
            title.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            title.Location = new System.Drawing.Point(18, 18);
            title.Text = caption;

            value.AutoSize = true;
            value.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            value.ForeColor = accent;
            value.Location = new System.Drawing.Point(18, 46);
            value.Text = "0";

            card.Controls.Add(title);
            card.Controls.Add(value);
        }
    }
}
