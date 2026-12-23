namespace MyDVLD
{
    partial class frm_Change_Password
    {
        private System.ComponentModel.IContainer components = null;
        private ctrl_User_Card ctrlUserCard1;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ctrlUserCard1 = new ctrl_User_Card();
            this.txtCurrentPassword = new System.Windows.Forms.TextBox { UseSystemPasswordChar = true, MaxLength = 20 };
            this.txtNewPassword = new System.Windows.Forms.TextBox { UseSystemPasswordChar = true, MaxLength = 20 };
            this.txtConfirmPassword = new System.Windows.Forms.TextBox { UseSystemPasswordChar = true, MaxLength = 20 };
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.ctrlUserCard1.Location = new System.Drawing.Point(16, 12);
            this.txtCurrentPassword.Location = new System.Drawing.Point(190, 336);
            this.txtCurrentPassword.Size = new System.Drawing.Size(260, 28);
            this.txtNewPassword.Location = new System.Drawing.Point(190, 376);
            this.txtNewPassword.Size = new System.Drawing.Size(260, 28);
            this.txtConfirmPassword.Location = new System.Drawing.Point(190, 416);
            this.txtConfirmPassword.Size = new System.Drawing.Size(260, 28);

            this.btnSave.Location = new System.Drawing.Point(510, 464);
            this.btnSave.Size = new System.Drawing.Size(104, 34);
            this.btnSave.Tag = "success";
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnClose.Location = new System.Drawing.Point(626, 464);
            this.btnClose.Size = new System.Drawing.Size(104, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(748, 516);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.ctrlUserCard1,
                new System.Windows.Forms.Label { Text = "Current Password:", AutoSize = true, Location = new System.Drawing.Point(24, 340) },
                this.txtCurrentPassword,
                new System.Windows.Forms.Label { Text = "New Password:", AutoSize = true, Location = new System.Drawing.Point(24, 380) },
                this.txtNewPassword,
                new System.Windows.Forms.Label { Text = "Confirm Password:", AutoSize = true, Location = new System.Drawing.Point(24, 420) },
                this.txtConfirmPassword,
                this.btnSave, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Change Password";
            this.Load += new System.EventHandler(this.frm_Change_Password_Load);
        }
    }
}
