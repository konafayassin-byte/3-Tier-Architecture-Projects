using System;
using System.Data;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_List_Users : Form
    {
        private DataTable _dtAllUsers;

        public frm_List_Users()
        {
            InitializeComponent();
        }

        private void frm_List_Users_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            cls_Theme_Helper.ApplyContextMenuTheme(cmsUsers);
            _Refresh_List();
            cbFilterBy.SelectedIndex = 0;
        }

        private void _Refresh_List()
        {
            _dtAllUsers = cls_User_BAL.GetAllUsers();
            dgvUsers.DataSource = _dtAllUsers;
            lblRecordsCount.Text = $"Records: {dgvUsers.Rows.Count}";
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_dtAllUsers == null) return;
            string col = cbFilterBy.Text;
            string val = txtFilterValue.Text.Trim().Replace("'", "''");

            if (col == "None" || string.IsNullOrEmpty(val))
                _dtAllUsers.DefaultView.RowFilter = "";
            else if (col == "UserID" || col == "PersonID")
            {
                if (int.TryParse(val, out int id))
                    _dtAllUsers.DefaultView.RowFilter = $"{col} = {id}";
            }
            else
                _dtAllUsers.DefaultView.RowFilter = $"[{col}] LIKE '{val}%'";

            lblRecordsCount.Text = $"Records: {dgvUsers.Rows.Count}";
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frm_Add_Update_User frm = new frm_Add_Update_User();
            frm.ShowDialog();
            _Refresh_List();
        }

        private void miShowDetails_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int userID = (int)dgvUsers.CurrentRow.Cells["UserID"].Value;
            frm_User_Info frm = new frm_User_Info(userID);
            frm.ShowDialog();
        }

        private void miEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int userID = (int)dgvUsers.CurrentRow.Cells["UserID"].Value;
            frm_Add_Update_User frm = new frm_Add_Update_User(userID);
            frm.ShowDialog();
            _Refresh_List();
        }

        private void miChangePassword_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int userID = (int)dgvUsers.CurrentRow.Cells["UserID"].Value;
            frm_Change_Password frm = new frm_Change_Password(userID);
            frm.ShowDialog();
        }

        private void miDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int userID = (int)dgvUsers.CurrentRow.Cells["UserID"].Value;

            if (MessageBox.Show($"Delete User #{userID}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (cls_User_BAL.Delete(userID))
                    _Refresh_List();
                else
                    MessageBox.Show("User cannot be deleted because linked records exist.",
                        "Delete Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
