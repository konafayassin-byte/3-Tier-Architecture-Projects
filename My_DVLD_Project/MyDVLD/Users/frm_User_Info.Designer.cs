namespace MyDVLD
{
    partial class frm_User_Info
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_User_Card ctrlUserCard1;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlUserCard1 = new ctrl_User_Card();
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlUserCard1.Location = new System.Drawing.Point(16, 16);
            this.btnClose.Location = new System.Drawing.Point(626, 336);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(748, 388);
            this.Controls.Add(this.ctrlUserCard1);
            this.Controls.Add(this.btnClose);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Information";
            this.Load += new System.EventHandler(this.frm_User_Info_Load);
        }
    }
}
