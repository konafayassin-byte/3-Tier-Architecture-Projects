namespace MyDVLD
{
    partial class frm_Show_Person_License_History
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Person_Card_With_Filter ctrlPersonCardWithFilter1;
        private ctrl_Driver_Licenses ctrlDriverLicenses1;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlPersonCardWithFilter1 = new ctrl_Person_Card_With_Filter();
            this.ctrlDriverLicenses1 = new ctrl_Driver_Licenses();
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(16, 12);
            this.ctrlDriverLicenses1.Location = new System.Drawing.Point(24, 316);
            this.btnClose.Location = new System.Drawing.Point(624, 588);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(748, 636);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.ctrlPersonCardWithFilter1, this.ctrlDriverLicenses1, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Person License History";
            this.Load += new System.EventHandler(this.frm_Show_Person_License_History_Load);
        }
    }
}
