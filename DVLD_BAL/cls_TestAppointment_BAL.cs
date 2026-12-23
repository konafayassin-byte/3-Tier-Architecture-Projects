using System;
using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_TestAppointment_BAL
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int TestAppointmentID { get; set; }
        public cls_TestType_BAL.enTestType TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public float PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }

        public cls_Application_BAL RetakeTestAppInfo { get; set; }
        public int TestID => cls_TestAppointment_DAL.GetTestID(TestAppointmentID);

        public cls_TestAppointment_BAL()
        {
            TestAppointmentID = -1;
            TestTypeID = cls_TestType_BAL.enTestType.VisionTest;
            LocalDrivingLicenseApplicationID = -1;
            AppointmentDate = DateTime.Now;
            PaidFees = 0f;
            CreatedByUserID = -1;
            IsLocked = false;
            RetakeTestApplicationID = -1;
            Mode = enMode.AddNew;
        }

        private cls_TestAppointment_BAL(int testAppointmentID, cls_TestType_BAL.enTestType testTypeID,
            int localAppID, DateTime appointmentDate, float paidFees, int createdByUserID,
            bool isLocked, int retakeTestApplicationID)
        {
            TestAppointmentID = testAppointmentID;
            TestTypeID = testTypeID;
            LocalDrivingLicenseApplicationID = localAppID;
            AppointmentDate = appointmentDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;
            IsLocked = isLocked;
            RetakeTestApplicationID = retakeTestApplicationID;
            RetakeTestAppInfo = retakeTestApplicationID != -1
                ? cls_Application_BAL.FindBaseApplication(retakeTestApplicationID)
                : null;
            Mode = enMode.Update;
        }

        public static cls_TestAppointment_BAL Find(int TestAppointmentID)
        {
            int testTypeID = 1, localAppID = -1, createdByUserID = -1, retakeAppID = -1;
            DateTime appointmentDate = DateTime.Now;
            float paidFees = 0f;
            bool isLocked = false;

            if (cls_TestAppointment_DAL.GetTestAppointmentInfoByID(TestAppointmentID, ref testTypeID,
                ref localAppID, ref appointmentDate, ref paidFees, ref createdByUserID,
                ref isLocked, ref retakeAppID))
            {
                return new cls_TestAppointment_BAL(TestAppointmentID,
                    (cls_TestType_BAL.enTestType)testTypeID, localAppID, appointmentDate,
                    paidFees, createdByUserID, isLocked, retakeAppID);
            }

            return null;
        }

        private bool _AddNew()
        {
            TestAppointmentID = cls_TestAppointment_DAL.AddNewTestAppointment((int)TestTypeID,
                LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID,
                IsLocked, RetakeTestApplicationID);
            return TestAppointmentID != -1;
        }

        private bool _Update()
        {
            return cls_TestAppointment_DAL.UpdateTestAppointment(TestAppointmentID, (int)TestTypeID,
                LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID,
                IsLocked, RetakeTestApplicationID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _Update();
            }
            return false;
        }

        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID,
            cls_TestType_BAL.enTestType TestTypeID)
        {
            return cls_TestAppointment_DAL.GetApplicationTestAppointmentsPerTestType(
                LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public static DataTable GetAllTestAppointments()
        {
            return cls_TestAppointment_DAL.GetAllTestAppointments();
        }
    }
}
