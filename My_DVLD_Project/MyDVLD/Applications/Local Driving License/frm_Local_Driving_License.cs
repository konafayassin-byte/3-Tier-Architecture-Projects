using System;
using System.Data;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Local_Driving_License : Form
    {
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;
        private int _LocalDrivingLicenseApplicationID = -1;
        private int _SelectedPersonID = -1;
        private cls_LocalDrivingLicenseApplication_BAL _LocalApp;

        public frm_Local_Driving_License()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frm_Local_Driving_License(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
        }

        private void frm_Local_Driving_License_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            _Reset_Default_Values();
            if (_Mode == enMode.Update)
                _Load_Data();
        }

        private void _Fill_License_Classes_In_ComboBox()
        {
            DataTable dt = cls_LicenseClass_BAL.GetAllLicenseClasses();
            cbLicenseClass.Items.Clear();
            foreach (DataRow row in dt.Rows)
                cbLicenseClass.Items.Add(row["ClassName"].ToString());
        }

        private void _Reset_Default_Values()
        {
            _Fill_License_Classes_In_ComboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "New Local Driving License Application";
                _LocalApp = new cls_LocalDrivingLicenseApplication_BAL();
                tpApplicationInfo.Enabled = false;
                cbLicenseClass.SelectedIndex = cbLicenseClass.FindString("Class 3 - Ordinary driving license");
                lblFees.Text = cls_ApplicationType_BAL.Find((int)cls_Application_BAL.enApplicationType.NewDrivingLicense).Fees.ToString("0.00");
                lblApplicationDate.Text = DateTime.Now.ToShortDateString();
                lblCreatedByUser.Text = cls_Global.CurrentUser != null ? cls_Global.CurrentUser.UserName : "admin";
            }
            else
            {
                lblTitle.Text = "Update Local Driving License Application";
                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }
        }

        private void _Load_Data()
        {
            ctrlPersonCardWithFilter1.FilterEnabled = false;
            _LocalApp = cls_LocalDrivingLicenseApplication_BAL.FindByLocalDrivingAppLicenseID(_LocalDrivingLicenseApplicationID);
            if (_LocalApp == null)
            {
                MessageBox.Show($"No Application with ID = {_LocalDrivingLicenseApplicationID}",
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlPersonCardWithFilter1.LoadPersonInfo(_LocalApp.ApplicantPersonID);
            lblLocalDrivingLicebseApplicationID.Text = _LocalApp.LocalDrivingLicenseApplicationID.ToString();
            lblApplicationDate.Text = _LocalApp.ApplicationDate.ToShortDateString();
            cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(_LocalApp.LicenseClassInfo.ClassName);
            lblFees.Text = _LocalApp.PaidFees.ToString("0.00");
            lblCreatedByUser.Text = _LocalApp.CreatedByUserInfo.UserName;
        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _SelectedPersonID = obj;
        }

        private void btnApplicationInfoNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tpApplicationInfo;
                return;
            }

            if (ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please select a person first.", "Select Person",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _SelectedPersonID = ctrlPersonCardWithFilter1.PersonID;
            btnSave.Enabled = true;
            tpApplicationInfo.Enabled = true;
            tcApplicationInfo.SelectedTab = tpApplicationInfo;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            cls_LicenseClass_BAL licenseClass = cls_LicenseClass_BAL.Find(cbLicenseClass.Text);
            if (licenseClass == null) return;

            int activeAppID = cls_Application_BAL.GetActiveApplicationIDForLicenseClass(
                _SelectedPersonID, cls_Application_BAL.enApplicationType.NewDrivingLicense, licenseClass.LicenseClassID);

            if (activeAppID != -1 && _Mode == enMode.AddNew)
            {
                MessageBox.Show($"Person already has an active application (ID = {activeAppID}) for this license class.",
                    "Duplicate Application", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cls_License_BAL.GetActiveLicenseIDByPersonID(_SelectedPersonID, licenseClass.LicenseClassID) != -1)
            {
                MessageBox.Show("Person already holds an active license of this class. Use Renew or Replacement instead.",
                    "Active License Exists", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LocalApp.ApplicantPersonID = _SelectedPersonID;
            _LocalApp.ApplicationDate = DateTime.Now;
            _LocalApp.ApplicationTypeID = (int)cls_Application_BAL.enApplicationType.NewDrivingLicense;
            _LocalApp.ApplicationStatus = cls_Application_BAL.enApplicationStatus.New;
            _LocalApp.LastStatusDate = DateTime.Now;
            _LocalApp.PaidFees = Convert.ToSingle(lblFees.Text);
            _LocalApp.CreatedByUserID = cls_Global.CurrentUser.UserID;
            _LocalApp.LicenseClassID = licenseClass.LicenseClassID;

            if (_LocalApp.Save())
            {
                lblLocalDrivingLicebseApplicationID.Text = _LocalApp.LocalDrivingLicenseApplicationID.ToString();
                _Mode = enMode.Update;
                lblTitle.Text = "Update Local Driving License Application";
                MessageBox.Show("Application saved successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error saving application.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
