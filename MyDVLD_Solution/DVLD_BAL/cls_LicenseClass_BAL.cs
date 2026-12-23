using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_LicenseClass_BAL
    {
        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public byte MinimumAllowedAge { get; set; }
        public byte DefaultValidityLength { get; set; }
        public float ClassFees { get; set; }

        private cls_LicenseClass_BAL(int licenseClassID, string className, string classDescription,
            byte minimumAllowedAge, byte defaultValidityLength, float classFees)
        {
            LicenseClassID = licenseClassID;
            ClassName = className;
            ClassDescription = classDescription;
            MinimumAllowedAge = minimumAllowedAge;
            DefaultValidityLength = defaultValidityLength;
            ClassFees = classFees;
        }

        public static cls_LicenseClass_BAL Find(int LicenseClassID)
        {
            string name = "", desc = "";
            byte minAge = 18, validity = 10;
            float fees = 0f;

            if (cls_LicenseClass_DAL.GetLicenseClassInfoByID(LicenseClassID, ref name, ref desc,
                ref minAge, ref validity, ref fees))
            {
                return new cls_LicenseClass_BAL(LicenseClassID, name, desc, minAge, validity, fees);
            }

            return null;
        }

        public static cls_LicenseClass_BAL Find(string ClassName)
        {
            int id = -1;
            string desc = "";
            byte minAge = 18, validity = 10;
            float fees = 0f;

            if (cls_LicenseClass_DAL.GetLicenseClassInfoByClassName(ClassName, ref id, ref desc,
                ref minAge, ref validity, ref fees))
            {
                return new cls_LicenseClass_BAL(id, ClassName, desc, minAge, validity, fees);
            }

            return null;
        }

        public static DataTable GetAllLicenseClasses()
        {
            return cls_LicenseClass_DAL.GetAllLicenseClasses();
        }
    }
}
