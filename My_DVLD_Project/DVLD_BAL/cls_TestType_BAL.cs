using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_TestType_BAL
    {
        public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3 }

        public enTestType ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public float Fees { get; set; }

        private cls_TestType_BAL(enTestType id, string title, string description, float fees)
        {
            ID = id;
            Title = title;
            Description = description;
            Fees = fees;
        }

        public static cls_TestType_BAL Find(enTestType TestTypeID)
        {
            string title = "", description = "";
            float fees = 0f;

            if (cls_TestType_DAL.GetTestTypeInfoByID((int)TestTypeID, ref title, ref description, ref fees))
                return new cls_TestType_BAL(TestTypeID, title, description, fees);

            return null;
        }

        public bool Save()
        {
            return cls_TestType_DAL.UpdateTestType((int)ID, Title, Description, Fees);
        }

        public static DataTable GetAllTestTypes()
        {
            return cls_TestType_DAL.GetAllTestTypes();
        }
    }
}
