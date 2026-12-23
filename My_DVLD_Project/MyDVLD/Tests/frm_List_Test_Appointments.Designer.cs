namespace MyDVLD
{
    partial class frm_List_Test_Appointments
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private ctrl_Driving_License_Application_Info ctrlDrivingLicenseApplicationInfo1;
        private System.Windows.Forms.Button btnAddNewAppointment;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsAppointments;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.ctrlDrivingLicenseApplicationInfo1 = new ctrl_Driving_License_Application_Info();
            this.btnAddNewAppointment = new System.Windows.Forms.Button();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmsAppointments = new System.Windows.Forms.ContextMenuStrip(this.components);

            this.cmsAppointments.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                new System.Windows.Forms.ToolStripMenuItem("Edit Appointment", null, this.miEdit_Click),
                new System.Windows.Forms.ToolStripMenuItem("Take Test", null, this.miTakeTest_Click)
            });

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Text = "Test Appointments";

            this.ctrlDrivingLicenseApplicationInfo1.Location = new System.Drawing.Point(16, 52);

            this.btnAddNewAppointment.Location = new System.Drawing.Point(552, 344);
            this.btnAddNewAppointment.Size = new System.Drawing.Size(160, 34);
            this.btnAddNewAppointment.Tag = "primary";
            this.btnAddNewAppointment.Text = "+ Schedule Test";
            this.btnAddNewAppointment.Click += new System.EventHandler(this.btnAddNewAppointment_Click);

            this.dgvAppointments.ContextMenuStrip = this.cmsAppointments;
            this.dgvAppointments.Location = new System.Drawing.Point(20, 388);
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.Size = new System.Drawing.Size(692, 180);

            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblRecordsCount.Location = new System.Drawing.Point(20, 582);
            this.lblRecordsCount.Text = "Records: 0";

            this.btnClose.Location = new System.Drawing.Point(612, 576);
            this.btnClose.Size = new System.Drawing.Size(100, 34);
            this.btnClose.Tag = "secondary";
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.ClientSize = new System.Drawing.Size(732, 626);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.ctrlDrivingLicenseApplicationInfo1, this.btnAddNewAppointment,
                this.dgvAppointments, this.lblRecordsCount, this.btnClose
            });
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DVLD — Test Appointments";
            this.Load += new System.EventHandler(this.frm_List_Test_Appointments_Load);
        }
    }
}
