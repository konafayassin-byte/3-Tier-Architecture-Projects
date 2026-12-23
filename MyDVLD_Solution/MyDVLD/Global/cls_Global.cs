using System;
using System.IO;
using DVLD_BAL;

namespace MyDVLD
{
    internal static class cls_Global
    {
        public static cls_User_BAL CurrentUser;

        private static readonly string _CredsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MyDVLD", "remember_me.txt");

        public static bool RememberUsernameAndPassword(string username, string password)
        {
            try
            {
                string dir = Path.GetDirectoryName(_CredsPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                if (string.IsNullOrEmpty(username))
                {
                    if (File.Exists(_CredsPath)) File.Delete(_CredsPath);
                    return true;
                }

                File.WriteAllText(_CredsPath, username + "#//#" + password);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool GetStoredCredential(ref string username, ref string password)
        {
            try
            {
                if (!File.Exists(_CredsPath))
                    return false;

                string line = File.ReadAllText(_CredsPath);
                string[] parts = line.Split(new[] { "#//#" }, StringSplitOptions.None);
                if (parts.Length == 2)
                {
                    username = parts[0];
                    password = parts[1];
                    return true;
                }
            }
            catch
            {
            }
            return false;
        }
    }
}
