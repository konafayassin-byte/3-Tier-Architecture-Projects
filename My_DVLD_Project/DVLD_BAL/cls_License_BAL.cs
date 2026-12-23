using System;
using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_License_BAL
    {
        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 }

        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClass { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public float PaidFees { get; set; }
        public bool IsActive { get; set; }
        public enIssueReason IssueReason { get; set; }
        public int CreatedByUserID { get; set; }

        public cls_Driver_BAL DriverInfo { get; set; }
        public cls_LicenseClass_BAL LicenseClassInfo { get; set; }
        public cls_DetainedLicense_BAL DetainedInfo { get; set; }

        public bool IsDetained => cls_DetainedLicense_BAL.IsLicenseDetained(LicenseID);
        public bool IsLicenseExpired() => ExpirationDate < DateTime.Now;

        public string IssueReasonText
        {
            get
            {
                switch (IssueReason)
                {
                    case enIssueReason.FirstTime: return "First Time";
                    case enIssueReason.Renew: return "Renew";
                    case enIssueReason.DamagedReplacement: return "Replacement for Damaged";
                    case enIssueReason.LostReplacement: return "Replacement for Lost";
                    default: return "Unknown";
                }
            }
        }

        public cls_License_BAL()
        {
            LicenseID = -1;
            ApplicationID = -1;
            DriverID = -1;
            LicenseClass = -1;
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now;
            Notes = string.Empty;
            PaidFees = 0f;
            IsActive = true;
            IssueReason = enIssueReason.FirstTime;
            CreatedByUserID = -1;
        }

        private cls_License_BAL(int licenseID, int applicationID, int driverID, int licenseClass,
            DateTime issueDate, DateTime expirationDate, string notes, float paidFees,
            bool isActive, enIssueReason issueReason, int createdByUserID)
        {
            LicenseID = licenseID;
            ApplicationID = applicationID;
            DriverID = driverID;
            LicenseClass = licenseClass;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            IsActive = isActive;
            IssueReason = issueReason;
            CreatedByUserID = createdByUserID;

            DriverInfo = cls_Driver_BAL.FindByDriverID(driverID);
            LicenseClassInfo = cls_LicenseClass_BAL.Find(licenseClass);
            DetainedInfo = cls_DetainedLicense_BAL.FindByLicenseID(licenseID);
        }

        public static cls_License_BAL Find(int LicenseID)
        {
            int appID = -1, driverID = -1, licenseClass = -1, createdByUserID = -1;
            DateTime issueDate = DateTime.Now, expirationDate = DateTime.Now;
            string notes = string.Empty;
            float paidFees = 0f;
            bool isActive = false;
            byte issueReason = 1;

            if (cls_License_DAL.GetLicenseInfoByID(LicenseID, ref appID, ref driverID, ref licenseClass,
                ref issueDate, ref expirationDate, ref notes, ref paidFees, ref isActive,
                ref issueReason, ref createdByUserID))
            {
                return new cls_License_BAL(LicenseID, appID, driverID, licenseClass, issueDate,
                    expirationDate, notes, paidFees, isActive, (enIssueReason)issueReason, createdByUserID);
            }

            return null;
        }

        public bool Save()
        {
            LicenseID = cls_License_DAL.AddNewLicense(ApplicationID, DriverID, LicenseClass,
                IssueDate, ExpirationDate, Notes, PaidFees, IsActive, (byte)IssueReason, CreatedByUserID);

            if (LicenseID != -1)
            {
                DriverInfo = cls_Driver_BAL.FindByDriverID(DriverID);
                LicenseClassInfo = cls_LicenseClass_BAL.Find(LicenseClass);
                return true;
            }
            return false;
        }

        public bool DeactivateCurrentLicense()
        {
            if (cls_License_DAL.DeactivateLicense(LicenseID))
            {
                IsActive = false;
                return true;
            }
            return false;
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            return cls_License_DAL.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);
        }

        public static DataTable GetDriverLicenses(int DriverID)
        {
            return cls_License_DAL.GetDriverLicenses(DriverID);
        }

        public cls_License_BAL RenewLicense(string Notes, int CreatedByUserID)
        {
            cls_Application_BAL app = new cls_Application_BAL();
            app.ApplicantPersonID = DriverInfo.PersonID;
            app.ApplicationDate = DateTime.Now;
            app.ApplicationTypeID = (int)cls_Application_BAL.enApplicationType.RenewDrivingLicense;
            app.ApplicationStatus = cls_Application_BAL.enApplicationStatus.Completed;
            app.LastStatusDate = DateTime.Now;
            app.PaidFees = cls_ApplicationType_BAL.Find(app.ApplicationTypeID).Fees;
            app.CreatedByUserID = CreatedByUserID;

            if (!app.Save())
                return null;

            cls_License_BAL newLicense = new cls_License_BAL();
            newLicense.ApplicationID = app.ApplicationID;
            newLicense.DriverID = DriverID;
            newLicense.LicenseClass = LicenseClass;
            newLicense.IssueDate = DateTime.Now;
            newLicense.ExpirationDate = DateTime.Now.AddYears(LicenseClassInfo.DefaultValidityLength);
            newLicense.Notes = Notes;
            newLicense.PaidFees = LicenseClassInfo.ClassFees;
            newLicense.IsActive = true;
            newLicense.IssueReason = enIssueReason.Renew;
            newLicense.CreatedByUserID = CreatedByUserID;

            if (!newLicense.Save())
                return null;

            DeactivateCurrentLicense();
            return newLicense;
        }

        public cls_License_BAL Replace(enIssueReason IssueReason, int CreatedByUserID)
        {
            cls_Application_BAL app = new cls_Application_BAL();
            app.ApplicantPersonID = DriverInfo.PersonID;
            app.ApplicationDate = DateTime.Now;
            app.ApplicationTypeID = IssueReason == enIssueReason.DamagedReplacement
                ? (int)cls_Application_BAL.enApplicationType.ReplaceDamagedDrivingLicense
                : (int)cls_Application_BAL.enApplicationType.ReplaceLostDrivingLicense;
            app.ApplicationStatus = cls_Application_BAL.enApplicationStatus.Completed;
            app.LastStatusDate = DateTime.Now;
            app.PaidFees = cls_ApplicationType_BAL.Find(app.ApplicationTypeID).Fees;
            app.CreatedByUserID = CreatedByUserID;

            if (!app.Save())
                return null;

            cls_License_BAL newLicense = new cls_License_BAL();
            newLicense.ApplicationID = app.ApplicationID;
            newLicense.DriverID = DriverID;
            newLicense.LicenseClass = LicenseClass;
            newLicense.IssueDate = DateTime.Now;
            newLicense.ExpirationDate = ExpirationDate;
            newLicense.Notes = Notes;
            newLicense.PaidFees = 0f;
            newLicense.IsActive = true;
            newLicense.IssueReason = IssueReason;
            newLicense.CreatedByUserID = CreatedByUserID;

            if (!newLicense.Save())
                return null;

            DeactivateCurrentLicense();
            return newLicense;
        }

        public int Detain(float FineFees, int CreatedByUserID)
        {
            cls_DetainedLicense_BAL detained = new cls_DetainedLicense_BAL();
            detained.LicenseID = LicenseID;
            detained.DetainDate = DateTime.Now;
            detained.FineFees = FineFees;
            detained.CreatedByUserID = CreatedByUserID;

            if (!detained.Save())
                return -1;

            DetainedInfo = detained;
            return detained.DetainID;
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int ApplicationID)
        {
            cls_Application_BAL app = new cls_Application_BAL();
            app.ApplicantPersonID = DriverInfo.PersonID;
            app.ApplicationDate = DateTime.Now;
            app.ApplicationTypeID = (int)cls_Application_BAL.enApplicationType.ReleaseDetainedDrivingLicsense;
            app.ApplicationStatus = cls_Application_BAL.enApplicationStatus.Completed;
            app.LastStatusDate = DateTime.Now;
            app.PaidFees = cls_ApplicationType_BAL.Find(app.ApplicationTypeID).Fees;
            app.CreatedByUserID = ReleasedByUserID;

            if (!app.Save())
            {
                ApplicationID = -1;
                return false;
            }

            ApplicationID = app.ApplicationID;
            return DetainedInfo != null && DetainedInfo.ReleaseDetainedLicense(ReleasedByUserID, app.ApplicationID);
        }
    }
}
