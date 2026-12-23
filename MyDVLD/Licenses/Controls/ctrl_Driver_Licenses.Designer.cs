namespace MyDVLD
{
    partial class ctrl_Driver_Licenses
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tcLicenses;
        private System.Windows.Forms.TabPage tpLocal;
        private System.Windows.Forms.TabPage tpInternational;
        private System.Windows.Forms.DataGridView dgvLocalLicensesHistory;
        private System.Windows.Forms.DataGridView dgvInternationalLicensesHistory;
        private System.Windows.Forms.Label lblLocalCount;
        private System.Windows.Forms.Label lblInternationalCount;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tcLicenses = new System.Windows.Forms.TabControl();
            this.tpLocal = new System.Windows.Forms.TabPage("Local Licenses");
            this.tpInternational = new System.Windows.Forms.TabPage("International Licenses");
            this.dgvLocalLicensesHistory = new System.Windows.Forms.DataGridView();
            this.dgvInternationalLicensesHistory = new System.Windows.Forms.DataGridView();
            this.lblLocalCount = new System.Windows.Forms.Label();
            this.lblInternationalCount = new System.Windows.Forms.Label();

            this.dgvLocalLicensesHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvLocalLicensesHistory.Height = 200;
            this.dgvLocalLicensesHistory.ReadOnly = true;
            this.lblLocalCount.Location = new System.Drawing.Point(8, 208);
            this.lblLocalCount.AutoSize = true;
            this.tpLocal.Controls.Add(this.dgvLocalLicensesHistory);
            this.tpLocal.Controls.Add(this.lblLocalCount);

            this.dgvInternationalLicensesHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvInternationalLicensesHistory.Height = 200;
            this.dgvInternationalLicensesHistory.ReadOnly = true;
            this.lblInternationalCount.Location = new System.Drawing.Point(8, 208);
            this.lblInternationalCount.AutoSize = true;
            this.tpInternational.Controls.Add(this.dgvInternationalLicensesHistory);
            this.tpInternational.Controls.Add(this.lblInternationalCount);

            this.tcLicenses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcLicenses.Controls.Add(this.tpLocal);
            this.tcLicenses.Controls.Add(this.tpInternational);

            this.Controls.Add(this.tcLicenses);
            this.Size = new System.Drawing.Size(700, 260);
        }
    }
}
