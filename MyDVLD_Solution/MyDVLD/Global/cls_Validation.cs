using System;
using System.Text.RegularExpressions;

namespace MyDVLD
{
    public static class cls_Validation
    {
        public static bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;

            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }

        public static bool ValidateInteger(string number)
        {
            return int.TryParse(number, out _);
        }

        public static bool ValidateFloat(string number)
        {
            return float.TryParse(number, out _);
        }

        public static bool IsNumber(string number)
        {
            return ValidateInteger(number) || ValidateFloat(number);
        }
    }
}
