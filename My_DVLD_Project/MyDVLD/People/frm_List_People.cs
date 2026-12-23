using System;
using System.Data;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class frm_List_People : Form
    {
        private DataTable _dtAllPeople;

        public frm_List_People()
        {
            InitializeComponent();
        }

        private void frm_List_People_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            cls_Theme_Helper.ApplyContextMenuTheme(cmsPeople);
            _Refresh_List();
            cbFilterBy.SelectedIndex = 0;
        }

        private void _Refresh_List()
        {
            _dtAllPeople = cls_Person_BAL.GetAllPeople();
            dgvPeople.DataSource = _dtAllPeople;
            lblRecordsCount.Text = $"Records: {dgvPeople.Rows.Count}";
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_dtAllPeople == null) return;
            string filterColumn = cbFilterBy.Text;
            string value = txtFilterValue.Text.Trim().Replace("'", "''");

            if (filterColumn == "None" || string.IsNullOrEmpty(value))
            {
                _dtAllPeople.DefaultView.RowFilter = "";
            }
            else if (filterColumn == "PersonID")
            {
                if (int.TryParse(value, out int id))
                    _dtAllPeople.DefaultView.RowFilter = $"PersonID = {id}";
            }
            else
            {
                _dtAllPeople.DefaultView.RowFilter = $"[{filterColumn}] LIKE '{value}%'";
            }

            lblRecordsCount.Text = $"Records: {dgvPeople.Rows.Count}";
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = cbFilterBy.Text != "None";
            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frm_Add_Update_Person frm = new frm_Add_Update_Person();
            frm.ShowDialog();
            _Refresh_List();
        }

        private void miShowDetails_Click(object sender, EventArgs e)
        {
            if (dgvPeople.CurrentRow == null) return;
            int personID = (int)dgvPeople.CurrentRow.Cells["PersonID"].Value;
            frm_Show_Person_Info frm = new frm_Show_Person_Info(personID);
            frm.ShowDialog();
            _Refresh_List();
        }

        private void miEdit_Click(object sender, EventArgs e)
        {
            if (dgvPeople.CurrentRow == null) return;
            int personID = (int)dgvPeople.CurrentRow.Cells["PersonID"].Value;
            frm_Add_Update_Person frm = new frm_Add_Update_Person(personID);
            frm.ShowDialog();
            _Refresh_List();
        }

        private void miDelete_Click(object sender, EventArgs e)
        {
            if (dgvPeople.CurrentRow == null) return;
            int personID = (int)dgvPeople.CurrentRow.Cells["PersonID"].Value;

            if (MessageBox.Show($"Delete Person #{personID}?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (cls_Person_BAL.Delete(personID))
                    _Refresh_List();
                else
                    MessageBox.Show("Person cannot be deleted because related records exist.",
                        "Delete Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
