using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Show_International_License_Info : Form
    {
        private readonly int _InternationalLicenseID;

        public frm_Show_International_License_Info(int InternationalLicenseID)
        {
            InitializeComponent();
            _InternationalLicenseID = InternationalLicenseID;
        }

        private void frm_Show_International_License_Info_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            var intl = cls_InternationalLicense_BAL.Find(_InternationalLicenseID);
            if (intl == null) return;
            lblInfo.Text = $"International License #{intl.InternationalLicenseID} | Driver #{intl.DriverID} | Valid Until {intl.ExpirationDate:d}";
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
