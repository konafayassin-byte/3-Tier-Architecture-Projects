namespace MyDVLD
{
    partial class ctrl_Scheduled_Test
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox gbTest;
        private System.Windows.Forms.Label lblLocalAppID;
        private System.Windows.Forms.Label lblDrivingClass;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblTrial;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.Label lblTestID;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbTest = new System.Windows.Forms.GroupBox();
            this.lblLocalAppID = new System.Windows.Forms.Label();
            this.lblDrivingClass = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblTrial = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblFees = new System.Windows.Forms.Label();
            this.lblTestID = new System.Windows.Forms.Label();

            this.gbTest.BackColor = System.Drawing.Color.FromArgb(27, 32, 43);
            this.gbTest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbTest.Text = "Scheduled Test";

            _AddPair("D.L.App ID:", this.lblLocalAppID, 20, 30);
            _AddPair("Driving Class:", this.lblDrivingClass, 20, 60);
            _AddPair("Applicant:", this.lblFullName, 20, 90);
            _AddPair("Trial:", this.lblTrial, 20, 120);
            _AddPair("Date:", this.lblDate, 20, 150);
            _AddPair("Fees:", this.lblFees, 20, 180);
            _AddPair("Test ID:", this.lblTestID, 20, 210);

            this.Controls.Add(this.gbTest);
            this.Size = new System.Drawing.Size(460, 246);
        }

        private void _AddPair(string label, System.Windows.Forms.Label val, int x, int y)
        {
            this.gbTest.Controls.Add(new System.Windows.Forms.Label { Text = label, AutoSize = true, ForeColor = System.Drawing.Color.FromArgb(148, 163, 184), Location = new System.Drawing.Point(x, y) });
            val.AutoSize = true;
            val.Location = new System.Drawing.Point(x + 120, y);
            val.Text = "[????]";
            this.gbTest.Controls.Add(val);
        }
    }
}
