namespace MyDVLD
{
    partial class frm_List_Drivers
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvDrivers;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label { AutoSize = true, Location = new System.Drawing.Point(24, 20), Text = "Manage Drivers" };
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.dgvDrivers = new System.Windows.Forms.DataGridView { Location = new System.Drawing.Point(24, 72), Size = new System.Drawing.Size(880, 410), ReadOnly = true };
            this.lblRecordsCount = new System.Windows.Forms.Label { AutoSize = true, Location = new System.Drawing.Point(24, 498), Text = "Records: 0" };
            this.btnClose = new System.Windows.Forms.Button { Location = new System.Drawing.Point(804, 492), Size = new System.Drawing.Size(100, 34), Tag = "secondary", Text = "Close" };
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(928, 546);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.dgvDrivers, this.lblRecordsCount, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Drivers";
            this.Load += new System.EventHandler(this.frm_List_Drivers_Load);
        }
    }
}
