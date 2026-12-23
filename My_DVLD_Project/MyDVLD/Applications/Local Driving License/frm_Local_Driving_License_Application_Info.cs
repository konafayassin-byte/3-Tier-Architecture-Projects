using System;
using System.Windows.Forms;

namespace MyDVLD
{
    public partial class frm_Local_Driving_License_Application_Info : Form
    {
        private readonly int _ApplicationID;

        public frm_Local_Driving_License_Application_Info(int ApplicationID)
        {
            InitializeComponent();
            _ApplicationID = ApplicationID;
        }

        private void frm_Local_Driving_License_Application_Info_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_ApplicationID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
