using ParadiseFalls.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParadiseFalls.Users.Controls
{
    public partial class ctrlUserInfoWithFilter : UserControl
    {
        public ctrlUserInfoWithFilter()
        {
            InitializeComponent();
        }

        private void ctrlUserInfoWithFilter_Load(object sender, EventArgs e)
        {
            cbFindBy.SelectedIndex = 0;
            txtUserInfo.Focus();
        }

        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }

        private void cbFindBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtUserInfo.Clear();
            txtUserInfo.Focus();
        }


        private void txtUserInfo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if the pressed key is Enter (character code 13)
            if (e.KeyChar == (char)13)
            {
                btnFind.PerformClick();
            }

            if (cbFindBy.Text == "User ID")
                clsUtility.HandleNumberEntering(sender, e);
        }

        private async void btnFind_Click(object sender, EventArgs e)
        {
            if (!clsUtility.ValidateEmptyTextBox(txtUserInfo, errorProvider1))
            {
                return;
            }

            await Find();
        }

        private async Task Find()
        {
            switch (cbFindBy.Text)
            {
                case "User ID":
                    if (!int.TryParse(txtUserInfo.Text, out int UserID))
                        return;
                    if (_CheckIfSearchedForAdminOrUser(UserID))
                        return;
                    await ctrlUserInfo1.LoadUserInfo(UserID);
                    break;

                case "Username":
                    if (_CheckIfSearchedForAdminOrUser(txtUserInfo.Text)) 
                        return;
                    await ctrlUserInfo1.LoadUserInfo(txtUserInfo.Text.Trim());
                    break;

                default:
                    break;
            }


        }

        private void txtUserInfo_Validating(object sender, CancelEventArgs e)
        {
            clsUtility.ValidateEmptyTextBox((Control)sender, errorProvider1);
        }

        private bool _CheckIfSearchedForAdminOrUser(int UserID)
        {
            if (UserID == 2 || UserID == 3)
            {
                MaterialMessageBox.Show("No user with this userID was found.",
                "Try again.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
            return false;
        }

        private bool _CheckIfSearchedForAdminOrUser(string UserName)
        {
            UserName = UserName.Trim().ToLower();
            if (UserName == "system" || UserName == "admin")
            {
                MaterialMessageBox.Show("Please enter a different search criteria.",
                "Try again.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
            return false;
        }

        public void FindCurrentUser(int UserID)
        {
            cbFindBy.SelectedIndex = 0;
            txtUserInfo.Text = UserID.ToString();
            btnFind_Click(btnFind, null);
            FilterEnabled = false;
        }


    }
}
