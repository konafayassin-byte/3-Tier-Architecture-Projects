using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class ctrl_Driver_License_Info_With_Filter : UserControl
    {
        public event Action<int> OnLicenseSelected;

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get => _FilterEnabled;
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }

        public int LicenseID => ctrlDriverLicenseInfo1.LicenseID;
        public cls_License_BAL SelectedLicenseInfo => ctrlDriverLicenseInfo1.SelectedLicenseInfo;

        public ctrl_Driver_License_Info_With_Filter()
        {
            InitializeComponent();
        }

        public void LoadLicenseInfo(int LicenseID)
        {
            txtLicenseID.Text = LicenseID.ToString();
            ctrlDriverLicenseInfo1.LoadInfo(LicenseID);
            if (OnLicenseSelected != null && FilterEnabled)
                OnLicenseSelected(ctrlDriverLicenseInfo1.LicenseID);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtLicenseID.Text.Trim(), out int id))
                LoadLicenseInfo(id);
        }

        public void txtLicenseIDFocus()
        {
            txtLicenseID.Focus();
        }
    }
}
