using ParadiseFalls_Business;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ParadiseFalls.Global
{
    internal static class clsUtility
    {
        //Will return true if valid, false if not.
        public static bool ValidateEmptyTextBox(Control sender, ErrorProvider errorProvider)
        {
            errorProvider.SetError(sender, "");
            if (string.IsNullOrEmpty(sender.Text.Trim()))
            {
                errorProvider.SetError(sender, "This field is required!");
                return false;
            }
            else
            {
                errorProvider.SetError(sender, "");
            }
            return true;
        }
        //This will essentially receive a panel full of textboxes, loop over them, and call errors. 
        public static bool ValidateTextBoxes(Control container, ErrorProvider errorProvider)
        {
            bool isValid = true;

            foreach (Control ctrl in container.Controls)
            {
                if (ctrl is MaterialTextBox2)
                {
                    errorProvider.SetError(ctrl, "");
                    if (string.IsNullOrEmpty(ctrl.Text.Trim()))
                    {
                        errorProvider.SetError(ctrl, "This field is required!");
                        //ensures that we return false even if we have only one error, but still loop over all textboxes.
                        isValid = false;
                    }
                    else
                    {
                        errorProvider.SetError(ctrl, "");
                    }
                }
            }
            return isValid;
        }
        public static bool IsValidEmail(string emailAddress)
        {
            var pattern = @"^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$";

            var regex = new Regex(pattern);

            return regex.IsMatch(emailAddress);
        }

        //This function ensures user can only enter numbers in numbers desginated fields
        public static void HandleNumberEntering(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        public static bool CheckAccessRights(clsUser.enPermission Permission)
        {
            if (!clsGlobalUser.CurrentUser.CheckAccessPermission(Permission))
            {
                MaterialMessageBox.Show("You do not have access to this feature.",
                "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else
                return true;
        }

        internal static async Task FillCountriesInComboBox(MaterialComboBox cbCountry)
        {
            List<string> Countries = await clsCountry.GetAllCountriesAsync();

            if (Countries != null)
            {
                foreach (string Country in Countries)
                {
                    cbCountry.Items.Add(Country);
                }
                cbCountry.SelectedItem = "Egypt";
            }

        }

    }
}
