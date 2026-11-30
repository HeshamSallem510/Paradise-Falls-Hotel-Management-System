
using ParadiseFalls.Global;
using ParadiseFalls_Common;
using System.ComponentModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ParadiseFalls.Login
{
    public partial class frmLogin : Form
    {
        private string _HashedPassword = null;
        private bool _IsPasswordLoadedFromRegistry = false; // flag to indicate whether password was retrieved from registry.

        public frmLogin()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateAllControls())
            {
                MaterialMessageBox.Show("Please fill all required fields.",
                "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _SetFocusToUserNameTextBox();
                return;
            }
            if (txtUsername.Text.Trim().ToLower() == "system")
            {
                MaterialMessageBox.Show("Could not find a user with this username, please try a different username.",
                "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _SetFocusToUserNameTextBox();
                return;
            }
            clsUser User = await clsUser.FindAsync(txtUsername.Text.Trim());
            // If password is null, means it was not obtained from the registry, or password was entered 
            //so we get it from the textbox.
            if (_HashedPassword == null)
            {
                _HashedPassword = txtPassword.Text.Trim(); // will have to hash it to match password coming from database in this case.
                _HashedPassword = clsCryptography.HashPassword(_HashedPassword);
            }

            if (User != null)
            {
                if (User.Password != _HashedPassword)
                {
                    MaterialMessageBox.Show("Incorrect password, please try again.",
                    "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _HashedPassword = null;
                    txtPassword.Focus();
                    return;
                }
                if (chkRememberMe.Checked)
                    clsCredentialManager.SaveCredentials(txtUsername.Text.Trim(), _HashedPassword);
                else
                    clsCredentialManager.DeleteCredentials();
                if (!User.IsActive)
                {
                    MaterialMessageBox.Show("Your user is inactive. Please contact your adminstraitor.",
                    "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _SetFocusToUserNameTextBox();
                    return;
                }
                clsGlobalUser.CurrentUser = User;
                this.Hide();
                frmMain main = new frmMain(this);
                main.ShowDialog();
            }
            else
            {
                MaterialMessageBox.Show("Could not find a user with this username, please try a different username.",
                    "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _SetFocusToUserNameTextBox();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            // If successful, means last login user pressed "remember me". //Password comes from registry hashed.
            string UserName = null;
            if (clsCredentialManager.ReadCredentials(ref UserName, ref _HashedPassword))
            {
                txtUsername.Text = UserName;
                txtPassword.Text = new string('0', 8);
                _IsPasswordLoadedFromRegistry = true;
                chkRememberMe.Checked = true;
            }
            else
            {
                chkRememberMe.Checked = false;
                _IsPasswordLoadedFromRegistry = false;
            }
            _SetFocusToUserNameTextBox();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            //If password was obtained from registry, and user tries to edit upon it, we empty the whole textbox to make 
            //them start again, as the previous password in textbox was just a placeholder, not the real one.
            if (_IsPasswordLoadedFromRegistry)
            {
                _IsPasswordLoadedFromRegistry = false;
                _HashedPassword = null;
                txtPassword.Clear();
                if (!char.IsControl(e.KeyChar))
                    txtPassword.Text.Append(e.KeyChar);
            }
        }

        private void _ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            clsUtility.ValidateEmptyTextBox((Control)sender, errorProvider1);
        }

        private bool ValidateAllControls()
        {
            return clsUtility.ValidateTextBoxes(pnlTextBoxes, errorProvider1);
        }

        private void _SetFocusToUserNameTextBox()
        {
            txtUsername.Focus();
        }

        private void chkRememberMe_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkRememberMe.Checked)
                clsCredentialManager.DeleteCredentials();
        }

    }
}
