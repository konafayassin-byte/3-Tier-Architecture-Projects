namespace MyDVLD
{
    partial class frm_Take_Test
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Scheduled_Test ctrlScheduledTest1;
        private System.Windows.Forms.RadioButton rbPass;
        private System.Windows.Forms.RadioButton rbFail;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlScheduledTest1 = new ctrl_Scheduled_Test();
            this.rbPass = new System.Windows.Forms.RadioButton { AutoSize = true, Text = "Pass" };
            this.rbFail = new System.Windows.Forms.RadioButton { AutoSize = true, Text = "Fail" };
            this.txtNotes = new System.Windows.Forms.TextBox { Multiline = true };
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlScheduledTest1.Location = new System.Drawing.Point(16, 16);
            this.rbPass.Location = new System.Drawing.Point(136, 276);
            this.rbFail.Location = new System.Drawing.Point(220, 276);
            this.txtNotes.Location = new System.Drawing.Point(136, 314);
            this.txtNotes.Size = new System.Drawing.Size(340, 64);

            this.btnSave.Location = new System.Drawing.Point(260, 394);
            this.btnSave.Size = new System.Drawing.Size(104, 34);
            this.btnSave.Tag = "success";
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnClose.Location = new System.Drawing.Point(372, 394);
            this.btnClose.Size = new System.Drawing.Size(104, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(496, 444);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.ctrlScheduledTest1,
                new System.Windows.Forms.Label { Text = "Result:", AutoSize = true, Location = new System.Drawing.Point(24, 276) },
                this.rbPass, this.rbFail,
                new System.Windows.Forms.Label { Text = "Notes:", AutoSize = true, Location = new System.Drawing.Point(24, 314) },
                this.txtNotes, this.btnSave, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Take Test";
            this.Load += new System.EventHandler(this.frm_Take_Test_Load);
        }
    }
}
