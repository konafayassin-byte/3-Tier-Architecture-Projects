using System;
using System.IO;
using System.Windows.Forms;

namespace MyDVLD
{
    public static class cls_Util
    {
        public static string GenerateGUID()
        {
            return Guid.NewGuid().ToString();
        }

        public static bool CreateFolderIfDoesNotExist(string folderPath)
        {
            if (Directory.Exists(folderPath))
                return true;

            try
            {
                Directory.CreateDirectory(folderPath);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating folder: " + ex.Message, "Storage Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            FileInfo fi = new FileInfo(sourceFile);
            return GenerateGUID() + fi.Extension;
        }

        public static bool CopyImageToProjectImagesFolder(ref string sourceFile)
        {
            string destinationFolder = Path.Combine(Application.StartupPath, "DVLD-People-Images");
            if (!CreateFolderIfDoesNotExist(destinationFolder))
                return false;

            string destinationFile = Path.Combine(destinationFolder, ReplaceFileNameWithGUID(sourceFile));
            try
            {
                File.Copy(sourceFile, destinationFile, true);
                sourceFile = destinationFile;
                return true;
            }
            catch (IOException iox)
            {
                MessageBox.Show(iox.Message, "Image Copy Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
