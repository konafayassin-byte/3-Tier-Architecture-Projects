using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Detain_License : Form
    {
        private int _DetainID = -1;
        private int _SelectedLicenseID = -1;

        public frm_Detain_License()
        {
            InitializeComponent();
        }

        private void frm_Detain_License_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            lblDetainDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedByUser.Text = cls_Global.CurrentUser.UserName;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int LicenseID)
        {
            _SelectedLicenseID = LicenseID;
            lblLicenseID.Text = LicenseID.ToString();
            llShowLicenseHistory.Enabled = LicenseID != -1;
            if (LicenseID == -1) return;

            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected license is already detained.", "Already Detained",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnDetain.Enabled = false;
                return;
            }

            btnDetain.Enabled = true;
            txtFineFees.Focus();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (!cls_Validation.IsNumber(txtFineFees.Text.Trim()))
            {
                MessageBox.Show("Enter a valid numeric fine amount.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _DetainID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Detain(
                Convert.ToSingle(txtFineFees.Text.Trim()), cls_Global.CurrentUser.UserID);

            if (_DetainID == -1)
            {
                MessageBox.Show("Failed to detain license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDetainID.Text = _DetainID.ToString();
            btnDetain.Enabled = false;
            txtFineFees.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;
            MessageBox.Show($"License detained with Detain ID = {_DetainID}", "Detained",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var personID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            new frm_Show_Person_License_History(personID).ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new frm_Show_License_Info(_SelectedLicenseID).ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
