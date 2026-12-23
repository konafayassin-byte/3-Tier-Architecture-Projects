namespace MyDVLD
{
    partial class frm_Show_International_License_Info
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblInfo = new System.Windows.Forms.Label { AutoSize = true, Location = new System.Drawing.Point(24, 36) };
            this.btnClose = new System.Windows.Forms.Button { Location = new System.Drawing.Point(480, 110), Size = new System.Drawing.Size(100, 34), Tag = "secondary", Text = "Close" };
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(604, 166);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnClose);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "International License Info";
            this.Load += new System.EventHandler(this.frm_Show_International_License_Info_Load);
        }
    }
}
