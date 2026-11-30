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
    public partial class ctrlUserInfo : UserControl
    {
        private clsUser _User;

        public ctrlUserInfo()
        {
            InitializeComponent();
        }

        public async Task LoadUserInfo(int UserID)
        {
            _User = await clsUser.FindAsync(UserID);

            if (_User == null)
            {
                _ResetUserInfo();
                MaterialMessageBox.Show("No user with this userID was found.",
                "Try again.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _RestrictedMode();
            _FillUserInfo();
        }

        public async Task LoadUserInfo(string UserName)
        {
            _User = await clsUser.FindAsync(UserName);

            if (_User == null)
            {
                _ResetUserInfo();
                MaterialMessageBox.Show("No user with this username was found.",
                "Try again.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _RestrictedMode();
            _FillUserInfo();
        }

        public void _ResetUserInfo()
        {
            lblUserID.Text = "-";
            lblName.Text = "-";
            lblEmail.Text = "-";
            lblCountry.Text = "-";
            lblAddress.Text = "-";
            lblUserName.Text = "-";
            lblStatus.Text = "-";
            _User = null;
        }

        public void _FillUserInfo()
        {
            lblUserID.Text = _User.UserID.ToString();
            lblName.Text = _User.FullName;
            lblEmail.Text = _User.Email;
            lblCountry.Text = _User.Country.CountryName;
            if (_User.Address != "")
                lblAddress.Text = _User.Address;
            lblUserName.Text = _User.UserName;
            if (_User.IsActive)
                lblStatus.Text = "Active";
            else
                lblStatus.Text = "Inactive";
        }

        private async void lnklblUpdateUser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!_HandleLinksClick())
                return;

            frmAddUpdateUser frm = new frmAddUpdateUser(_User.UserID);
            frm.OnUserUpdated += OnUpdateComplete; // to ensure we only update here on an actual update, to save performance
            frm.ShowDialog();
        }

        private async void lnklblDeleteUser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!_HandleLinksClick())
                return;

            if (MaterialMessageBox.Show("Are you sure you want to delete this user?",
                "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (await clsUser.DeleteAsync(_User.UserID))
                {
                    MaterialMessageBox.Show("User deleted successfully.",
                    "Done successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _ResetUserInfo();
                }
                else
                    MaterialMessageBox.Show("User was not deleted as it has data linked to it. Deactivate instead",
                    "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private async void lnklblDeactivateUser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!_HandleLinksClick())
                return;

            if (!_User.IsActive)
            {
                MaterialMessageBox.Show("User is already inactive",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MaterialMessageBox.Show("Are you sure you want to deactivate this user?",
            "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (await _User.DeactivateUserAsync())
                {
                    MaterialMessageBox.Show("User deactivated successfully.",
                    "Done successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUserInfo(_User.UserID);
                }
                else
                    MaterialMessageBox.Show("An error occurred while deactivating the user.",
                    "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private bool _HandleLinksClick()
        {
            if (_User == null)
            {
                MaterialMessageBox.Show("Please ensure a user is selected.",
                "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private async void OnUpdateComplete(object sender, bool IsUpdated)
        {
            if (IsUpdated)
                await LoadUserInfo(_User.UserID);
        }

        private void _RestrictedMode()
        {
            //If the user doesn't have access to change, disable all but updating the password.
            if (!clsGlobalUser.CurrentUser.CheckAccessPermission(clsUser.enPermission.ModifyUsers))
            {
                lnklblUpdateUser.Enabled = false;
                lnklblDeactivateUser.Enabled = false;
                lnklblDeleteUser.Enabled = false;
            }
            else
            {//If the user is the logged in user, allow updating only, not deactivation and deletion. If not, allow all.
                lnklblUpdateUser.Enabled = true;
                if (_User.UserID == clsGlobalUser.CurrentUser.UserID)
                {
                    lnklblDeactivateUser.Enabled = false;
                    lnklblDeleteUser.Enabled = false;
                }
                else
                {
                    lnklblDeactivateUser.Enabled = true;
                    lnklblDeleteUser.Enabled = true;
                }
            }
        }

        private void lnklblChangePassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!_HandleLinksClick())
                return;
            frmChangePassword frm = new frmChangePassword(_User);
            frm.ShowDialog();
        }
    }
}
