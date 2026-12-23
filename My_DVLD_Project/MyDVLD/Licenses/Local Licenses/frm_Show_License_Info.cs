using System;
using System.Windows.Forms;

namespace MyDVLD
{
    public partial class frm_Show_License_Info : Form
    {
        private readonly int _LicenseID;

        public frm_Show_License_Info(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
        }

        private void frm_Show_License_Info_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            ctrlDriverLicenseInfo1.LoadInfo(_LicenseID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
