using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Add_Update_Person : Form
    {
        public delegate void DataBackEventHandler(object sender, int PersonID);
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;
        private int _PersonID = -1;
        private cls_Person_BAL _Person;

        public frm_Add_Update_Person()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frm_Add_Update_Person(int PersonID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _PersonID = PersonID;
        }

        private void frm_Add_Update_Person_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            _Reset_Default_Values();
            if (_Mode == enMode.Update)
                _Load_Data();
        }

        private void _Fill_Countries_In_ComboBox()
        {
            DataTable dt = cls_Country_BAL.GetAllCountries();
            cbCountry.Items.Clear();
            foreach (DataRow row in dt.Rows)
                cbCountry.Items.Add(row["CountryName"].ToString());
        }

        private void _Reset_Default_Values()
        {
            _Fill_Countries_In_ComboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Person";
                _Person = new cls_Person_BAL();
            }
            else
            {
                lblTitle.Text = "Update Person";
            }

            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
            rbMale.Checked = true;
            cbCountry.SelectedIndex = cbCountry.FindString("Egypt");
            if (cbCountry.SelectedIndex == -1)
                cbCountry.SelectedIndex = cbCountry.FindString("Jordan");
            if (cbCountry.SelectedIndex == -1 && cbCountry.Items.Count > 0)
                cbCountry.SelectedIndex = 0;

            llRemoveImage.Visible = false;
        }

        private void _Load_Data()
        {
            _Person = cls_Person_BAL.Find(_PersonID);
            if (_Person == null)
            {
                MessageBox.Show($"No Person found with ID = {_PersonID}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblPersonID.Text = _Person.PersonID.ToString();
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtNationalNo.Text = _Person.NationalNo;
            dtpDateOfBirth.Value = _Person.DateOfBirth;
            if (_Person.Gendor == 0) rbMale.Checked = true; else rbFemale.Checked = true;
            txtAddress.Text = _Person.Address;
            txtPhone.Text = _Person.Phone;
            txtEmail.Text = _Person.Email;
            if (_Person.CountryInfo != null)
                cbCountry.SelectedIndex = cbCountry.FindString(_Person.CountryInfo.CountryName);

            if (!string.IsNullOrWhiteSpace(_Person.ImagePath) && File.Exists(_Person.ImagePath))
            {
                pbPersonImage.ImageLocation = _Person.ImagePath;
                llRemoveImage.Visible = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtSecondName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtNationalNo.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please fill all required fields.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!cls_Validation.ValidateEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show("Invalid email format.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_Person.NationalNo != txtNationalNo.Text.Trim() &&
                cls_Person_BAL.IsPersonExist(txtNationalNo.Text.Trim()))
            {
                MessageBox.Show("National No is already registered for another person.",
                    "Duplicate National No", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.Gendor = rbMale.Checked ? (short)0 : (short)1;
            _Person.NationalityCountryID = cls_Country_BAL.Find(cbCountry.Text).CountryID;
            _Person.ImagePath = pbPersonImage.ImageLocation ?? string.Empty;

            if (_Person.Save())
            {
                _Mode = enMode.Update;
                lblPersonID.Text = _Person.PersonID.ToString();
                lblTitle.Text = "Update Person";
                MessageBox.Show("Person data saved successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DataBack?.Invoke(this, _Person.PersonID);
            }
            else
            {
                MessageBox.Show("Failed to save person data.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string file = ofd.FileName;
                    if (cls_Util.CopyImageToProjectImagesFolder(ref file))
                    {
                        pbPersonImage.ImageLocation = file;
                        llRemoveImage.Visible = true;
                    }
                }
            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;
            llRemoveImage.Visible = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
