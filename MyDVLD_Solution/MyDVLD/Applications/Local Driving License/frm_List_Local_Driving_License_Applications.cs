using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_List_Local_Driving_License_Applications : Form
    {
        private DataTable _dtAllApplications;

        public frm_List_Local_Driving_License_Applications()
        {
            InitializeComponent();
        }

        private void frm_List_Local_Driving_License_Applications_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            cls_Theme_Helper.ApplyContextMenuTheme(cmsApplications);
            _Refresh_List();
            cbFilterBy.SelectedIndex = 0;
        }

        private void _Refresh_List()
        {
            _dtAllApplications = cls_LocalDrivingLicenseApplication_BAL.GetAllLocalDrivingLicenseApplications();
            dgvLocalDrivingLicenseApplications.DataSource = _dtAllApplications;
            lblRecordsCount.Text = $"Records: {dgvLocalDrivingLicenseApplications.Rows.Count}";
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_dtAllApplications == null) return;
            string col = cbFilterBy.Text;
            string val = txtFilterValue.Text.Trim().Replace("'", "''");

            if (col == "None" || string.IsNullOrEmpty(val))
                _dtAllApplications.DefaultView.RowFilter = "";
            else if (col == "LocalDrivingLicenseApplicationID")
            {
                if (int.TryParse(val, out int id))
                    _dtAllApplications.DefaultView.RowFilter = $"LocalDrivingLicenseApplicationID = {id}";
            }
            else
                _dtAllApplications.DefaultView.RowFilter = $"[{col}] LIKE '{val}%'";

            lblRecordsCount.Text = $"Records: {dgvLocalDrivingLicenseApplications.Rows.Count}";
        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            if (dgvLocalDrivingLicenseApplications.CurrentRow == null)
            {
                e.Cancel = true;
                return;
            }

            int localAppID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            cls_LocalDrivingLicenseApplication_BAL localApp =
                cls_LocalDrivingLicenseApplication_BAL.FindByLocalDrivingAppLicenseID(localAppID);

            if (localApp == null) return;

            bool isNew = localApp.ApplicationStatus == cls_Application_BAL.enApplicationStatus.New;
            bool licenseExists = localApp.IsLicenseIssued();
            int passedTests = (int)localApp.GetPassedTestCount();

            bool passedVision = localApp.DoesPassTestType(cls_TestType_BAL.enTestType.VisionTest);
            bool passedWritten = localApp.DoesPassTestType(cls_TestType_BAL.enTestType.WrittenTest);
            bool passedStreet = localApp.DoesPassTestType(cls_TestType_BAL.enTestType.StreetTest);

            miEditApp.Enabled = !licenseExists && isNew;
            miDeleteApp.Enabled = isNew;
            miCancelApp.Enabled = isNew;

            miScheduleTests.Enabled = (!passedVision || !passedWritten || !passedStreet) && isNew;
            miScheduleVisionTest.Enabled = !passedVision;
            miScheduleWrittenTest.Enabled = passedVision && !passedWritten;
            miScheduleStreetTest.Enabled = passedVision && passedWritten && !passedStreet;

            miIssueLicenseFirstTime.Enabled = passedTests == 3 && !licenseExists && isNew;
            miShowLicense.Enabled = licenseExists;
        }

        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            frm_Local_Driving_License frm = new frm_Local_Driving_License();
            frm.ShowDialog();
            _Refresh_List();
        }

        private void miShowAppDetails_Click(object sender, EventArgs e)
        {
            int id = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            frm_Local_Driving_License_Application_Info frm = new frm_Local_Driving_License_Application_Info(id);
            frm.ShowDialog();
            _Refresh_List();
        }

        private void miEditApp_Click(object sender, EventArgs e)
        {
            int id = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            frm_Local_Driving_License frm = new frm_Local_Driving_License(id);
            frm.ShowDialog();
            _Refresh_List();
        }

        private void _ScheduleTest(cls_TestType_BAL.enTestType testType)
        {
            int id = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            frm_List_Test_Appointments frm = new frm_List_Test_Appointments(id, testType);
            frm.ShowDialog();
            _Refresh_List();
        }

        private void miScheduleVisionTest_Click(object sender, EventArgs e) => _ScheduleTest(cls_TestType_BAL.enTestType.VisionTest);
        private void miScheduleWrittenTest_Click(object sender, EventArgs e) => _ScheduleTest(cls_TestType_BAL.enTestType.WrittenTest);
        private void miScheduleStreetTest_Click(object sender, EventArgs e) => _ScheduleTest(cls_TestType_BAL.enTestType.StreetTest);

        private void miIssueLicenseFirstTime_Click(object sender, EventArgs e)
        {
            int id = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            frm_Issue_Driver_License_First_Time frm = new frm_Issue_Driver_License_First_Time(id);
            frm.ShowDialog();
            _Refresh_List();
        }

        private void miShowLicense_Click(object sender, EventArgs e)
        {
            int id = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            int licenseID = cls_LocalDrivingLicenseApplication_BAL.FindByLocalDrivingAppLicenseID(id).GetActiveLicenseID();
            if (licenseID != -1)
            {
                frm_Show_License_Info frm = new frm_Show_License_Info(licenseID);
                frm.ShowDialog();
            }
        }

        private void miShowPersonLicenseHistory_Click(object sender, EventArgs e)
        {
            int id = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            var app = cls_LocalDrivingLicenseApplication_BAL.FindByLocalDrivingAppLicenseID(id);
            frm_Show_Person_License_History frm = new frm_Show_Person_License_History(app.ApplicantPersonID);
            frm.ShowDialog();
        }

        private void miCancelApp_Click(object sender, EventArgs e)
        {
            int id = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            if (MessageBox.Show("Cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var app = cls_LocalDrivingLicenseApplication_BAL.FindByLocalDrivingAppLicenseID(id);
                if (app != null && app.Cancel())
                    _Refresh_List();
            }
        }

        private void miDeleteApp_Click(object sender, EventArgs e)
        {
            int id = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;
            if (MessageBox.Show("Delete this application permanently?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var app = cls_LocalDrivingLicenseApplication_BAL.FindByLocalDrivingAppLicenseID(id);
                if (app != null && app.Delete())
                    _Refresh_List();
                else
                    MessageBox.Show("Cannot delete application because test records exist.", "Delete Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
