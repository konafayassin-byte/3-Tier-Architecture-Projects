namespace MyDVLD
{
    partial class ctrl_Person_Card_With_Filter
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox gbFilters;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnAddNewPerson;
        private ctrl_Person_Card ctrlPersonCard1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbFilters = new System.Windows.Forms.GroupBox();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnAddNewPerson = new System.Windows.Forms.Button();
            this.ctrlPersonCard1 = new ctrl_Person_Card();
            this.gbFilters.SuspendLayout();
            this.SuspendLayout();

            this.gbFilters.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbFilters.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.gbFilters.Location = new System.Drawing.Point(8, 6);
            this.gbFilters.Size = new System.Drawing.Size(700, 66);
            this.gbFilters.Text = "Find Person";

            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.Items.AddRange(new object[] { "National No", "Person ID" });
            this.cbFilterBy.Location = new System.Drawing.Point(16, 26);
            this.cbFilterBy.Size = new System.Drawing.Size(140, 28);

            this.txtFilterValue.Location = new System.Drawing.Point(168, 26);
            this.txtFilterValue.Size = new System.Drawing.Size(260, 28);

            this.btnFind.Location = new System.Drawing.Point(440, 24);
            this.btnFind.Size = new System.Drawing.Size(110, 30);
            this.btnFind.Tag = "primary";
            this.btnFind.Text = "Search";
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);

            this.btnAddNewPerson.Location = new System.Drawing.Point(562, 24);
            this.btnAddNewPerson.Size = new System.Drawing.Size(120, 30);
            this.btnAddNewPerson.Tag = "success";
            this.btnAddNewPerson.Text = "+ New Person";
            this.btnAddNewPerson.Click += new System.EventHandler(this.btnAddNewPerson_Click);

            this.gbFilters.Controls.Add(this.cbFilterBy);
            this.gbFilters.Controls.Add(this.txtFilterValue);
            this.gbFilters.Controls.Add(this.btnFind);
            this.gbFilters.Controls.Add(this.btnAddNewPerson);

            this.ctrlPersonCard1.Location = new System.Drawing.Point(8, 78);
            this.ctrlPersonCard1.Size = new System.Drawing.Size(700, 210);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.Controls.Add(this.gbFilters);
            this.Controls.Add(this.ctrlPersonCard1);
            this.Size = new System.Drawing.Size(716, 296);
            this.Load += new System.EventHandler(this.ctrl_Person_Card_With_Filter_Load);
            this.gbFilters.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
