using System;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_Application_BAL
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enum enApplicationType
        {
            NewDrivingLicense = 1,
            RenewDrivingLicense = 2,
            ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4,
            ReleaseDetainedDrivingLicsense = 5,
            NewInternationalLicense = 6,
            RetakeTest = 7
        }

        public enum enApplicationStatus { New = 1, Cancelled = 2, Completed = 3 }

        public enMode Mode = enMode.AddNew;

        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public enApplicationStatus ApplicationStatus { get; set; }
        public DateTime LastStatusDate { get; set; }
        public float PaidFees { get; set; }
        public int CreatedByUserID { get; set; }

        public cls_Person_BAL PersonInfo { get; set; }
        public cls_ApplicationType_BAL ApplicationTypeInfo { get; set; }
        public cls_User_BAL CreatedByUserInfo { get; set; }

        public string ApplicantFullName => PersonInfo != null ? PersonInfo.FullName : string.Empty;

        public string StatusText
        {
            get
            {
                switch (ApplicationStatus)
                {
                    case enApplicationStatus.New: return "New";
                    case enApplicationStatus.Cancelled: return "Cancelled";
                    case enApplicationStatus.Completed: return "Completed";
                    default: return "Unknown";
                }
            }
        }

        public cls_Application_BAL()
        {
            ApplicationID = -1;
            ApplicantPersonID = -1;
            ApplicationDate = DateTime.Now;
            ApplicationTypeID = -1;
            ApplicationStatus = enApplicationStatus.New;
            LastStatusDate = DateTime.Now;
            PaidFees = 0f;
            CreatedByUserID = -1;
            Mode = enMode.AddNew;
        }

        protected cls_Application_BAL(int applicationID, int applicantPersonID, DateTime applicationDate,
            int applicationTypeID, enApplicationStatus applicationStatus, DateTime lastStatusDate,
            float paidFees, int createdByUserID)
        {
            ApplicationID = applicationID;
            ApplicantPersonID = applicantPersonID;
            ApplicationDate = applicationDate;
            ApplicationTypeID = applicationTypeID;
            ApplicationStatus = applicationStatus;
            LastStatusDate = lastStatusDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;

            PersonInfo = cls_Person_BAL.Find(applicantPersonID);
            ApplicationTypeInfo = cls_ApplicationType_BAL.Find(applicationTypeID);
            CreatedByUserInfo = cls_User_BAL.FindByUserID(createdByUserID);
            Mode = enMode.Update;
        }

        public static cls_Application_BAL FindBaseApplication(int ApplicationID)
        {
            int applicantPersonID = -1, applicationTypeID = -1, createdByUserID = -1;
            DateTime applicationDate = DateTime.Now, lastStatusDate = DateTime.Now;
            byte applicationStatus = 1;
            float paidFees = 0f;

            if (cls_Application_DAL.GetApplicationInfoByID(ApplicationID, ref applicantPersonID,
                ref applicationDate, ref applicationTypeID, ref applicationStatus,
                ref lastStatusDate, ref paidFees, ref createdByUserID))
            {
                return new cls_Application_BAL(ApplicationID, applicantPersonID, applicationDate,
                    applicationTypeID, (enApplicationStatus)applicationStatus, lastStatusDate,
                    paidFees, createdByUserID);
            }

            return null;
        }

        private bool _AddNew()
        {
            ApplicationID = cls_Application_DAL.AddNewApplication(ApplicantPersonID, ApplicationDate,
                ApplicationTypeID, (byte)ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            return ApplicationID != -1;
        }

        private bool _Update()
        {
            return cls_Application_DAL.UpdateApplication(ApplicationID, ApplicantPersonID, ApplicationDate,
                ApplicationTypeID, (byte)ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        PersonInfo = cls_Person_BAL.Find(ApplicantPersonID);
                        ApplicationTypeInfo = cls_ApplicationType_BAL.Find(ApplicationTypeID);
                        CreatedByUserInfo = cls_User_BAL.FindByUserID(CreatedByUserID);
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _Update();
            }
            return false;
        }

        public bool Cancel()
        {
            if (cls_Application_DAL.UpdateStatus(ApplicationID, (short)enApplicationStatus.Cancelled))
            {
                ApplicationStatus = enApplicationStatus.Cancelled;
                LastStatusDate = DateTime.Now;
                return true;
            }
            return false;
        }

        public bool SetComplete()
        {
            if (cls_Application_DAL.UpdateStatus(ApplicationID, (short)enApplicationStatus.Completed))
            {
                ApplicationStatus = enApplicationStatus.Completed;
                LastStatusDate = DateTime.Now;
                return true;
            }
            return false;
        }

        public bool Delete()
        {
            return cls_Application_DAL.DeleteApplication(ApplicationID);
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, enApplicationType ApplicationTypeID, int LicenseClassID)
        {
            return cls_Application_DAL.GetActiveApplicationIDForLicenseClass(PersonID, (int)ApplicationTypeID, LicenseClassID);
        }
    }
}
