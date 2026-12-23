using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_Login : Form
    {
        public frm_Login()
        {
            InitializeComponent();
        }

        private void frm_Login_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            string userName = "", password = "";
            if (cls_Global.GetStoredCredential(ref userName, ref password))
            {
                txtUserName.Text = userName;
                txtPassword.Text = password;
                chkRememberMe.Checked = true;
            }
            else
            {
                chkRememberMe.Checked = false;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            cls_User_BAL user = cls_User_BAL.FindByUsernameAndPassword(username, password);
            if (user == null)
            {
                txtUserName.Focus();
                MessageBox.Show("Invalid Username or Password.", "Authentication Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!user.IsActive)
            {
                txtUserName.Focus();
                MessageBox.Show("Your account is deactivated. Contact an administrator.",
                    "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (chkRememberMe.Checked)
                cls_Global.RememberUsernameAndPassword(username, password);
            else
                cls_Global.RememberUsernameAndPassword("", "");

            cls_Global.CurrentUser = user;
            this.Hide();
            frm_Main mainForm = new frm_Main(this);
            mainForm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
