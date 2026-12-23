using System;
using System.Windows.Forms;

namespace MyDVLD
{
    public partial class frm_User_Info : Form
    {
        private readonly int _UserID;

        public frm_User_Info(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }

        private void frm_User_Info_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            ctrlUserCard1.LoadUserInfo(_UserID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
