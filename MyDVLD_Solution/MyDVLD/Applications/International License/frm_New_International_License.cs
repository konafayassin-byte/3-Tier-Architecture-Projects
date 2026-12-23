using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_New_International_License : Form
    {
        private int _InternationalLicenseID = -1;

        public frm_New_International_License() => InitializeComponent();

        private void frm_New_International_License_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToShortDateString();
            lblFees.Text = cls_ApplicationType_BAL.Find((int)cls_Application_BAL.enApplicationType.NewInternationalLicense).Fees.ToString("0.00");
            lblCreatedByUser.Text = cls_Global.CurrentUser.UserName;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int LicenseID)
        {
            lblLocalLicenseID.Text = LicenseID.ToString();
            llShowLicenseHistory.Enabled = LicenseID != -1;
            if (LicenseID == -1) return;

            var lic = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;
            if (lic.LicenseClass != 3 || !lic.IsActive || lic.IsLicenseExpired())
            {
                MessageBox.Show("International license requires an active, non-expired Class 3 Ordinary license.",
                    "Not Eligible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnIssueLicense.Enabled = false;
                return;
            }

            int activeIntlID = cls_InternationalLicense_BAL.GetActiveInternationalLicenseIDByDriverID(lic.DriverID);
            if (activeIntlID != -1)
            {
                MessageBox.Show($"Driver already has an active International License (ID = {activeIntlID}).",
                    "Active License Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnIssueLicense.Enabled = false;
                return;
            }

            btnIssueLicense.Enabled = true;
        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {
            var localLic = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;
            cls_InternationalLicense_BAL intl = new cls_InternationalLicense_BAL();
            intl.ApplicantPersonID = localLic.DriverInfo.PersonID;
            intl.ApplicationDate = DateTime.Now;
            intl.ApplicationStatus = cls_Application_BAL.enApplicationStatus.Completed;
            intl.LastStatusDate = DateTime.Now;
            intl.PaidFees = Convert.ToSingle(lblFees.Text);
            intl.CreatedByUserID = cls_Global.CurrentUser.UserID;
            intl.DriverID = localLic.DriverID;
            intl.IssuedUsingLocalLicenseID = localLic.LicenseID;
            intl.IssueDate = DateTime.Now;
            intl.ExpirationDate = DateTime.Now.AddYears(1);

            if (!intl.Save())
            {
                MessageBox.Show("Failed to issue International License.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _InternationalLicenseID = intl.InternationalLicenseID;
            lblApplicationID.Text = intl.ApplicationID.ToString();
            lblInternationalLicenseID.Text = _InternationalLicenseID.ToString();
            btnIssueLicense.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;
            MessageBox.Show($"International License Issued! ID = {_InternationalLicenseID}",
                "Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var personID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            new frm_Show_Person_License_History(personID).ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new frm_Show_International_License_Info(_InternationalLicenseID).ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
