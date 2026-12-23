namespace MyDVLD
{
    partial class frm_Show_License_Info
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Driver_License_Info ctrlDriverLicenseInfo1;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlDriverLicenseInfo1 = new ctrl_Driver_License_Info();
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlDriverLicenseInfo1.Location = new System.Drawing.Point(16, 16);
            this.btnClose.Location = new System.Drawing.Point(616, 304);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(732, 354);
            this.Controls.Add(this.ctrlDriverLicenseInfo1);
            this.Controls.Add(this.btnClose);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "License Information";
            this.Load += new System.EventHandler(this.frm_Show_License_Info_Load);
        }
    }
}
