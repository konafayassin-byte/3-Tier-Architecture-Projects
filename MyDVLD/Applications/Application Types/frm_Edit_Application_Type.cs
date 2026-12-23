using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Edit_Application_Type : Form
    {
        private readonly int _ID;
        private cls_ApplicationType_BAL _Type;

        public frm_Edit_Application_Type(int ApplicationTypeID)
        {
            InitializeComponent();
            _ID = ApplicationTypeID;
        }

        private void frm_Edit_Application_Type_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            _Type = cls_ApplicationType_BAL.Find(_ID);
            if (_Type == null) { this.Close(); return; }
            lblID.Text = _Type.ID.ToString();
            txtTitle.Text = _Type.Title;
            txtFees.Text = _Type.Fees.ToString("0.00");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || !cls_Validation.IsNumber(txtFees.Text.Trim()))
                return;

            _Type.Title = txtTitle.Text.Trim();
            _Type.Fees = Convert.ToSingle(txtFees.Text.Trim());
            if (_Type.Save())
            {
                MessageBox.Show("Updated successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
