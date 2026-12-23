using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class ctrl_Driving_License_Application_Info : UserControl
    {
        private cls_LocalDrivingLicenseApplication_BAL _LocalApp;
        private int _LocalDrivingLicenseApplicationID = -1;
        private int _LicenseID = -1;

        public int LocalDrivingLicenseApplicationID => _LocalDrivingLicenseApplicationID;

        public ctrl_Driving_License_Application_Info()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfoByLocalDrivingAppID(int LocalDrivingLicenseApplicationID)
        {
            _LocalApp = cls_LocalDrivingLicenseApplication_BAL.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseApplicationID);
            if (_LocalApp == null)
            {
                _Reset_Default_Values();
                MessageBox.Show($"No Local Application with ID = {LocalDrivingLicenseApplicationID}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _Fill_Application_Info();
        }

        private void _Fill_Application_Info()
        {
            _LocalDrivingLicenseApplicationID = _LocalApp.LocalDrivingLicenseApplicationID;
            _LicenseID = _LocalApp.GetActiveLicenseID();
            llShowLicenseInfo.Enabled = _LicenseID != -1;

            lblLocalAppID.Text = _LocalApp.LocalDrivingLicenseApplicationID.ToString();
            lblAppliedForClass.Text = _LocalApp.LicenseClassInfo != null ? _LocalApp.LicenseClassInfo.ClassName : "-";
            lblPassedTests.Text = $"{_LocalApp.GetPassedTestCount()}/3";
            ctrlApplicationBasicInfo1.LoadApplicationInfo(_LocalApp.ApplicationID);
        }

        private void _Reset_Default_Values()
        {
            _LocalDrivingLicenseApplicationID = -1;
            _LicenseID = -1;
            lblLocalAppID.Text = "[????]";
            lblAppliedForClass.Text = "[????]";
            lblPassedTests.Text = "0/3";
            llShowLicenseInfo.Enabled = false;
            ctrlApplicationBasicInfo1.ResetApplicationInfo();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_Show_License_Info frm = new frm_Show_License_Info(_LicenseID);
            frm.ShowDialog();
        }
    }
}
