using System.IO;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class ctrl_Driver_License_Info : UserControl
    {
        private int _LicenseID = -1;
        private cls_License_BAL _License;

        public int LicenseID => _LicenseID;
        public cls_License_BAL SelectedLicenseInfo => _License;

        public ctrl_Driver_License_Info()
        {
            InitializeComponent();
        }

        public void LoadInfo(int LicenseID)
        {
            _License = cls_License_BAL.Find(LicenseID);
            if (_License == null)
            {
                _LicenseID = -1;
                MessageBox.Show($"Could not find License ID = {LicenseID}", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LicenseID = _License.LicenseID;
            lblClass.Text = _License.LicenseClassInfo.ClassName;
            lblFullName.Text = _License.DriverInfo.PersonInfo.FullName;
            lblLicenseID.Text = _License.LicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            lblGendor.Text = _License.DriverInfo.PersonInfo.Gendor == 0 ? "Male" : "Female";
            lblIssueDate.Text = _License.IssueDate.ToShortDateString();
            lblIssueReason.Text = _License.IssueReasonText;
            lblNotes.Text = string.IsNullOrWhiteSpace(_License.Notes) ? "No Notes" : _License.Notes;
            lblIsActive.Text = _License.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToShortDateString();
            lblDriverID.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = _License.ExpirationDate.ToShortDateString();
            lblIsDetained.Text = _License.IsDetained ? "Yes" : "No";

            string img = _License.DriverInfo.PersonInfo.ImagePath;
            pbPersonImage.ImageLocation = (!string.IsNullOrWhiteSpace(img) && File.Exists(img)) ? img : null;
        }
    }
}
