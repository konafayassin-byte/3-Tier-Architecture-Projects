using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Take_Test : Form
    {
        private readonly int _AppointmentID;
        private readonly cls_TestType_BAL.enTestType _TestType;
        private cls_Test_BAL _Test;

        public frm_Take_Test(int AppointmentID, cls_TestType_BAL.enTestType TestType)
        {
            InitializeComponent();
            _AppointmentID = AppointmentID;
            _TestType = TestType;
        }

        private void frm_Take_Test_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            ctrlScheduledTest1.TestTypeID = _TestType;
            ctrlScheduledTest1.LoadInfo(_AppointmentID);

            if (ctrlScheduledTest1.TestID != -1)
            {
                _Test = cls_Test_BAL.Find(ctrlScheduledTest1.TestID);
                if (_Test.TestResult) rbPass.Checked = true; else rbFail.Checked = true;
                txtNotes.Text = _Test.Notes;
                rbPass.Enabled = false;
                rbFail.Enabled = false;
                btnSave.Enabled = false;
            }
            else
            {
                _Test = new cls_Test_BAL();
                rbPass.Checked = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Once saved, test result cannot be changed. Proceed?",
                "Confirm Result", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            _Test.TestAppointmentID = _AppointmentID;
            _Test.TestResult = rbPass.Checked;
            _Test.Notes = txtNotes.Text.Trim();
            _Test.CreatedByUserID = cls_Global.CurrentUser.UserID;

            if (_Test.Save())
            {
                MessageBox.Show("Test result recorded.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
