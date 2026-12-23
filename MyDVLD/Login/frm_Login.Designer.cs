namespace MyDVLD
{
    partial class frm_Login
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkRememberMe;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkRememberMe = new System.Windows.Forms.CheckBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            // pnlCard
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.pnlCard.Location = new System.Drawing.Point(36, 36);
            this.pnlCard.Size = new System.Drawing.Size(388, 340);
            this.pnlCard.Tag = "card";
            this.pnlCard.Controls.Add(this.btnClose);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.chkRememberMe);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtUserName);
            this.pnlCard.Controls.Add(this.lblUserName);
            this.pnlCard.Controls.Add(this.lblSubtitle);
            this.pnlCard.Controls.Add(this.lblTitle);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblTitle.Location = new System.Drawing.Point(28, 24);
            this.lblTitle.Text = "DVLD System Sign In";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSubtitle.Location = new System.Drawing.Point(30, 58);
            this.lblSubtitle.Text = "Driving & Vehicle License Department";

            // lblUserName
            this.lblUserName.AutoSize = true;
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblUserName.Location = new System.Drawing.Point(30, 102);
            this.lblUserName.Text = "Username";

            // txtUserName
            this.txtUserName.BackColor = System.Drawing.Color.FromArgb(35, 41, 54);
            this.txtUserName.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtUserName.Location = new System.Drawing.Point(30, 124);
            this.txtUserName.MaxLength = 20;
            this.txtUserName.Size = new System.Drawing.Size(328, 28);

            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblPassword.Location = new System.Drawing.Point(30, 166);
            this.lblPassword.Text = "Password";

            // txtPassword
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(35, 41, 54);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtPassword.Location = new System.Drawing.Point(30, 188);
            this.txtPassword.MaxLength = 20;
            this.txtPassword.Size = new System.Drawing.Size(328, 28);
            this.txtPassword.UseSystemPasswordChar = true;

            // chkRememberMe
            this.chkRememberMe.AutoSize = true;
            this.chkRememberMe.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.chkRememberMe.Location = new System.Drawing.Point(30, 228);
            this.chkRememberMe.Text = "Remember credentials on this workstation";

            // btnLogin
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Location = new System.Drawing.Point(30, 272);
            this.btnLogin.Size = new System.Drawing.Size(220, 38);
            this.btnLogin.Tag = "primary";
            this.btnLogin.Text = "Sign In";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(35, 41, 54);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(260, 272);
            this.btnClose.Size = new System.Drawing.Size(98, 38);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Exit";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // frm_Login
            this.AcceptButton = this.btnLogin;
            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(460, 412);
            this.Controls.Add(this.pnlCard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DVLD — Sign In";
            this.Load += new System.EventHandler(this.frm_Login_Load);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
