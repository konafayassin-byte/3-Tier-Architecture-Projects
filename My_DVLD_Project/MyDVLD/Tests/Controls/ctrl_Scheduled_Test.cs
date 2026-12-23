using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class ctrl_Scheduled_Test : UserControl
    {
        private cls_TestAppointment_BAL _Appointment;
        private int _TestID = -1;

        public int TestID => _TestID;
        public cls_TestType_BAL.enTestType TestTypeID { get; set; }

        public ctrl_Scheduled_Test()
        {
            InitializeComponent();
        }

        public void LoadInfo(int TestAppointmentID)
        {
            _Appointment = cls_TestAppointment_BAL.Find(TestAppointmentID);
            if (_Appointment == null) return;

            _TestID = _Appointment.TestID;
            var localApp = cls_LocalDrivingLicenseApplication_BAL.FindByLocalDrivingAppLicenseID(
                _Appointment.LocalDrivingLicenseApplicationID);

            lblLocalAppID.Text = localApp.LocalDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = localApp.LicenseClassInfo.ClassName;
            lblFullName.Text = localApp.PersonFullName;
            lblTrial.Text = localApp.TotalTrialsPerTest(TestTypeID).ToString();
            lblDate.Text = _Appointment.AppointmentDate.ToShortDateString();
            lblFees.Text = _Appointment.PaidFees.ToString("0.00");
            lblTestID.Text = _TestID == -1 ? "Not Taken Yet" : _TestID.ToString();
        }
    }
}
