namespace MyDVLD
{
    partial class frm_List_Application_Types
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvTypes;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsTypes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cmsTypes = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmsTypes.Items.Add(new System.Windows.Forms.ToolStripMenuItem("Edit Application Type", null, this.miEdit_Click));
            this.dgvTypes = new System.Windows.Forms.DataGridView { Location = new System.Drawing.Point(24, 24), Size = new System.Drawing.Size(720, 340), ReadOnly = true, ContextMenuStrip = this.cmsTypes };
            this.btnClose = new System.Windows.Forms.Button { Location = new System.Drawing.Point(644, 380), Size = new System.Drawing.Size(100, 34), Tag = "secondary", Text = "Close" };
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(768, 434);
            this.Controls.Add(this.dgvTypes);
            this.Controls.Add(this.btnClose);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Application Types";
            this.Load += new System.EventHandler(this.frm_List_Application_Types_Load);
        }
    }
}
