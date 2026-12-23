namespace MyDVLD
{
    partial class ctrl_Schedule_Test
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox gbTestInfo;
        private System.Windows.Forms.GroupBox gbRetakeTestInfo;
        private System.Windows.Forms.Label lblLocalAppID;
        private System.Windows.Forms.Label lblDrivingClass;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblTrial;
        private System.Windows.Forms.DateTimePicker dtpTestDate;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.Label lblRetakeAppFees;
        private System.Windows.Forms.Label lblTotalFees;
        private System.Windows.Forms.Label lblRetakeTestAppID;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbTestInfo = new System.Windows.Forms.GroupBox();
            this.gbRetakeTestInfo = new System.Windows.Forms.GroupBox();
            this.lblLocalAppID = new System.Windows.Forms.Label();
            this.lblDrivingClass = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblTrial = new System.Windows.Forms.Label();
            this.dtpTestDate = new System.Windows.Forms.DateTimePicker();
            this.lblFees = new System.Windows.Forms.Label();
            this.lblRetakeAppFees = new System.Windows.Forms.Label();
            this.lblTotalFees = new System.Windows.Forms.Label();
            this.lblRetakeTestAppID = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();

            this.gbTestInfo.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbTestInfo.Location = new System.Drawing.Point(8, 8);
            this.gbTestInfo.Size = new System.Drawing.Size(460, 224);
            this.gbTestInfo.Text = "Schedule Test";

            _AddPair(this.gbTestInfo, "D.L.App ID:", this.lblLocalAppID, 20, 30);
            _AddPair(this.gbTestInfo, "Driving Class:", this.lblDrivingClass, 20, 62);
            _AddPair(this.gbTestInfo, "Applicant:", this.lblFullName, 20, 94);
            _AddPair(this.gbTestInfo, "Trial:", this.lblTrial, 20, 126);
            this.gbTestInfo.Controls.Add(new System.Windows.Forms.Label { Text = "Date:", AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(20, 158) });
            this.dtpTestDate.Location = new System.Drawing.Point(145, 154);
            this.dtpTestDate.Size = new System.Drawing.Size(220, 28);
            this.gbTestInfo.Controls.Add(this.dtpTestDate);
            _AddPair(this.gbTestInfo, "Test Fees:", this.lblFees, 20, 192);

            this.gbRetakeTestInfo.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbRetakeTestInfo.Location = new System.Drawing.Point(8, 240);
            this.gbRetakeTestInfo.Size = new System.Drawing.Size(460, 112);
            this.gbRetakeTestInfo.Text = "Retake Test Info";
            _AddPair(this.gbRetakeTestInfo, "Retake Fees:", this.lblRetakeAppFees, 20, 30);
            _AddPair(this.gbRetakeTestInfo, "Total Fees:", this.lblTotalFees, 20, 60);
            _AddPair(this.gbRetakeTestInfo, "Retake App ID:", this.lblRetakeTestAppID, 240, 30);

            this.btnSave.Location = new System.Drawing.Point(348, 362);
            this.btnSave.Size = new System.Drawing.Size(120, 34);
            this.btnSave.Tag = "success";
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.BackColor = System.Drawing.Color.FromArgb(18, 21, 28);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.gbTestInfo, this.gbRetakeTestInfo, this.btnSave
            });
            this.Size = new System.Drawing.Size(476, 404);
        }

        private void _AddPair(System.Windows.Forms.GroupBox gb, string label, System.Windows.Forms.Label val, int x, int y)
        {
            gb.Controls.Add(new System.Windows.Forms.Label { Text = label, AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(x, y) });
            val.AutoSize = true;
            val.Location = new System.Drawing.Point(x + 125, y);
            val.Text = "[????]";
            gb.Controls.Add(val);
        }
    }
}
