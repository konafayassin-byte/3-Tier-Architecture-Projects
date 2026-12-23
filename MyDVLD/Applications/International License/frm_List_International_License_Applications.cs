using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_List_International_License_Applications : Form
    {
        public frm_List_International_License_Applications() => InitializeComponent();

        private void frm_List_International_License_Applications_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            _Refresh_List();
        }

        private void _Refresh_List()
        {
            dgvInternational.DataSource = cls_InternationalLicense_BAL.GetAllInternationalLicenses();
            lblRecordsCount.Text = $"Records: {dgvInternational.Rows.Count}";
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            new frm_New_International_License().ShowDialog();
            _Refresh_List();
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
