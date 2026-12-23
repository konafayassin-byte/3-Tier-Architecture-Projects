using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class ctrl_Schedule_Test : UserControl
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enum enCreationMode { FirstTimeSchedule = 0, RetakeTestSchedule = 1 }

        private enMode _Mode = enMode.AddNew;
        private enCreationMode _CreationMode = enCreationMode.FirstTimeSchedule;
        private cls_TestType_BAL.enTestType _TestTypeID = cls_TestType_BAL.enTestType.VisionTest;
        private cls_LocalDrivingLicenseApplication_BAL _LocalApp;
        private cls_TestAppointment_BAL _Appointment;
        private int _LocalAppID = -1;
        private int _AppointmentID = -1;

        public cls_TestType_BAL.enTestType TestTypeID
        {
            get => _TestTypeID;
            set => _TestTypeID = value;
        }

        public ctrl_Schedule_Test()
        {
            InitializeComponent();
        }

        public void LoadInfo(int LocalDrivingLicenseApplicationID, int AppointmentID = -1)
        {
            _Mode = AppointmentID == -1 ? enMode.AddNew : enMode.Update;
            _LocalAppID = LocalDrivingLicenseApplicationID;
            _AppointmentID = AppointmentID;
            _LocalApp = cls_LocalDrivingLicenseApplication_BAL.FindByLocalDrivingAppLicenseID(_LocalAppID);

            if (_LocalApp == null)
            {
                btnSave.Enabled = false;
                return;
            }

            _CreationMode = _LocalApp.DoesAttendTestType(_TestTypeID)
                ? enCreationMode.RetakeTestSchedule
                : enCreationMode.FirstTimeSchedule;

            gbRetakeTestInfo.Enabled = _CreationMode == enCreationMode.RetakeTestSchedule;
            float retakeFees = _CreationMode == enCreationMode.RetakeTestSchedule
                ? cls_ApplicationType_BAL.Find((int)cls_Application_BAL.enApplicationType.RetakeTest).Fees
                : 0f;
            lblRetakeAppFees.Text = retakeFees.ToString("0.00");

            lblLocalAppID.Text = _LocalApp.LocalDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = _LocalApp.LicenseClassInfo.ClassName;
            lblFullName.Text = _LocalApp.PersonFullName;
            lblTrial.Text = _LocalApp.TotalTrialsPerTest(_TestTypeID).ToString();

            if (_Mode == enMode.AddNew)
            {
                float testFees = cls_TestType_BAL.Find(_TestTypeID).Fees;
                lblFees.Text = testFees.ToString("0.00");
                dtpTestDate.MinDate = DateTime.Now;
                dtpTestDate.Value = DateTime.Now;
                _Appointment = new cls_TestAppointment_BAL();
            }
            else
            {
                _Appointment = cls_TestAppointment_BAL.Find(_AppointmentID);
                if (_Appointment == null)
                {
                    btnSave.Enabled = false;
                    return;
                }
                lblFees.Text = _Appointment.PaidFees.ToString("0.00");
                dtpTestDate.Value = _Appointment.AppointmentDate;
                if (_Appointment.IsLocked)
                {
                    dtpTestDate.Enabled = false;
                    btnSave.Enabled = false;
                }
            }

            float total = Convert.ToSingle(lblFees.Text) + retakeFees;
            lblTotalFees.Text = total.ToString("0.00");
        }

        private bool _HandleRetakeApplication()
        {
            if (_Mode == enMode.AddNew && _CreationMode == enCreationMode.RetakeTestSchedule)
            {
                cls_Application_BAL app = new cls_Application_BAL();
                app.ApplicantPersonID = _LocalApp.ApplicantPersonID;
                app.ApplicationDate = DateTime.Now;
                app.ApplicationTypeID = (int)cls_Application_BAL.enApplicationType.RetakeTest;
                app.ApplicationStatus = cls_Application_BAL.enApplicationStatus.Completed;
                app.LastStatusDate = DateTime.Now;
                app.PaidFees = cls_ApplicationType_BAL.Find((int)cls_Application_BAL.enApplicationType.RetakeTest).Fees;
                app.CreatedByUserID = cls_Global.CurrentUser.UserID;

                if (!app.Save())
                {
                    _Appointment.RetakeTestApplicationID = -1;
                    return false;
                }
                _Appointment.RetakeTestApplicationID = app.ApplicationID;
                lblRetakeTestAppID.Text = app.ApplicationID.ToString();
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeApplication()) return;

            _Appointment.TestTypeID = _TestTypeID;
            _Appointment.LocalDrivingLicenseApplicationID = _LocalApp.LocalDrivingLicenseApplicationID;
            _Appointment.AppointmentDate = dtpTestDate.Value;
            _Appointment.PaidFees = Convert.ToSingle(lblFees.Text);
            _Appointment.CreatedByUserID = cls_Global.CurrentUser.UserID;

            if (_Appointment.Save())
            {
                _Mode = enMode.Update;
                MessageBox.Show("Appointment saved successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to save appointment.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
