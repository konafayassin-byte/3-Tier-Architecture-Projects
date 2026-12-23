using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class ctrl_Application_Basic_Info : UserControl
    {
        private cls_Application_BAL _Application;
        private int _ApplicationID = -1;

        public int ApplicationID => _ApplicationID;

        public ctrl_Application_Basic_Info()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfo(int ApplicationID)
        {
            _Application = cls_Application_BAL.FindBaseApplication(ApplicationID);
            if (_Application == null)
            {
                ResetApplicationInfo();
                MessageBox.Show($"No Application found with ID = {ApplicationID}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _ApplicationID = _Application.ApplicationID;
            lblApplicationID.Text = _Application.ApplicationID.ToString();
            lblStatus.Text = _Application.StatusText;
            lblType.Text = _Application.ApplicationTypeInfo != null ? _Application.ApplicationTypeInfo.Title : "-";
            lblFees.Text = _Application.PaidFees.ToString("0.00");
            lblApplicant.Text = _Application.ApplicantFullName;
            lblDate.Text = _Application.ApplicationDate.ToShortDateString();
            lblStatusDate.Text = _Application.LastStatusDate.ToShortDateString();
            lblCreatedByUser.Text = _Application.CreatedByUserInfo != null ? _Application.CreatedByUserInfo.UserName : "-";
            llViewPersonInfo.Enabled = true;
        }

        public void ResetApplicationInfo()
        {
            _ApplicationID = -1;
            _Application = null;
            lblApplicationID.Text = "[????]";
            lblStatus.Text = "[????]";
            lblType.Text = "[????]";
            lblFees.Text = "[????]";
            lblApplicant.Text = "[????]";
            lblDate.Text = "[????]";
            lblStatusDate.Text = "[????]";
            lblCreatedByUser.Text = "[????]";
            llViewPersonInfo.Enabled = false;
        }

        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_Application == null) return;
            frm_Show_Person_Info frm = new frm_Show_Person_Info(_Application.ApplicantPersonID);
            frm.ShowDialog();
            LoadApplicationInfo(_ApplicationID);
        }
    }
}
