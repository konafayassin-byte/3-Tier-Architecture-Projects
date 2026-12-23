namespace MyDVLD
{
    partial class frm_Add_Update_Person
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPersonID;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtSecondName;
        private System.Windows.Forms.TextBox txtThirdName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtNationalNo;
        private System.Windows.Forms.DateTimePicker dtpDateOfBirth;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.RadioButton rbFemale;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.ComboBox cbCountry;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.PictureBox pbPersonImage;
        private System.Windows.Forms.LinkLabel llSetImage;
        private System.Windows.Forms.LinkLabel llRemoveImage;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPersonID = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtSecondName = new System.Windows.Forms.TextBox();
            this.txtThirdName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtNationalNo = new System.Windows.Forms.TextBox();
            this.dtpDateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.rbFemale = new System.Windows.Forms.RadioButton();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.cbCountry = new System.Windows.Forms.ComboBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.pbPersonImage = new System.Windows.Forms.PictureBox();
            this.llSetImage = new System.Windows.Forms.LinkLabel();
            this.llRemoveImage = new System.Windows.Forms.LinkLabel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Text = "Add New Person";

            _AddField("Person ID:", this.lblPersonID, 24, 62);
            this.lblPersonID.Text = "N/A";
            _AddField("First Name:", this.txtFirstName, 24, 96);
            _AddField("Second Name:", this.txtSecondName, 24, 134);
            _AddField("Third Name:", this.txtThirdName, 24, 172);
            _AddField("Last Name:", this.txtLastName, 24, 210);
            _AddField("National No:", this.txtNationalNo, 24, 248);
            _AddField("Date of Birth:", this.dtpDateOfBirth, 24, 286);

            this.rbMale.AutoSize = true;
            this.rbMale.Location = new System.Drawing.Point(150, 326);
            this.rbMale.Text = "Male";
            this.rbFemale.AutoSize = true;
            this.rbFemale.Location = new System.Drawing.Point(230, 326);
            this.rbFemale.Text = "Female";
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                new System.Windows.Forms.Label { Text = "Gender:", AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(24, 326) },
                this.rbMale, this.rbFemale
            });

            _AddField("Phone:", this.txtPhone, 380, 96);
            _AddField("Email:", this.txtEmail, 380, 134);
            this.cbCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            _AddField("Country:", this.cbCountry, 380, 172);
            this.txtAddress.Multiline = true;
            _AddField("Address:", this.txtAddress, 380, 210);
            this.txtAddress.Height = 60;

            this.pbPersonImage.BackColor = System.Drawing.Color.FromArgb(35, 41, 54);
            this.pbPersonImage.Location = new System.Drawing.Point(710, 96);
            this.pbPersonImage.Size = new System.Drawing.Size(120, 140);
            this.pbPersonImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.llSetImage.AutoSize = true;
            this.llSetImage.Location = new System.Drawing.Point(710, 246);
            this.llSetImage.Text = "Set Photo";
            this.llSetImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llSetImage_LinkClicked);

            this.llRemoveImage.AutoSize = true;
            this.llRemoveImage.Location = new System.Drawing.Point(780, 246);
            this.llRemoveImage.Text = "Remove";
            this.llRemoveImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llRemoveImage_LinkClicked);

            this.btnSave.Location = new System.Drawing.Point(610, 360);
            this.btnSave.Size = new System.Drawing.Size(110, 36);
            this.btnSave.Tag = "success";
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnClose.Location = new System.Drawing.Point(730, 360);
            this.btnClose.Size = new System.Drawing.Size(100, 36);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(864, 420);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.pbPersonImage, this.llSetImage, this.llRemoveImage, this.btnSave, this.btnClose
            });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DVLD — Person Details";
            this.Load += new System.EventHandler(this.frm_Add_Update_Person_Load);
        }

        private void _AddField(string label, System.Windows.Forms.Control input, int x, int y)
        {
            var lbl = new System.Windows.Forms.Label
            {
                AutoSize = true,
                ForeColor = System.Drawing.Color.FromArgb(148, 163, 184),
                Location = new System.Drawing.Point(x, y + 3),
                Text = label
            };
            input.Location = new System.Drawing.Point(x + 120, y);
            input.Size = new System.Drawing.Size(190, 28);
            this.Controls.Add(lbl);
            this.Controls.Add(input);
        }
    }
}
