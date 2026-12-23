namespace MyDVLD
{
    partial class frm_Edit_Test_Type
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtFees;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblID = new System.Windows.Forms.Label { Location = new System.Drawing.Point(130, 28) };
            this.txtTitle = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(130, 68), Size = new System.Drawing.Size(320, 28) };
            this.txtDescription = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(130, 108), Size = new System.Drawing.Size(320, 60), Multiline = true };
            this.txtFees = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(130, 182), Size = new System.Drawing.Size(160, 28) };
            this.btnSave = new System.Windows.Forms.Button { Location = new System.Drawing.Point(240, 228), Size = new System.Drawing.Size(100, 34), Tag = "success", Text = "Save" };
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnClose = new System.Windows.Forms.Button { Location = new System.Drawing.Point(350, 228), Size = new System.Drawing.Size(100, 34), Tag = "secondary", Text = "Close" };
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(480, 284);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                new System.Windows.Forms.Label { Text = "ID:", AutoSize = true, Location = new System.Drawing.Point(24, 28) },
                this.lblID,
                new System.Windows.Forms.Label { Text = "Title:", AutoSize = true, Location = new System.Drawing.Point(24, 72) },
                this.txtTitle,
                new System.Windows.Forms.Label { Text = "Description:", AutoSize = true, Location = new System.Drawing.Point(24, 112) },
                this.txtDescription,
                new System.Windows.Forms.Label { Text = "Fees:", AutoSize = true, Location = new System.Drawing.Point(24, 186) },
                this.txtFees, this.btnSave, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edit Test Type";
            this.Load += new System.EventHandler(this.frm_Edit_Test_Type_Load);
        }
    }
}
