namespace MyDVLD
{
    partial class frm_List_Users
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsUsers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmsUsers = new System.Windows.Forms.ContextMenuStrip(this.components);

            this.cmsUsers.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                new System.Windows.Forms.ToolStripMenuItem("Show Details", null, this.miShowDetails_Click),
                new System.Windows.Forms.ToolStripMenuItem("Edit", null, this.miEdit_Click),
                new System.Windows.Forms.ToolStripMenuItem("Change Password", null, this.miChangePassword_Click),
                new System.Windows.Forms.ToolStripMenuItem("Delete", null, this.miDelete_Click)
            });

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblTitle.Location = new System.Drawing.Point(24, 20);
            this.lblTitle.Text = "Manage Users";

            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.Items.AddRange(new object[] { "None", "UserID", "PersonID", "FullName", "UserName" });
            this.cbFilterBy.Location = new System.Drawing.Point(24, 68);
            this.cbFilterBy.Size = new System.Drawing.Size(160, 28);

            this.txtFilterValue.Location = new System.Drawing.Point(196, 68);
            this.txtFilterValue.Size = new System.Drawing.Size(260, 28);
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);

            this.btnAddUser.Location = new System.Drawing.Point(750, 64);
            this.btnAddUser.Size = new System.Drawing.Size(140, 34);
            this.btnAddUser.Tag = "primary";
            this.btnAddUser.Text = "+ Add User";
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);

            this.dgvUsers.ContextMenuStrip = this.cmsUsers;
            this.dgvUsers.Location = new System.Drawing.Point(24, 114);
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.Size = new System.Drawing.Size(866, 380);

            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblRecordsCount.Location = new System.Drawing.Point(24, 510);
            this.lblRecordsCount.Text = "Records: 0";

            this.btnClose.Location = new System.Drawing.Point(790, 504);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(914, 558);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.cbFilterBy, this.txtFilterValue, this.btnAddUser,
                this.dgvUsers, this.lblRecordsCount, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DVLD — Manage Users";
            this.Load += new System.EventHandler(this.frm_List_Users_Load);
        }
    }
}
