using System;
using System.Windows.Forms;

namespace MyDVLD
{
    public partial class frm_Show_Person_License_History : Form
    {
        private readonly int _PersonID;

        public frm_Show_Person_License_History(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        private void frm_Show_Person_License_History_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            ctrlPersonCardWithFilter1.FilterEnabled = false;
            ctrlPersonCardWithFilter1.LoadPersonInfo(_PersonID);
            ctrlDriverLicenses1.LoadInfoByPersonID(_PersonID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
