using System;
using System.Windows.Forms;
using DVLD_BAL;

namespace MyDVLD
{
    public partial class ctrl_Person_Card_With_Filter : UserControl
    {
        public event Action<int> OnPersonSelected;

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get => _FilterEnabled;
            set
            {
                _FilterEnabled = value;
                gbFilters.Enabled = _FilterEnabled;
            }
        }

        public int PersonID => ctrlPersonCard1.PersonID;
        public cls_Person_BAL SelectedPersonInfo => ctrlPersonCard1.SelectedPersonInfo;

        public ctrl_Person_Card_With_Filter()
        {
            InitializeComponent();
        }

        private void ctrl_Person_Card_With_Filter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }

        public void LoadPersonInfo(int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Text = PersonID.ToString();
            _FindNow();
        }

        private void _FindNow()
        {
            if (string.IsNullOrWhiteSpace(txtFilterValue.Text))
                return;

            if (cbFilterBy.Text == "Person ID" && int.TryParse(txtFilterValue.Text.Trim(), out int id))
                ctrlPersonCard1.LoadPersonInfo(id);
            else
                ctrlPersonCard1.LoadPersonInfo(txtFilterValue.Text.Trim());

            if (OnPersonSelected != null && FilterEnabled)
                OnPersonSelected(ctrlPersonCard1.PersonID);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            _FindNow();
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frm_Add_Update_Person frm = new frm_Add_Update_Person();
            frm.DataBack += _DataBackEvent;
            frm.ShowDialog();
        }

        private void _DataBackEvent(object sender, int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Text = PersonID.ToString();
            ctrlPersonCard1.LoadPersonInfo(PersonID);
            OnPersonSelected?.Invoke(PersonID);
        }

        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }
    }
}
