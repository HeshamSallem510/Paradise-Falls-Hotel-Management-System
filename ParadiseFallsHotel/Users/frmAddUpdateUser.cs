using ParadiseFalls.Global;
using ParadiseFalls.Person;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace ParadiseFalls.Users
{
    public partial class frmAddUpdateUser : Form
    {
        public event Action<object, bool> OnUserUpdated;

        private int _UserID;

        private clsUser _User;  
        public frmAddUpdateUser()
        {
            InitializeComponent();
            ctrlAddUpdatePerson1.Mode = ctrlAddUpdatePerson.enMode.AddNew;
            _User = new clsUser();
        }

        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            ctrlAddUpdatePerson1.Mode = ctrlAddUpdatePerson.enMode.Update;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            _FillPermissionsInComboBox();
            ctrlAddUpdatePerson1._Person = _User;
            if (ctrlAddUpdatePerson1.Mode == ctrlAddUpdatePerson.enMode.Update)
                _LoadData();
        }

        private void _ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            clsUtility.ValidateEmptyTextBox((Control)sender, errorProvider1);
        }

        private async Task<bool> ValidateUserNameAsync()
        {
            string username = txtUserName.Text.Trim();

            if (!clsUtility.ValidateEmptyTextBox(txtUserName, errorProvider1))
            {
                return false;
            }

            //We send here no userID to make checking general. 
            if (ctrlAddUpdatePerson1.Mode == ctrlAddUpdatePerson.enMode.AddNew)
            {
                if (await clsUser.IsUserNameExist(txtUserName.Text.Trim(), -1))
                {
                    errorProvider1.SetError(txtUserName, "This username is used already. Please enter a different username.");
                    return false;
                }
            }
            //Here, a userID is sent to check if the username is used by anyone else other than current user.
            else
            {
                if (await clsUser.IsUserNameExist(txtUserName.Text.Trim(), _User.UserID))
                {
                    errorProvider1.SetError(txtUserName, "This username is used already. Please enter a different username.");
                    return false;
                }
            }

            errorProvider1.SetError(txtUserName, "");
            return true;
        }

        private async void txtUserName_Validated(object sender, EventArgs e)
        {
            await ValidateUserNameAsync();
        }

        private async void _LoadData()
        {
            _User = await clsUser.FindAsync(_UserID);

            if (_User == null)
            {
                MaterialMessageBox.Show("No user found!",
                "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlAddUpdatePerson1.LoadPersonInfo(_User);

            lblAddUpdateUser.Text = "Update User";
            txtUserName.Text = _User.UserName;
            cbPermissions.SelectedItem = _User.Permission;
            chkIsActive.Checked = _User.IsActive;
            lblUserID.Text = _UserID.ToString();
            //If we are updating the current user, we cannot deactivate it.
            if (_User.UserID == clsGlobalUser.CurrentUser.UserID)
            {
                chkIsActive.Enabled = false;
                cbPermissions.Enabled = false;
            }
        }

        private void _FillPermissionsInComboBox()
        {
            cbPermissions.DataSource = Enum.GetValues(typeof(clsUser.enPermission));
            cbPermissions.SelectedItem = clsUser.enPermission.CheckInOut;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            //don't forget updating display creation modification
            if (!await _ValidateAllControlsAsync())
            {
                MaterialMessageBox.Show("Please ensure all fields are valid.",
                "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ctrlAddUpdatePerson1.Save();
            _User.UserName = txtUserName.Text.Trim();
            _User.IsActive = chkIsActive.Checked;
            _User.Permission = (clsUser.enPermission)cbPermissions.SelectedItem;
            if (!string.IsNullOrEmpty(txtPassword.Text.Trim()))
                _User.Password = txtPassword.Text.Trim();

            if (await _User.SaveAsync())
            {
                lblUserID.Text = _User.UserID.ToString();
                ctrlAddUpdatePerson1.Mode = ctrlAddUpdatePerson.enMode.Update;
                lblAddUpdateUser.Text = "Update User";
                //I only update the creation and modification info upon successfully saving.
                ctrlAddUpdatePerson1.UpdateCreationModification();
                if (OnUserUpdated != null)
                    RaiseOnUserUpdatedComplete(this, true);
                MaterialMessageBox.Show("User saved successfully",
                "Saved Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MaterialMessageBox.Show("An error occurred while saving.",
                "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        
        private async Task<bool> _ValidateAllControlsAsync()
        {
            if (!await ctrlAddUpdatePerson1.ValidateAllControlsAsync())
            {
                return false;
            }
            //If update mode, textbox can be empty. If add new, user has to fill it. 

            return clsUtility.ValidateTextBoxes(pnlTextBoxes, errorProvider1) && await ValidateUserNameAsync();
        }

        protected virtual void RaiseOnUserUpdatedComplete(object sender, bool IsUpdated)
        {
            Action<object, bool> handler = OnUserUpdated;
            if (handler != null)
                handler(sender, IsUpdated);
        }
    }
}
