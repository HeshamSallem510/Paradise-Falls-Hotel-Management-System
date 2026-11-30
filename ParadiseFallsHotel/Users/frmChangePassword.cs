using ParadiseFalls.Global;
using ParadiseFalls_Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParadiseFalls.Users
{
    public partial class frmChangePassword : Form
    {
        private clsUser _User;
        public frmChangePassword()
        {
            InitializeComponent();
        }

        public frmChangePassword(clsUser User)
        {
            InitializeComponent();
            _User = User;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (clsCryptography.HashPassword(txtCurrentPassword.Text.Trim()) != _User.Password)
            {
                MaterialMessageBox.Show("The current password isn't correct. Please try again.",
                "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtNewPassword.Text.Trim() != txtConfirmNewPassword.Text.Trim())
            {
                MaterialMessageBox.Show("Please ensure new password and confirm new password fields are identical.",
                "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtNewPassword.Text.Trim() == txtCurrentPassword.Text.Trim())
            {
                MaterialMessageBox.Show("Please ensure the new password is different than the current one.",
                "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _User.Password = txtNewPassword.Text.Trim();
            if (await _User.SavePasswordAsync())
            {
                MaterialMessageBox.Show("Updated password successfully.",
                "Done successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            //if the user being updated is the current user, ensure global user is updated too for consistency.
            if (_User.UserID == clsGlobalUser.CurrentUser.UserID)
            {
                clsGlobalUser.CurrentUser = await clsUser.FindAsync(clsGlobalUser.CurrentUser.UserID);
            }
        }
    }
}
