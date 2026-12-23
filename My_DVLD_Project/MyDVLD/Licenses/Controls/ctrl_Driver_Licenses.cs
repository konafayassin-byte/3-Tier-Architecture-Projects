using System.Data;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class ctrl_Driver_Licenses : UserControl
    {
        private int _DriverID = -1;
        private DataTable _dtLocalLicenses;
        private DataTable _dtInternationalLicenses;

        public ctrl_Driver_Licenses()
        {
            InitializeComponent();
        }

        public void LoadInfoByPersonID(int PersonID)
        {
            cls_Driver_BAL driver = cls_Driver_BAL.FindByPersonID(PersonID);
            if (driver == null)
            {
                dgvLocalLicensesHistory.DataSource = null;
                dgvInternationalLicensesHistory.DataSource = null;
                return;
            }
            _DriverID = driver.DriverID;
            _LoadLocalLicensesInfo();
            _LoadInternationalLicensesInfo();
        }

        private void _LoadLocalLicensesInfo()
        {
            _dtLocalLicenses = cls_Driver_BAL.GetLicenses(_DriverID);
            dgvLocalLicensesHistory.DataSource = _dtLocalLicenses;
            lblLocalCount.Text = $"Local Licenses: {dgvLocalLicensesHistory.Rows.Count}";
        }

        private void _LoadInternationalLicensesInfo()
        {
            _dtInternationalLicenses = cls_Driver_BAL.GetInternationalLicenses(_DriverID);
            dgvInternationalLicensesHistory.DataSource = _dtInternationalLicenses;
            lblInternationalCount.Text = $"International Licenses: {dgvInternationalLicensesHistory.Rows.Count}";
        }
    }
}
