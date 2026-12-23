using System;
using System.Windows.Forms;

namespace MyDVLD
{
    public partial class frm_Show_Person_Info : Form
    {
        private readonly int _PersonID = -1;
        private readonly string _NationalNo = string.Empty;

        public frm_Show_Person_Info(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        public frm_Show_Person_Info(string NationalNo)
        {
            InitializeComponent();
            _NationalNo = NationalNo;
        }

        private void frm_Show_Person_Info_Load(object sender, EventArgs e)
        {
            cls_Theme_Helper.ApplyFormTheme(this);
            if (_PersonID != -1)
                ctrlPersonCard1.LoadPersonInfo(_PersonID);
            else
                ctrlPersonCard1.LoadPersonInfo(_NationalNo);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
