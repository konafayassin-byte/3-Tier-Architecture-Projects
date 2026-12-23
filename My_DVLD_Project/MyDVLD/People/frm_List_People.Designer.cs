namespace MyDVLD
{
    partial class frm_List_People
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Button btnAddPerson;
        private System.Windows.Forms.DataGridView dgvPeople;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsPeople;
        private System.Windows.Forms.ToolStripMenuItem miShowDetails;
        private System.Windows.Forms.ToolStripMenuItem miEdit;
        private System.Windows.Forms.ToolStripMenuItem miDelete;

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
            this.btnAddPerson = new System.Windows.Forms.Button();
            this.dgvPeople = new System.Windows.Forms.DataGridView();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmsPeople = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miShowDetails = new System.Windows.Forms.ToolStripMenuItem("Show Details", null, this.miShowDetails_Click);
            this.miEdit = new System.Windows.Forms.ToolStripMenuItem("Edit", null, this.miEdit_Click);
            this.miDelete = new System.Windows.Forms.ToolStripMenuItem("Delete", null, this.miDelete_Click);

            this.cmsPeople.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miShowDetails, this.miEdit, this.miDelete
            });

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblTitle.Location = new System.Drawing.Point(24, 20);
            this.lblTitle.Text = "Manage People";

            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.Items.AddRange(new object[] { "None", "PersonID", "NationalNo", "FirstName", "LastName", "Phone", "CountryName" });
            this.cbFilterBy.Location = new System.Drawing.Point(24, 68);
            this.cbFilterBy.Size = new System.Drawing.Size(160, 28);
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);

            this.txtFilterValue.Location = new System.Drawing.Point(196, 68);
            this.txtFilterValue.Size = new System.Drawing.Size(260, 28);
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);

            this.btnAddPerson.Location = new System.Drawing.Point(850, 64);
            this.btnAddPerson.Size = new System.Drawing.Size(140, 34);
            this.btnAddPerson.Tag = "primary";
            this.btnAddPerson.Text = "+ Add Person";
            this.btnAddPerson.Click += new System.EventHandler(this.btnAddPerson_Click);

            this.dgvPeople.ContextMenuStrip = this.cmsPeople;
            this.dgvPeople.Location = new System.Drawing.Point(24, 114);
            this.dgvPeople.ReadOnly = true;
            this.dgvPeople.Size = new System.Drawing.Size(966, 420);

            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblRecordsCount.Location = new System.Drawing.Point(24, 550);
            this.lblRecordsCount.Text = "Records: 0";

            this.btnClose.Location = new System.Drawing.Point(890, 544);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(1014, 598);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.cbFilterBy, this.txtFilterValue, this.btnAddPerson,
                this.dgvPeople, this.lblRecordsCount, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DVLD — Manage People";
            this.Load += new System.EventHandler(this.frm_List_People_Load);
        }
    }
}
