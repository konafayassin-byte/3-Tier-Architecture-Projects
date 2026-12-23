using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Release_Detained_License : Form
    {
        private int _SelectedLicenseID = -1;

        public frm_Release_Detained_License()
        {
            InitializeComponent();
        }

        public frm_Release_Detained_License(int LicenseID)
        {
            InitializeComponent();
            _SelectedLicenseID = LicenseID;
        }

        private void frm_Release_Detained_License_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            if (_SelectedLicenseID != -1)
            {
                ctrlDriverLicenseInfoWithFilter1.LoadLicenseInfo(_SelectedLicenseID);
                ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            }
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int LicenseID)
        {
            _SelectedLicenseID = LicenseID;
            lblLicenseID.Text = LicenseID.ToString();
            llShowLicenseHistory.Enabled = LicenseID != -1;
            if (LicenseID == -1) return;

            var lic = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;
            if (!lic.IsDetained)
            {
                MessageBox.Show("Selected license is not currently detained.", "Not Detained",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnRelease.Enabled = false;
                return;
            }

            float appFees = cls_ApplicationType_BAL.Find((int)cls_Application_BAL.enApplicationType.ReleaseDetainedDrivingLicsense).Fees;
            lblDetainID.Text = lic.DetainedInfo.DetainID.ToString();
            lblDetainDate.Text = lic.DetainedInfo.DetainDate.ToShortDateString();
            lblApplicationFees.Text = appFees.ToString("0.00");
            lblFineFees.Text = lic.DetainedInfo.FineFees.ToString("0.00");
            lblTotalFees.Text = (appFees + lic.DetainedInfo.FineFees).ToString("0.00");
            lblCreatedByUser.Text = lic.DetainedInfo.CreatedByUserInfo.UserName;
            btnRelease.Enabled = true;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            int appID = -1;
            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.ReleaseDetainedLicense(
                cls_Global.CurrentUser.UserID, ref appID))
            {
                lblApplicationID.Text = appID.ToString();
                btnRelease.Enabled = false;
                ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
                llShowLicenseInfo.Enabled = true;
                MessageBox.Show($"License released. Release Application ID = {appID}", "Released",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to release detained license.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var personID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            new frm_Show_Person_License_History(personID).ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new frm_Show_License_Info(_SelectedLicenseID).ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
