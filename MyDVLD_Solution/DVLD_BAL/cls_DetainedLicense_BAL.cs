using System;
using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_DetainedLicense_BAL
    {
        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public float FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsReleased { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public int ReleaseApplicationID { get; set; }

        public cls_User_BAL CreatedByUserInfo { get; set; }
        public cls_User_BAL ReleasedByUserInfo { get; set; }

        public cls_DetainedLicense_BAL()
        {
            DetainID = -1;
            LicenseID = -1;
            DetainDate = DateTime.Now;
            FineFees = 0f;
            CreatedByUserID = -1;
            IsReleased = false;
            ReleaseDate = DateTime.MaxValue;
            ReleasedByUserID = -1;
            ReleaseApplicationID = -1;
        }

        private cls_DetainedLicense_BAL(int detainID, int licenseID, DateTime detainDate,
            float fineFees, int createdByUserID, bool isReleased, DateTime releaseDate,
            int releasedByUserID, int releaseApplicationID)
        {
            DetainID = detainID;
            LicenseID = licenseID;
            DetainDate = detainDate;
            FineFees = fineFees;
            CreatedByUserID = createdByUserID;
            IsReleased = isReleased;
            ReleaseDate = releaseDate;
            ReleasedByUserID = releasedByUserID;
            ReleaseApplicationID = releaseApplicationID;

            CreatedByUserInfo = cls_User_BAL.FindByUserID(createdByUserID);
            if (releasedByUserID != -1)
                ReleasedByUserInfo = cls_User_BAL.FindByUserID(releasedByUserID);
        }

        public static cls_DetainedLicense_BAL FindByLicenseID(int LicenseID)
        {
            int detainID = -1, createdByUserID = -1, releasedByUserID = -1, releaseAppID = -1;
            DateTime detainDate = DateTime.Now, releaseDate = DateTime.MaxValue;
            float fineFees = 0f;
            bool isReleased = false;

            if (cls_DetainedLicense_DAL.GetDetainedLicenseInfoByLicenseID(LicenseID, ref detainID,
                ref detainDate, ref fineFees, ref createdByUserID, ref isReleased,
                ref releaseDate, ref releasedByUserID, ref releaseAppID))
            {
                return new cls_DetainedLicense_BAL(detainID, LicenseID, detainDate, fineFees,
                    createdByUserID, isReleased, releaseDate, releasedByUserID, releaseAppID);
            }

            return null;
        }

        public bool Save()
        {
            DetainID = cls_DetainedLicense_DAL.AddNewDetainedLicense(LicenseID, DetainDate, FineFees, CreatedByUserID);
            return DetainID != -1;
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, int ReleaseApplicationID)
        {
            if (cls_DetainedLicense_DAL.ReleaseDetainedLicense(DetainID, ReleasedByUserID, ReleaseApplicationID))
            {
                IsReleased = true;
                ReleaseDate = DateTime.Now;
                this.ReleasedByUserID = ReleasedByUserID;
                this.ReleaseApplicationID = ReleaseApplicationID;
                return true;
            }
            return false;
        }

        public static bool IsLicenseDetained(int LicenseID)
        {
            return cls_DetainedLicense_DAL.IsLicenseDetained(LicenseID);
        }

        public static DataTable GetAllDetainedLicenses()
        {
            return cls_DetainedLicense_DAL.GetAllDetainedLicenses();
        }
    }
}
