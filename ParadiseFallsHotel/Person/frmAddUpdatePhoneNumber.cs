using ParadiseFalls.Global;
using ParadiseFalls_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParadiseFalls.Person
{
    public partial class frmAddUpdatePhoneNumber : Form
    {
        public event Action<object, clsPhoneNumber> OnPhoneNumberAdded;

        private clsPhoneNumber phoneNumber;

        private List<clsPhoneNumber> _PhoneNumbers;
        //Add new mode
        public frmAddUpdatePhoneNumber(List<clsPhoneNumber> PhoneNumbers)
        {
            InitializeComponent();
            _PhoneNumbers = PhoneNumbers;
        }
        //Update mode
        public frmAddUpdatePhoneNumber(clsPhoneNumber PhoneNumber, List<clsPhoneNumber> PhoneNumbers)
        {
            InitializeComponent();
            phoneNumber = PhoneNumber;
            _PhoneNumbers = PhoneNumbers;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPhoneNumber.Text.Trim()))
            {
                errorProvider1.SetError((Control)txtPhoneNumber, "This field is required!");
                return;
            }
            else
                errorProvider1.SetError((Control)sender, null);
            //phone number for person has to be unique
            if (_PhoneNumbers != null &&
                _PhoneNumbers.Any(p => p != phoneNumber && p.PhoneNumber == txtPhoneNumber.Text.Trim() &&
                p.CountryCode.CountryCodeID == cbCountryCode.SelectedIndex + 1))
            {
                MaterialMessageBox.Show("Phone Number has to be unique. Please enter a unique phone number.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // if update mode, we modify the phone number directly. 
            if (phoneNumber != null)
            {
                phoneNumber.PhoneNumber = txtPhoneNumber.Text.Trim();
                phoneNumber.CountryCode.CountryCode = cbCountryCode.SelectedItem.ToString();
                phoneNumber.CountryCode.CountryCodeID = Convert.ToInt16(cbCountryCode.SelectedIndex + 1);
                //This to ensure that we have one preferred phone number per account. If phone number is already preferred, 
                //we can't change this. We have to make another phone number preferred.
                phoneNumber.IsPreferred = (phoneNumber.IsPreferred) ? true : chkIsPreferred.Checked; 
                MaterialMessageBox.Show("Phone Number Updated. To complete the update, save from outside.",
    "Done Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }//if add new, we create a new one. 
            else
            {

                phoneNumber = new clsPhoneNumber();
                phoneNumber.PhoneNumber = txtPhoneNumber.Text.Trim();
                phoneNumber.CountryCode.CountryCodeID = Convert.ToInt16(cbCountryCode.SelectedIndex + 1);
                //If the list is empty, there's no phone numbers, this one has to be preferred.
                //Safety check.
                if (_PhoneNumbers != null && _PhoneNumbers.Count == 0)
                    phoneNumber.IsPreferred = true;
                else
                    phoneNumber.IsPreferred = chkIsPreferred.Checked;
                phoneNumber.CountryCode.CountryCode = cbCountryCode.SelectedItem.ToString();
                PhoneNumberAdded(phoneNumber);
                MaterialMessageBox.Show("Phone Number added. To complete the adding, save from outside.",
"Done Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void txtPhoneNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsUtility.HandleNumberEntering(sender, e);
        }

        internal async Task FillCountryCodesInComboBox()
        {
            List<string> Countries = await clsCountryCode.GetAllCountryCodesAsync();

            if (Countries != null)
            {
                foreach (string Country in Countries)
                {
                    cbCountryCode.Items.Add(Country);
                }
                cbCountryCode.SelectedItem = "+20";
            }
        }

        protected virtual void PhoneNumberAdded(clsPhoneNumber phoneNumber)
        {
            Action<object, clsPhoneNumber> handler = OnPhoneNumberAdded;
            if (handler != null)
            {
                handler(this, phoneNumber);
            }
        }

        private async void frmAddUpdatePhoneNumber_Load(object sender, EventArgs e)
        {
            await FillCountryCodesInComboBox();
            if (phoneNumber != null)
            {
                txtPhoneNumber.Text = phoneNumber.PhoneNumber;
                cbCountryCode.SelectedItem = phoneNumber.CountryCode.CountryCode;
                chkIsPreferred.Checked = phoneNumber.IsPreferred;
            }
            if (_PhoneNumbers != null && _PhoneNumbers.Count == 0)
                chkIsPreferred.Checked = true;
        }

        private void chkIsPreferred_CheckedChanged(object sender, EventArgs e)
        {// one preferred phone number is required per account.
            if (!chkIsPreferred.Checked && phoneNumber != null && phoneNumber.IsPreferred)
            {
                MaterialMessageBox.Show(
                    "One preferred phone number is required per account. Update another phone number to preferred instead.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                chkIsPreferred.Checked = true;
            }
            if (!chkIsPreferred.Checked && _PhoneNumbers != null && _PhoneNumbers.Count == 0)
            {
                MaterialMessageBox.Show(
                    "First phone number has to be preferred.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                chkIsPreferred.Checked = true;
            }
        }
    }
}
