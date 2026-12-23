using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_List_Drivers : Form
    {
        public frm_List_Drivers() => InitializeComponent();

        private void frm_List_Drivers_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            dgvDrivers.DataSource = cls_Driver_BAL.GetAllDrivers();
            lblRecordsCount.Text = $"Records: {dgvDrivers.Rows.Count}";
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
