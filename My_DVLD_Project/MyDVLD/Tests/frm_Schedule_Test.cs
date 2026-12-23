using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Schedule_Test : Form
    {
        private readonly int _LocalAppID;
        private readonly cls_TestType_BAL.enTestType _TestType;
        private readonly int _AppointmentID;

        public frm_Schedule_Test(int LocalDrivingLicenseApplicationID,
            cls_TestType_BAL.enTestType TestType, int AppointmentID = -1)
        {
            InitializeComponent();
            _LocalAppID = LocalDrivingLicenseApplicationID;
            _TestType = TestType;
            _AppointmentID = AppointmentID;
        }

        private void frm_Schedule_Test_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            ctrlScheduleTest1.TestTypeID = _TestType;
            ctrlScheduleTest1.LoadInfo(_LocalAppID, _AppointmentID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
