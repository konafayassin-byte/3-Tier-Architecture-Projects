namespace MyDVLD
{
    partial class frm_Schedule_Test
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Schedule_Test ctrlScheduleTest1;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlScheduleTest1 = new ctrl_Schedule_Test();
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlScheduleTest1.Location = new System.Drawing.Point(12, 12);
            this.btnClose.Location = new System.Drawing.Point(244, 374);
            this.btnClose.Size = new System.Drawing.Size(104, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(500, 424);
            this.Controls.Add(this.ctrlScheduleTest1);
            this.Controls.Add(this.btnClose);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Schedule Test";
            this.Load += new System.EventHandler(this.frm_Schedule_Test_Load);
        }
    }
}
