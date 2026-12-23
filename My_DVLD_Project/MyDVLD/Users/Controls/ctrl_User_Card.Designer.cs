namespace MyDVLD
{
    partial class ctrl_User_Card
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Person_Card ctrlPersonCard1;
        private System.Windows.Forms.GroupBox gbLoginInfo;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblIsActive;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlPersonCard1 = new ctrl_Person_Card();
            this.gbLoginInfo = new System.Windows.Forms.GroupBox();
            this.lblUserID = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblIsActive = new System.Windows.Forms.Label();

            this.ctrlPersonCard1.Location = new System.Drawing.Point(8, 8);
            this.ctrlPersonCard1.Size = new System.Drawing.Size(700, 210);

            this.gbLoginInfo.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbLoginInfo.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.gbLoginInfo.Location = new System.Drawing.Point(8, 226);
            this.gbLoginInfo.Size = new System.Drawing.Size(700, 74);
            this.gbLoginInfo.Text = "Login Information";

            this.gbLoginInfo.Controls.Add(new System.Windows.Forms.Label { Text = "User ID:", AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(20, 32) });
            this.lblUserID.AutoSize = true;
            this.lblUserID.Location = new System.Drawing.Point(90, 32);
            this.lblUserID.Text = "[????]";

            this.gbLoginInfo.Controls.Add(new System.Windows.Forms.Label { Text = "Username:", AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(210, 32) });
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(290, 32);
            this.lblUserName.Text = "[????]";

            this.gbLoginInfo.Controls.Add(new System.Windows.Forms.Label { Text = "Status:", AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(450, 32) });
            this.lblIsActive.AutoSize = true;
            this.lblIsActive.Location = new System.Drawing.Point(510, 32);
            this.lblIsActive.Text = "[????]";

            this.gbLoginInfo.Controls.Add(this.lblUserID);
            this.gbLoginInfo.Controls.Add(this.lblUserName);
            this.gbLoginInfo.Controls.Add(this.lblIsActive);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.Controls.Add(this.ctrlPersonCard1);
            this.Controls.Add(this.gbLoginInfo);
            this.Size = new System.Drawing.Size(716, 308);
        }
    }
}
