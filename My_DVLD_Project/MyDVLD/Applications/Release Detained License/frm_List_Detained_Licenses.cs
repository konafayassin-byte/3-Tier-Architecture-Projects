using System;
using System.Data;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_List_Detained_Licenses : Form
    {
        private DataTable _dtDetained;

        public frm_List_Detained_Licenses() => InitializeComponent();

        private void frm_List_Detained_Licenses_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            cls_Theme_Helper.ApplyContextMenuTheme(cmsDetained);
            _Refresh_List();
        }

        private void _Refresh_List()
        {
            _dtDetained = cls_DetainedLicense_BAL.GetAllDetainedLicenses();
            dgvDetainedLicenses.DataSource = _dtDetained;
            lblRecordsCount.Text = $"Records: {dgvDetainedLicenses.Rows.Count}";
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            new frm_Detain_License().ShowDialog();
            _Refresh_List();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            new frm_Release_Detained_License().ShowDialog();
            _Refresh_List();
        }

        private void miReleaseSelected_Click(object sender, EventArgs e)
        {
            if (dgvDetainedLicenses.CurrentRow == null) return;
            int licenseID = (int)dgvDetainedLicenses.CurrentRow.Cells["LicenseID"].Value;
            new frm_Release_Detained_License(licenseID).ShowDialog();
            _Refresh_List();
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
