using System;
using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_Person_BAL
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public short Gendor { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }

        public cls_Country_BAL CountryInfo { get; set; }

        public string FullName
        {
            get
            {
                string third = string.IsNullOrWhiteSpace(ThirdName) ? "" : ThirdName + " ";
                return $"{FirstName} {SecondName} {third}{LastName}".Trim();
            }
        }

        public cls_Person_BAL()
        {
            PersonID = -1;
            NationalNo = string.Empty;
            FirstName = string.Empty;
            SecondName = string.Empty;
            ThirdName = string.Empty;
            LastName = string.Empty;
            DateOfBirth = DateTime.Now.AddYears(-18);
            Gendor = 0;
            Address = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            NationalityCountryID = -1;
            ImagePath = string.Empty;
            Mode = enMode.AddNew;
        }

        private cls_Person_BAL(int personID, string nationalNo, string firstName, string secondName,
            string thirdName, string lastName, DateTime dateOfBirth, short gendor,
            string address, string phone, string email, int nationalityCountryID, string imagePath)
        {
            PersonID = personID;
            NationalNo = nationalNo;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gendor = gendor;
            Address = address;
            Phone = phone;
            Email = email;
            NationalityCountryID = nationalityCountryID;
            ImagePath = imagePath;
            CountryInfo = cls_Country_BAL.Find(nationalityCountryID);
            Mode = enMode.Update;
        }

        public static cls_Person_BAL Find(int PersonID)
        {
            string nationalNo = "", firstName = "", secondName = "", thirdName = "", lastName = "";
            string address = "", phone = "", email = "", imagePath = "";
            DateTime dob = DateTime.Now;
            short gendor = 0;
            int countryID = -1;

            if (cls_Person_DAL.GetPersonInfoByID(PersonID, ref nationalNo, ref firstName, ref secondName,
                ref thirdName, ref lastName, ref dob, ref gendor, ref address, ref phone, ref email,
                ref countryID, ref imagePath))
            {
                return new cls_Person_BAL(PersonID, nationalNo, firstName, secondName, thirdName,
                    lastName, dob, gendor, address, phone, email, countryID, imagePath);
            }

            return null;
        }

        public static cls_Person_BAL Find(string NationalNo)
        {
            int personID = -1;
            string firstName = "", secondName = "", thirdName = "", lastName = "";
            string address = "", phone = "", email = "", imagePath = "";
            DateTime dob = DateTime.Now;
            short gendor = 0;
            int countryID = -1;

            if (cls_Person_DAL.GetPersonInfoByNationalNo(NationalNo, ref personID, ref firstName, ref secondName,
                ref thirdName, ref lastName, ref dob, ref gendor, ref address, ref phone, ref email,
                ref countryID, ref imagePath))
            {
                return new cls_Person_BAL(personID, NationalNo, firstName, secondName, thirdName,
                    lastName, dob, gendor, address, phone, email, countryID, imagePath);
            }

            return null;
        }

        private bool _AddNew()
        {
            PersonID = cls_Person_DAL.AddNewPerson(NationalNo, FirstName, SecondName, ThirdName, LastName,
                DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            return PersonID != -1;
        }

        private bool _Update()
        {
            return cls_Person_DAL.UpdatePerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        CountryInfo = cls_Country_BAL.Find(NationalityCountryID);
                        return true;
                    }
                    return false;

                case enMode.Update:
                    bool updated = _Update();
                    if (updated)
                        CountryInfo = cls_Country_BAL.Find(NationalityCountryID);
                    return updated;
            }
            return false;
        }

        public static bool Delete(int PersonID)
        {
            return cls_Person_DAL.DeletePerson(PersonID);
        }

        public static DataTable GetAllPeople()
        {
            return cls_Person_DAL.GetAllPeople();
        }

        public static bool IsPersonExist(int PersonID)
        {
            return cls_Person_DAL.IsPersonExist(PersonID);
        }

        public static bool IsPersonExist(string NationalNo)
        {
            return cls_Person_DAL.IsPersonExist(NationalNo);
        }
    }
}
