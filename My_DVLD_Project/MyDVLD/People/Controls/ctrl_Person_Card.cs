using System;
using System.IO;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class ctrl_Person_Card : UserControl
    {
        private cls_Person_BAL _Person;
        private int _PersonID = -1;

        public int PersonID => _PersonID;
        public cls_Person_BAL SelectedPersonInfo => _Person;

        public ctrl_Person_Card()
        {
            InitializeComponent();
        }

        public void LoadPersonInfo(int PersonID)
        {
            _Person = cls_Person_BAL.Find(PersonID);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show($"No Person found with ID = {PersonID}", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();
        }

        public void LoadPersonInfo(string NationalNo)
        {
            _Person = cls_Person_BAL.Find(NationalNo);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show($"No Person found with National No = {NationalNo}", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();
        }

        private void _FillPersonInfo()
        {
            llEditPersonInfo.Enabled = true;
            _PersonID = _Person.PersonID;
            lblPersonID.Text = _Person.PersonID.ToString();
            lblNationalNo.Text = _Person.NationalNo;
            lblFullName.Text = _Person.FullName;
            lblGendor.Text = _Person.Gendor == 0 ? "Male" : "Female";
            lblEmail.Text = string.IsNullOrWhiteSpace(_Person.Email) ? "-" : _Person.Email;
            lblPhone.Text = _Person.Phone;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            lblCountry.Text = _Person.CountryInfo != null ? _Person.CountryInfo.CountryName : "-";
            lblAddress.Text = _Person.Address;

            if (!string.IsNullOrWhiteSpace(_Person.ImagePath) && File.Exists(_Person.ImagePath))
                pbPersonImage.ImageLocation = _Person.ImagePath;
            else
                pbPersonImage.ImageLocation = null;
        }

        public void ResetPersonInfo()
        {
            _PersonID = -1;
            _Person = null;
            lblPersonID.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblFullName.Text = "[????]";
            lblGendor.Text = "[????]";
            lblEmail.Text = "[????]";
            lblPhone.Text = "[????]";
            lblDateOfBirth.Text = "[????]";
            lblCountry.Text = "[????]";
            lblAddress.Text = "[????]";
            pbPersonImage.ImageLocation = null;
            llEditPersonInfo.Enabled = false;
        }

        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_Add_Update_Person frm = new frm_Add_Update_Person(_PersonID);
            frm.ShowDialog();
            LoadPersonInfo(_PersonID);
        }
    }
}
