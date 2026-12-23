using System;
using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_Driver_BAL
    {
        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }

        public cls_Person_BAL PersonInfo { get; set; }

        public cls_Driver_BAL()
        {
            DriverID = -1;
            PersonID = -1;
            CreatedByUserID = -1;
            CreatedDate = DateTime.Now;
        }

        private cls_Driver_BAL(int driverID, int personID, int createdByUserID, DateTime createdDate)
        {
            DriverID = driverID;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            CreatedDate = createdDate;
            PersonInfo = cls_Person_BAL.Find(personID);
        }

        public static cls_Driver_BAL FindByDriverID(int DriverID)
        {
            int personID = -1, createdByUserID = -1;
            DateTime createdDate = DateTime.Now;

            if (cls_Driver_DAL.GetDriverInfoByDriverID(DriverID, ref personID, ref createdByUserID, ref createdDate))
                return new cls_Driver_BAL(DriverID, personID, createdByUserID, createdDate);

            return null;
        }

        public static cls_Driver_BAL FindByPersonID(int PersonID)
        {
            int driverID = -1, createdByUserID = -1;
            DateTime createdDate = DateTime.Now;

            if (cls_Driver_DAL.GetDriverInfoByPersonID(PersonID, ref driverID, ref createdByUserID, ref createdDate))
                return new cls_Driver_BAL(driverID, PersonID, createdByUserID, createdDate);

            return null;
        }

        public bool Save()
        {
            DriverID = cls_Driver_DAL.AddNewDriver(PersonID, CreatedByUserID);
            if (DriverID != -1)
            {
                PersonInfo = cls_Person_BAL.Find(PersonID);
                return true;
            }
            return false;
        }

        public static DataTable GetAllDrivers()
        {
            return cls_Driver_DAL.GetAllDrivers();
        }

        public static DataTable GetLicenses(int DriverID)
        {
            return cls_License_BAL.GetDriverLicenses(DriverID);
        }

        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return cls_InternationalLicense_BAL.GetDriverInternationalLicenses(DriverID);
        }
    }
}
