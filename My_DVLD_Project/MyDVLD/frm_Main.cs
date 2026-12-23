using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{

    //  taskkill /F /IM MyDVLD.exe /T
    public partial class frm_Main : Form
    {
        private readonly frm_Login _frmLogin;

        public frm_Main(frm_Login loginForm)
        {
            InitializeComponent();
            _frmLogin = loginForm;
        }

        private void frm_Main_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            cls_Theme_Helper.ApplyContextMenuTheme(cmsApplications);
            cls_Theme_Helper.ApplyContextMenuTheme(cmsAccount);
            _Refresh_Dashboard_Stats();

            if (cls_Global.CurrentUser != null)
            {
                lblCurrentUser.Text = $"Signed in as: {cls_Global.CurrentUser.UserName}";
            }
        }

        private void _Refresh_Dashboard_Stats()
        {
            lblPeopleCount.Text = cls_Person_BAL.GetAllPeople().Rows.Count.ToString();
            lblDriversCount.Text = cls_Driver_BAL.GetAllDrivers().Rows.Count.ToString();
            lblLocalAppsCount.Text = cls_LocalDrivingLicenseApplication_BAL.GetAllLocalDrivingLicenseApplications().Rows.Count.ToString();
            lblDetainedCount.Text = cls_DetainedLicense_BAL.GetAllDetainedLicenses().Rows.Count.ToString();
        }

        private void btnNavPeople_Click(object sender, EventArgs e)
        {
            frm_List_People frm = new frm_List_People();
            frm.ShowDialog();
            _Refresh_Dashboard_Stats();
        }

        private void btnNavDrivers_Click(object sender, EventArgs e)
        {
            frm_List_Drivers frm = new frm_List_Drivers();
            frm.ShowDialog();
            _Refresh_Dashboard_Stats();
        }

        private void btnNavUsers_Click(object sender, EventArgs e)
        {
            frm_List_Users frm = new frm_List_Users();
            frm.ShowDialog();
        }

        private void btnNavApplications_Click(object sender, EventArgs e)
        {
            cmsApplications.Show(btnNavApplications, new System.Drawing.Point(btnNavApplications.Width, 0));
        }

        private void btnNavAccount_Click(object sender, EventArgs e)
        {
            cmsAccount.Show(btnNavAccount, new System.Drawing.Point(btnNavAccount.Width, 0));
        }

        private void miLocalLicense_Click(object sender, EventArgs e)
        {
            frm_Local_Driving_License frm = new frm_Local_Driving_License();
            frm.ShowDialog();
            _Refresh_Dashboard_Stats();
        }

        private void miInternationalLicense_Click(object sender, EventArgs e)
        {
            frm_New_International_License frm = new frm_New_International_License();
            frm.ShowDialog();
        }

        private void miRenewLicense_Click(object sender, EventArgs e)
        {
            frm_Renew_Local_Driving_License frm = new frm_Renew_Local_Driving_License();
            frm.ShowDialog();
        }

        private void miReplaceLicense_Click(object sender, EventArgs e)
        {
            frm_Replace_Lost_Or_Damaged_License frm = new frm_Replace_Lost_Or_Damaged_License();
            frm.ShowDialog();
        }

        private void miManageLocalApps_Click(object sender, EventArgs e)
        {
            frm_List_Local_Driving_License_Applications frm = new frm_List_Local_Driving_License_Applications();
            frm.ShowDialog();
            _Refresh_Dashboard_Stats();
        }

        private void miManageInternationalApps_Click(object sender, EventArgs e)
        {
            frm_List_International_License_Applications frm = new frm_List_International_License_Applications();
            frm.ShowDialog();
        }

        private void miDetainLicense_Click(object sender, EventArgs e)
        {
            frm_Detain_License frm = new frm_Detain_License();
            frm.ShowDialog();
            _Refresh_Dashboard_Stats();
        }

        private void miReleaseDetained_Click(object sender, EventArgs e)
        {
            frm_Release_Detained_License frm = new frm_Release_Detained_License();
            frm.ShowDialog();
            _Refresh_Dashboard_Stats();
        }

        private void miManageDetained_Click(object sender, EventArgs e)
        {
            frm_List_Detained_Licenses frm = new frm_List_Detained_Licenses();
            frm.ShowDialog();
            _Refresh_Dashboard_Stats();
        }

        private void miManageAppTypes_Click(object sender, EventArgs e)
        {
            frm_List_Application_Types frm = new frm_List_Application_Types();
            frm.ShowDialog();
        }

        private void miManageTestTypes_Click(object sender, EventArgs e)
        {
            frm_List_Test_Types frm = new frm_List_Test_Types();
            frm.ShowDialog();
        }

        private void miCurrentUserInfo_Click(object sender, EventArgs e)
        {
            frm_User_Info frm = new frm_User_Info(cls_Global.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void miChangePassword_Click(object sender, EventArgs e)
        {
            frm_Change_Password frm = new frm_Change_Password(cls_Global.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void miSignOut_Click(object sender, EventArgs e)
        {
            cls_Global.CurrentUser = null;
            this.Close();
            _frmLogin.Show();
        }
    }
}
