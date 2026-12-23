namespace MyDVLD
{
    partial class frm_List_Detained_Licenses
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnDetain;
        private System.Windows.Forms.Button btnRelease;
        private System.Windows.Forms.DataGridView dgvDetainedLicenses;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsDetained;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label { AutoSize = true, Text = "Detained Licenses" };
            this.btnDetain = new System.Windows.Forms.Button { Tag = "danger", Text = "Detain License" };
            this.btnRelease = new System.Windows.Forms.Button { Tag = "success", Text = "Release License" };
            this.dgvDetainedLicenses = new System.Windows.Forms.DataGridView { ReadOnly = true };
            this.lblRecordsCount = new System.Windows.Forms.Label { AutoSize = true, Text = "Records: 0" };
            this.btnClose = new System.Windows.Forms.Button { Tag = "secondary", Text = "Close" };
            this.cmsDetained = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmsDetained.Items.Add(new System.Windows.Forms.ToolStripMenuItem("Release Detained License", null, this.miReleaseSelected_Click));

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(24, 20);
            this.btnDetain.Location = new System.Drawing.Point(670, 56);
            this.btnDetain.Size = new System.Drawing.Size(140, 34);
            this.btnDetain.Click += new System.EventHandler(this.btnDetain_Click);
            this.btnRelease.Location = new System.Drawing.Point(820, 56);
            this.btnRelease.Size = new System.Drawing.Size(140, 34);
            this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);
            this.dgvDetainedLicenses.ContextMenuStrip = this.cmsDetained;
            this.dgvDetainedLicenses.Location = new System.Drawing.Point(24, 104);
            this.dgvDetainedLicenses.Size = new System.Drawing.Size(936, 390);
            this.lblRecordsCount.Location = new System.Drawing.Point(24, 512);
            this.btnClose.Location = new System.Drawing.Point(860, 506);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(984, 560);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.btnDetain, this.btnRelease, this.dgvDetainedLicenses, this.lblRecordsCount, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Detained Licenses";
            this.Load += new System.EventHandler(this.frm_List_Detained_Licenses_Load);
        }
    }
}
