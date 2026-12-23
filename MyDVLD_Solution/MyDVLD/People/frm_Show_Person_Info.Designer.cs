namespace MyDVLD
{
    partial class frm_Show_Person_Info
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_Person_Card ctrlPersonCard1;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlPersonCard1 = new ctrl_Person_Card();
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlPersonCard1.Location = new System.Drawing.Point(16, 16);
            this.ctrlPersonCard1.Size = new System.Drawing.Size(700, 210);

            this.btnClose.Location = new System.Drawing.Point(616, 238);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(732, 290);
            this.Controls.Add(this.ctrlPersonCard1);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Person Information";
            this.Load += new System.EventHandler(this.frm_Show_Person_Info_Load);
        }
    }
}
