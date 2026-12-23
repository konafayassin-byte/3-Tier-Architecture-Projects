using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_List_Test_Types : Form
    {
        public frm_List_Test_Types() => InitializeComponent();

        private void frm_List_Test_Types_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            cls_Theme_Helper.ApplyContextMenuTheme(cmsTypes);
            _Refresh_List();
        }

        private void _Refresh_List()
        {
            dgvTypes.DataSource = cls_TestType_BAL.GetAllTestTypes();
        }

        private void miEdit_Click(object sender, EventArgs e)
        {
            if (dgvTypes.CurrentRow == null) return;
            int id = (int)dgvTypes.CurrentRow.Cells["TestTypeID"].Value;
            new frm_Edit_Test_Type((cls_TestType_BAL.enTestType)id).ShowDialog();
            _Refresh_List();
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
