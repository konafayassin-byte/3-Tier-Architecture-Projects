namespace MyDVLD
{
    partial class frm_Add_Update_User
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tcUserInfo;
        private System.Windows.Forms.TabPage tpPersonalInfo;
        private System.Windows.Forms.TabPage tpLoginInfo;
        private ctrl_Person_Card_With_Filter ctrlPersonCardWithFilter1;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.CheckBox chkIsActive;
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
            this.tcUserInfo = new System.Windows.Forms.TabControl();
            this.tpPersonalInfo = new System.Windows.Forms.TabPage("Personal Info");
            this.tpLoginInfo = new System.Windows.Forms.TabPage("Login Info");
            this.ctrlPersonCardWithFilter1 = new ctrl_Person_Card_With_Filter();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblUserID = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Text = "Add New User";

            this.tpPersonalInfo.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(6, 6);
            this.btnNext.Location = new System.Drawing.Point(610, 312);
            this.btnNext.Size = new System.Drawing.Size(110, 34);
            this.btnNext.Tag = "primary";
            this.btnNext.Text = "Next  ▸";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            this.tpPersonalInfo.Controls.Add(this.ctrlPersonCardWithFilter1);
            this.tpPersonalInfo.Controls.Add(this.btnNext);

            this.tpLoginInfo.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.lblUserID.Location = new System.Drawing.Point(180, 30);
            this.lblUserID.Text = "N/A";
            this.txtUserName.Location = new System.Drawing.Point(180, 70);
            this.txtUserName.MaxLength = 20;
            this.txtUserName.Size = new System.Drawing.Size(240, 28);
            this.txtPassword.Location = new System.Drawing.Point(180, 112);
            this.txtPassword.MaxLength = 20;
            this.txtPassword.Size = new System.Drawing.Size(240, 28);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.Location = new System.Drawing.Point(180, 154);
            this.txtConfirmPassword.MaxLength = 20;
            this.txtConfirmPassword.Size = new System.Drawing.Size(240, 28);
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.chkIsActive.Checked = true;
            this.chkIsActive.Location = new System.Drawing.Point(180, 196);
            this.chkIsActive.Text = "Is Active";

            this.tpLoginInfo.Controls.AddRange(new System.Windows.Forms.Control[] {
                new System.Windows.Forms.Label { Text = "User ID:", AutoSize = true, Location = new System.Drawing.Point(36, 30) },
                this.lblUserID,
                new System.Windows.Forms.Label { Text = "Username:", AutoSize = true, Location = new System.Drawing.Point(36, 74) },
                this.txtUserName,
                new System.Windows.Forms.Label { Text = "Password:", AutoSize = true, Location = new System.Drawing.Point(36, 116) },
                this.txtPassword,
                new System.Windows.Forms.Label { Text = "Confirm Password:", AutoSize = true, Location = new System.Drawing.Point(36, 158) },
                this.txtConfirmPassword,
                this.chkIsActive
            });

            this.tcUserInfo.Location = new System.Drawing.Point(20, 58);
            this.tcUserInfo.Size = new System.Drawing.Size(740, 385);
            this.tcUserInfo.Controls.Add(this.tpPersonalInfo);
            this.tcUserInfo.Controls.Add(this.tpLoginInfo);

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
                this.lblTitle, this.tcUserInfo, this.btnSave, this.btnClose
            });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DVLD — Add / Update User";
            this.Load += new System.EventHandler(this.frm_Add_Update_User_Load);
        }
    }
}
