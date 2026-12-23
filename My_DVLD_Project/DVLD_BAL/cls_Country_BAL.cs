using System.Data;
using DVLD_DAL;

namespace DVLD_BAL
{
    public class cls_Country_BAL
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }

        private cls_Country_BAL(int countryID, string countryName)
        {
            CountryID = countryID;
            CountryName = countryName;
        }

        public static cls_Country_BAL Find(int CountryID)
        {
            string name = string.Empty;
            if (cls_Country_DAL.GetCountryInfoByID(CountryID, ref name))
                return new cls_Country_BAL(CountryID, name);

            return null;
        }

        public static cls_Country_BAL Find(string CountryName)
        {
            int id = -1;
            if (cls_Country_DAL.GetCountryInfoByName(CountryName, ref id))
                return new cls_Country_BAL(id, CountryName);

            return null;
        }

        public static DataTable GetAllCountries()
        {
            return cls_Country_DAL.GetAllCountries();
        }
    }
}
