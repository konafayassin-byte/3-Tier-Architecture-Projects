using System;
using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_LocalDrivingLicenseApplication_BAL : cls_Application_BAL
    {
        public new enum enMode { AddNew = 0, Update = 1 }
        public new enMode Mode = enMode.AddNew;

        public int LocalDrivingLicenseApplicationID { get; set; }
        public int LicenseClassID { get; set; }
        public cls_LicenseClass_BAL LicenseClassInfo { get; set; }

        public string PersonFullName => base.ApplicantFullName;

        public cls_LocalDrivingLicenseApplication_BAL()
        {
            LocalDrivingLicenseApplicationID = -1;
            LicenseClassID = -1;
            Mode = enMode.AddNew;
        }

        private cls_LocalDrivingLicenseApplication_BAL(int localDrivingLicenseApplicationID, int applicationID,
            int applicantPersonID, DateTime applicationDate, int applicationTypeID,
            enApplicationStatus applicationStatus, DateTime lastStatusDate, float paidFees,
            int createdByUserID, int licenseClassID)
            : base(applicationID, applicantPersonID, applicationDate, applicationTypeID,
                  applicationStatus, lastStatusDate, paidFees, createdByUserID)
        {
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            LicenseClassID = licenseClassID;
            LicenseClassInfo = cls_LicenseClass_BAL.Find(licenseClassID);
            Mode = enMode.Update;
        }

        public static cls_LocalDrivingLicenseApplication_BAL FindByLocalDrivingAppLicenseID(int LocalDrivingLicenseApplicationID)
        {
            int applicationID = -1, licenseClassID = -1;

            if (!cls_LocalDrivingLicenseApplication_DAL.GetLocalDrivingLicenseApplicationInfoByID(
                LocalDrivingLicenseApplicationID, ref applicationID, ref licenseClassID))
            {
                return null;
            }

            cls_Application_BAL baseApp = cls_Application_BAL.FindBaseApplication(applicationID);
            if (baseApp == null)
                return null;

            return new cls_LocalDrivingLicenseApplication_BAL(LocalDrivingLicenseApplicationID, baseApp.ApplicationID,
                baseApp.ApplicantPersonID, baseApp.ApplicationDate, baseApp.ApplicationTypeID,
                baseApp.ApplicationStatus, baseApp.LastStatusDate, baseApp.PaidFees,
                baseApp.CreatedByUserID, licenseClassID);
        }

        public static cls_LocalDrivingLicenseApplication_BAL FindByApplicationID(int ApplicationID)
        {
            int localAppID = -1, licenseClassID = -1;

            if (!cls_LocalDrivingLicenseApplication_DAL.GetLocalDrivingLicenseApplicationInfoByApplicationID(
                ApplicationID, ref localAppID, ref licenseClassID))
            {
                return null;
            }

            cls_Application_BAL baseApp = cls_Application_BAL.FindBaseApplication(ApplicationID);
            if (baseApp == null)
                return null;

            return new cls_LocalDrivingLicenseApplication_BAL(localAppID, baseApp.ApplicationID,
                baseApp.ApplicantPersonID, baseApp.ApplicationDate, baseApp.ApplicationTypeID,
                baseApp.ApplicationStatus, baseApp.LastStatusDate, baseApp.PaidFees,
                baseApp.CreatedByUserID, licenseClassID);
        }

        private bool _AddNew()
        {
            LocalDrivingLicenseApplicationID = cls_LocalDrivingLicenseApplication_DAL
                .AddNewLocalDrivingLicenseApplication(ApplicationID, LicenseClassID);
            return LocalDrivingLicenseApplicationID != -1;
        }

        private bool _Update()
        {
            return cls_LocalDrivingLicenseApplication_DAL.UpdateLocalDrivingLicenseApplication(
                LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID);
        }

        public new bool Save()
        {
            base.Mode = (cls_Application_BAL.enMode)Mode;
            if (!base.Save())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        LicenseClassInfo = cls_LicenseClass_BAL.Find(LicenseClassID);
                        return true;
                    }
                    return false;

                case enMode.Update:
                    bool updated = _Update();
                    if (updated)
                        LicenseClassInfo = cls_LicenseClass_BAL.Find(LicenseClassID);
                    return updated;
            }

            return false;
        }

        public new bool Delete()
        {
            if (!cls_LocalDrivingLicenseApplication_DAL.DeleteLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID))
                return false;

            return base.Delete();
        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            return cls_LocalDrivingLicenseApplication_DAL.GetAllLocalDrivingLicenseApplications();
        }

        public static DataTable GetAllFullLocalDrivingLicenseApplications()
        {
            return cls_LocalDrivingLicenseApplication_DAL.GetAllFullLocalDrivingLicenseApplications();
        }

        public bool DoesPassTestType(cls_TestType_BAL.enTestType TestTypeID)
        {
            return cls_LocalDrivingLicenseApplication_DAL.DoesPassTestType(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public bool DoesAttendTestType(cls_TestType_BAL.enTestType TestTypeID)
        {
            return cls_LocalDrivingLicenseApplication_DAL.DoesAttendTestType(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public byte TotalTrialsPerTest(cls_TestType_BAL.enTestType TestTypeID)
        {
            return cls_LocalDrivingLicenseApplication_DAL.TotalTrialsPerTest(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public bool IsThereAnActiveScheduledTest(cls_TestType_BAL.enTestType TestTypeID)
        {
            return cls_LocalDrivingLicenseApplication_DAL.IsThereAnActiveScheduledTest(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public byte GetPassedTestCount()
        {
            return cls_Test_BAL.GetPassedTestCount(LocalDrivingLicenseApplicationID);
        }

        public bool PassedAllTests()
        {
            return GetPassedTestCount() == 3;
        }

        public cls_Test_BAL GetLastTestPerTestType(cls_TestType_BAL.enTestType TestTypeID)
        {
            return cls_Test_BAL.FindLastTestByPersonAndTestTypeAndLicenseClass(
                ApplicantPersonID, LicenseClassID, TestTypeID);
        }

        public int GetActiveLicenseID()
        {
            return cls_License_BAL.GetActiveLicenseIDByPersonID(ApplicantPersonID, LicenseClassID);
        }

        public bool IsLicenseIssued()
        {
            return GetActiveLicenseID() != -1;
        }

        public int IssueLicenseForTheFirstTime(string Notes, int CreatedByUserID)
        {
            cls_Driver_BAL driver = cls_Driver_BAL.FindByPersonID(ApplicantPersonID);
            if (driver == null)
            {
                driver = new cls_Driver_BAL();
                driver.PersonID = ApplicantPersonID;
                driver.CreatedByUserID = CreatedByUserID;
                if (!driver.Save())
                    return -1;
            }

            cls_License_BAL license = new cls_License_BAL();
            license.ApplicationID = ApplicationID;
            license.DriverID = driver.DriverID;
            license.LicenseClass = LicenseClassID;
            license.IssueDate = DateTime.Now;
            license.ExpirationDate = DateTime.Now.AddYears(LicenseClassInfo.DefaultValidityLength);
            license.Notes = Notes;
            license.PaidFees = LicenseClassInfo.ClassFees;
            license.IsActive = true;
            license.IssueReason = cls_License_BAL.enIssueReason.FirstTime;
            license.CreatedByUserID = CreatedByUserID;

            if (license.Save())
            {
                SetComplete();
                return license.LicenseID;
            }

            return -1;
        }
    }
}
