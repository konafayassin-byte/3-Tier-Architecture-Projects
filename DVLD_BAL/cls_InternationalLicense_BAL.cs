using System;
using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_InternationalLicense_BAL : cls_Application_BAL
    {
        public int InternationalLicenseID { get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }

        public cls_Driver_BAL DriverInfo { get; set; }

        public cls_InternationalLicense_BAL()
        {
            ApplicationTypeID = (int)enApplicationType.NewInternationalLicense;
            InternationalLicenseID = -1;
            DriverID = -1;
            IssuedUsingLocalLicenseID = -1;
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now.AddYears(1);
            IsActive = true;
        }

        private cls_InternationalLicense_BAL(int applicationID, int applicantPersonID,
            DateTime applicationDate, enApplicationStatus applicationStatus, DateTime lastStatusDate,
            float paidFees, int createdByUserID, int internationalLicenseID, int driverID,
            int issuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate, bool isActive)
            : base(applicationID, applicantPersonID, applicationDate,
                  (int)enApplicationType.NewInternationalLicense, applicationStatus,
                  lastStatusDate, paidFees, createdByUserID)
        {
            InternationalLicenseID = internationalLicenseID;
            DriverID = driverID;
            IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            IsActive = isActive;
            DriverInfo = cls_Driver_BAL.FindByDriverID(driverID);
        }

        public static cls_InternationalLicense_BAL Find(int InternationalLicenseID)
        {
            int appID = -1, driverID = -1, localLicenseID = -1, createdByUserID = -1;
            DateTime issueDate = DateTime.Now, expirationDate = DateTime.Now;
            bool isActive = false;

            if (!cls_InternationalLicense_DAL.GetInternationalLicenseInfoByID(InternationalLicenseID,
                ref appID, ref driverID, ref localLicenseID, ref issueDate, ref expirationDate,
                ref isActive, ref createdByUserID))
            {
                return null;
            }

            cls_Application_BAL baseApp = FindBaseApplication(appID);
            if (baseApp == null)
                return null;

            return new cls_InternationalLicense_BAL(baseApp.ApplicationID, baseApp.ApplicantPersonID,
                baseApp.ApplicationDate, baseApp.ApplicationStatus, baseApp.LastStatusDate,
                baseApp.PaidFees, baseApp.CreatedByUserID, InternationalLicenseID, driverID,
                localLicenseID, issueDate, expirationDate, isActive);
        }

        public new bool Save()
        {
            base.Mode = enMode.AddNew;
            if (!base.Save())
                return false;

            InternationalLicenseID = cls_InternationalLicense_DAL.AddNewInternationalLicense(
                ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate,
                IsActive, CreatedByUserID);

            return InternationalLicenseID != -1;
        }

        public static DataTable GetAllInternationalLicenses()
        {
            return cls_InternationalLicense_DAL.GetAllInternationalLicenses();
        }

        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            return cls_InternationalLicense_DAL.GetDriverInternationalLicenses(DriverID);
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return cls_InternationalLicense_DAL.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }
    }
}
