using System;
using System.Data;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_List_Test_Appointments : Form
    {
        private DataTable _dtAppointments;
        private readonly int _LocalAppID;
        private readonly cls_TestType_BAL.enTestType _TestType;

        public frm_List_Test_Appointments(int LocalDrivingLicenseApplicationID, cls_TestType_BAL.enTestType TestType)
        {
            InitializeComponent();
            _LocalAppID = LocalDrivingLicenseApplicationID;
            _TestType = TestType;
        }

        private void frm_List_Test_Appointments_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            cls_Theme_Helper.ApplyContextMenuTheme(cmsAppointments);

            lblTitle.Text = $"{_TestType} Appointments";
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LocalAppID);
            _Refresh_List();
        }

        private void _Refresh_List()
        {
            _dtAppointments = cls_TestAppointment_BAL.GetApplicationTestAppointmentsPerTestType(_LocalAppID, _TestType);
            dgvAppointments.DataSource = _dtAppointments;
            lblRecordsCount.Text = $"Records: {dgvAppointments.Rows.Count}";
        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            cls_LocalDrivingLicenseApplication_BAL localApp =
                cls_LocalDrivingLicenseApplication_BAL.FindByLocalDrivingAppLicenseID(_LocalAppID);

            if (localApp.IsThereAnActiveScheduledTest(_TestType))
            {
                MessageBox.Show("An active unlocked appointment already exists for this test.",
                    "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cls_Test_BAL lastTest = localApp.GetLastTestPerTestType(_TestType);
            if (lastTest != null && lastTest.TestResult)
            {
                MessageBox.Show("Applicant has already passed this test.",
                    "Already Passed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frm_Schedule_Test frm = new frm_Schedule_Test(_LocalAppID, _TestType);
            frm.ShowDialog();
            _Refresh_List();
        }

        private void miEdit_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null) return;
            int appointmentID = (int)dgvAppointments.CurrentRow.Cells["TestAppointmentID"].Value;
            frm_Schedule_Test frm = new frm_Schedule_Test(_LocalAppID, _TestType, appointmentID);
            frm.ShowDialog();
            _Refresh_List();
        }

        private void miTakeTest_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null) return;
            int appointmentID = (int)dgvAppointments.CurrentRow.Cells["TestAppointmentID"].Value;
            frm_Take_Test frm = new frm_Take_Test(appointmentID, _TestType);
            frm.ShowDialog();
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LocalAppID);
            _Refresh_List();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
