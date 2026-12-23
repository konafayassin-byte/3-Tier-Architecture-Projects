using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Renew_Local_Driving_License : Form
    {
        private int _NewLicenseID = -1;

        public frm_Renew_Local_Driving_License()
        {
            InitializeComponent();
        }

        private void frm_Renew_Local_Driving_License_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            ctrlDriverLicenseInfoWithFilter1.txtLicenseIDFocus();

            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblApplicationFees.Text = cls_ApplicationType_BAL.Find((int)cls_Application_BAL.enApplicationType.RenewDrivingLicense).Fees.ToString("0.00");
            lblCreatedByUser.Text = cls_Global.CurrentUser.UserName;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int LicenseID)
        {
            lblOldLicenseID.Text = LicenseID.ToString();
            llShowLicenseHistory.Enabled = LicenseID != -1;
            if (LicenseID == -1) return;

            var lic = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;
            lblExpirationDate.Text = DateTime.Now.AddYears(lic.LicenseClassInfo.DefaultValidityLength).ToShortDateString();
            lblLicenseFees.Text = lic.LicenseClassInfo.ClassFees.ToString("0.00");
            lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + lic.LicenseClassInfo.ClassFees).ToString("0.00");
            txtNotes.Text = lic.Notes;

            if (!lic.IsLicenseExpired())
            {
                MessageBox.Show($"License is not yet expired. It expires on {lic.ExpirationDate.ToShortDateString()}",
                    "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnRenewLicense.Enabled = false;
                return;
            }

            if (!lic.IsActive)
            {
                MessageBox.Show("Selected license is inactive.", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnRenewLicense.Enabled = false;
                return;
            }

            btnRenewLicense.Enabled = true;
        }

        private void btnRenewLicense_Click(object sender, EventArgs e)
        {
            var newLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.RenewLicense(
                txtNotes.Text.Trim(), cls_Global.CurrentUser.UserID);

            if (newLicense == null)
            {
                MessageBox.Show("Failed to renew license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _NewLicenseID = newLicense.LicenseID;
            lblApplicationID.Text = newLicense.ApplicationID.ToString();
            lblRenewedLicenseID.Text = newLicense.LicenseID.ToString();
            btnRenewLicense.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;
            MessageBox.Show($"License renewed. New License ID = {_NewLicenseID}", "Renewed",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var personID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            frm_Show_Person_License_History frm = new frm_Show_Person_License_History(personID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_Show_License_Info frm = new frm_Show_License_Info(_NewLicenseID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
