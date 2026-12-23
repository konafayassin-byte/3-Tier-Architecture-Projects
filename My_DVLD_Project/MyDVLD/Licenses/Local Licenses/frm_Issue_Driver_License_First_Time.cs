using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Issue_Driver_License_First_Time : Form
    {
        private readonly int _LocalAppID;
        private cls_LocalDrivingLicenseApplication_BAL _LocalApp;

        public frm_Issue_Driver_License_First_Time(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _LocalApp = null;
            _LocalAppID = LocalDrivingLicenseApplicationID;
        }

        private void frm_Issue_Driver_License_First_Time_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            _LocalApp = cls_LocalDrivingLicenseApplication_BAL.FindByLocalDrivingAppLicenseID(_LocalAppID);

            if (_LocalApp == null || !_LocalApp.PassedAllTests())
            {
                MessageBox.Show("Applicant must pass all 3 tests before issuing a license.",
                    "Not Eligible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LocalAppID);
        }

        private void btnIssueLicense_Click(object sender, EventArgs e)
        {
            int licenseID = _LocalApp.IssueLicenseForTheFirstTime(txtNotes.Text.Trim(), cls_Global.CurrentUser.UserID);
            if (licenseID != -1)
            {
                MessageBox.Show($"License Issued Successfully with License ID = {licenseID}",
                    "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("License issuance failed.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
