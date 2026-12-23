using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_ApplicationType_BAL
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public float Fees { get; set; }

        private cls_ApplicationType_BAL(int id, string title, float fees)
        {
            ID = id;
            Title = title;
            Fees = fees;
        }

        public static cls_ApplicationType_BAL Find(int ApplicationTypeID)
        {
            string title = string.Empty;
            float fees = 0f;

            if (cls_ApplicationType_DAL.GetApplicationTypeInfoByID(ApplicationTypeID, ref title, ref fees))
                return new cls_ApplicationType_BAL(ApplicationTypeID, title, fees);

            return null;
        }

        public bool Save()
        {
            return cls_ApplicationType_DAL.UpdateApplicationType(ID, Title, Fees);
        }

        public static DataTable GetAllApplicationTypes()
        {
            return cls_ApplicationType_DAL.GetAllApplicationTypes();
        }
    }
}
