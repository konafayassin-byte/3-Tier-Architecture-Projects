namespace MyDVLD
{
    partial class frm_List_International_License_Applications
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.DataGridView dgvInternational;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label { AutoSize = true, Location = new System.Drawing.Point(24, 20), Text = "International License Applications" };
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnNew = new System.Windows.Forms.Button { Location = new System.Drawing.Point(750, 56), Size = new System.Drawing.Size(180, 34), Tag = "primary", Text = "+ New International" };
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            this.dgvInternational = new System.Windows.Forms.DataGridView { Location = new System.Drawing.Point(24, 104), Size = new System.Drawing.Size(906, 380), ReadOnly = true };
            this.lblRecordsCount = new System.Windows.Forms.Label { AutoSize = true, Location = new System.Drawing.Point(24, 502), Text = "Records: 0" };
            this.btnClose = new System.Windows.Forms.Button { Location = new System.Drawing.Point(830, 496), Size = new System.Drawing.Size(100, 34), Tag = "secondary", Text = "Close" };
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(954, 550);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.btnNew, this.dgvInternational, this.lblRecordsCount, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "International Licenses";
            this.Load += new System.EventHandler(this.frm_List_International_License_Applications_Load);
        }
    }
}
