using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class ctrl_User_Card : UserControl
    {
        private cls_User_BAL _User;
        public int UserID => _User != null ? _User.UserID : -1;

        public ctrl_User_Card()
        {
            InitializeComponent();
        }

        public void LoadUserInfo(int UserID)
        {
            _User = cls_User_BAL.FindByUserID(UserID);
            if (_User == null)
            {
                ctrlPersonCard1.ResetPersonInfo();
                lblUserID.Text = "[????]";
                lblUserName.Text = "[????]";
                lblIsActive.Text = "[????]";
                return;
            }

            ctrlPersonCard1.LoadPersonInfo(_User.PersonID);
            lblUserID.Text = _User.UserID.ToString();
            lblUserName.Text = _User.UserName;
            lblIsActive.Text = _User.IsActive ? "Active" : "Inactive";
        }
    }
}
