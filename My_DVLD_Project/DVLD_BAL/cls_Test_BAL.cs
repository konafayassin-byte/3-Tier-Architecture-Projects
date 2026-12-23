using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_Test_BAL
    {
        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }

        public cls_TestAppointment_BAL TestAppointmentInfo { get; set; }

        public cls_Test_BAL()
        {
            TestID = -1;
            TestAppointmentID = -1;
            TestResult = false;
            Notes = string.Empty;
            CreatedByUserID = -1;
        }

        private cls_Test_BAL(int testID, int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            TestID = testID;
            TestAppointmentID = testAppointmentID;
            TestResult = testResult;
            Notes = notes;
            CreatedByUserID = createdByUserID;
            TestAppointmentInfo = cls_TestAppointment_BAL.Find(testAppointmentID);
        }

        public static cls_Test_BAL Find(int TestID)
        {
            int appointmentID = -1, createdByUserID = -1;
            bool result = false;
            string notes = string.Empty;

            if (cls_Test_DAL.GetTestInfoByID(TestID, ref appointmentID, ref result, ref notes, ref createdByUserID))
                return new cls_Test_BAL(TestID, appointmentID, result, notes, createdByUserID);

            return null;
        }

        public static cls_Test_BAL FindLastTestByPersonAndTestTypeAndLicenseClass(int PersonID,
            int LicenseClassID, cls_TestType_BAL.enTestType TestTypeID)
        {
            int testID = -1, appointmentID = -1, createdByUserID = -1;
            bool result = false;
            string notes = string.Empty;

            if (cls_Test_DAL.GetLastTestByPersonAndTestTypeAndLicenseClass(PersonID, LicenseClassID,
                (int)TestTypeID, ref testID, ref appointmentID, ref result, ref notes, ref createdByUserID))
            {
                return new cls_Test_BAL(testID, appointmentID, result, notes, createdByUserID);
            }

            return null;
        }

        public bool Save()
        {
            TestID = cls_Test_DAL.AddNewTest(TestAppointmentID, TestResult, Notes, CreatedByUserID);
            return TestID != -1;
        }

        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            return cls_Test_DAL.GetPassedTestCount(LocalDrivingLicenseApplicationID);
        }
    }
}
