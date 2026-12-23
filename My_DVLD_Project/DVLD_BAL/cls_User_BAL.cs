using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_User_BAL
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public cls_Person_BAL PersonInfo { get; set; }

        public cls_User_BAL()
        {
            UserID = -1;
            PersonID = -1;
            UserName = string.Empty;
            Password = string.Empty;
            IsActive = true;
            Mode = enMode.AddNew;
        }

        private cls_User_BAL(int userID, int personID, string userName, string password, bool isActive)
        {
            UserID = userID;
            PersonID = personID;
            UserName = userName;
            Password = password;
            IsActive = isActive;
            PersonInfo = cls_Person_BAL.Find(personID);
            Mode = enMode.Update;
        }

        public static cls_User_BAL FindByUserID(int UserID)
        {
            int personID = -1;
            string userName = "", password = "";
            bool isActive = false;

            if (cls_User_DAL.GetUserInfoByUserID(UserID, ref personID, ref userName, ref password, ref isActive))
                return new cls_User_BAL(UserID, personID, userName, password, isActive);

            return null;
        }

        public static cls_User_BAL FindByPersonID(int PersonID)
        {
            int userID = -1;
            string userName = "", password = "";
            bool isActive = false;

            if (cls_User_DAL.GetUserInfoByPersonID(PersonID, ref userID, ref userName, ref password, ref isActive))
                return new cls_User_BAL(userID, PersonID, userName, password, isActive);

            return null;
        }

        public static cls_User_BAL FindByUsernameAndPassword(string UserName, string Password)
        {
            int userID = -1, personID = -1;
            bool isActive = false;

            if (cls_User_DAL.GetUserInfoByUsernameAndPassword(UserName, Password, ref userID, ref personID, ref isActive))
                return new cls_User_BAL(userID, personID, UserName, Password, isActive);

            return null;
        }

        private bool _AddNew()
        {
            UserID = cls_User_DAL.AddNewUser(PersonID, UserName, Password, IsActive);
            return UserID != -1;
        }

        private bool _Update()
        {
            return cls_User_DAL.UpdateUser(UserID, PersonID, UserName, Password, IsActive);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        PersonInfo = cls_Person_BAL.Find(PersonID);
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _Update();
            }
            return false;
        }

        public static bool Delete(int UserID)
        {
            return cls_User_DAL.DeleteUser(UserID);
        }

        public static DataTable GetAllUsers()
        {
            return cls_User_DAL.GetAllUsers();
        }

        public static bool IsUserExist(int UserID)
        {
            return cls_User_DAL.IsUserExist(UserID);
        }

        public static bool IsUserExist(string UserName)
        {
            return cls_User_DAL.IsUserExist(UserName);
        }

        public static bool IsUserExistForPersonID(int PersonID)
        {
            return cls_User_DAL.IsUserExistForPersonID(PersonID);
        }
    }
}
