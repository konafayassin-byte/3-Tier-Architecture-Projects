using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Edit_Test_Type : Form
    {
        private readonly cls_TestType_BAL.enTestType _TestTypeID;
        private cls_TestType_BAL _Type;

        public frm_Edit_Test_Type(cls_TestType_BAL.enTestType TestTypeID)
        {
            InitializeComponent();
            _TestTypeID = TestTypeID;
        }

        private void frm_Edit_Test_Type_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            _Type = cls_TestType_BAL.Find(_TestTypeID);
            if (_Type == null) { this.Close(); return; }
            lblID.Text = ((int)_Type.ID).ToString();
            txtTitle.Text = _Type.Title;
            txtDescription.Text = _Type.Description;
            txtFees.Text = _Type.Fees.ToString("0.00");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || !cls_Validation.IsNumber(txtFees.Text.Trim()))
                return;

            _Type.Title = txtTitle.Text.Trim();
            _Type.Description = txtDescription.Text.Trim();
            _Type.Fees = Convert.ToSingle(txtFees.Text.Trim());
            if (_Type.Save())
            {
                MessageBox.Show("Test type updated.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
