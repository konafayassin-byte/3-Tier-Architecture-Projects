using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Replace_Lost_Or_Damaged_License : Form
    {
        private int _NewLicenseID = -1;

        public frm_Replace_Lost_Or_Damaged_License()
        {
            InitializeComponent();
        }

        private void frm_Replace_Lost_Or_Damaged_License_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            rbDamagedLicense.Checked = true;
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedByUser.Text = cls_Global.CurrentUser.UserName;
            _UpdateFees();
        }

        private void _UpdateFees()
        {
            int appTypeID = rbDamagedLicense.Checked
                ? (int)cls_Application_BAL.enApplicationType.ReplaceDamagedDrivingLicense
                : (int)cls_Application_BAL.enApplicationType.ReplaceLostDrivingLicense;

            lblApplicationFees.Text = cls_ApplicationType_BAL.Find(appTypeID).Fees.ToString("0.00");
        }

        private void rbReplacementType_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateFees();
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int LicenseID)
        {
            lblOldLicenseID.Text = LicenseID.ToString();
            llShowLicenseHistory.Enabled = LicenseID != -1;
            if (LicenseID == -1) return;

            if (!ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected license is not active.", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnIssueReplacement.Enabled = false;
                return;
            }

            btnIssueReplacement.Enabled = true;
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            var reason = rbDamagedLicense.Checked
                ? cls_License_BAL.enIssueReason.DamagedReplacement
                : cls_License_BAL.enIssueReason.LostReplacement;

            var newLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Replace(
                reason, cls_Global.CurrentUser.UserID);

            if (newLicense == null)
            {
                MessageBox.Show("Replacement failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _NewLicenseID = newLicense.LicenseID;
            lblApplicationID.Text = newLicense.ApplicationID.ToString();
            lblRreplacedLicenseID.Text = newLicense.LicenseID.ToString();
            btnIssueReplacement.Enabled = false;
            gbReplacementFor.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;
            MessageBox.Show($"License replaced successfully. New License ID = {_NewLicenseID}",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
