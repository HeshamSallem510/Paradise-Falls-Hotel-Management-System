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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ParadiseFalls.Person
{

    public partial class ctrlAddUpdatePerson : UserControl
    {
        private List<PhoneNumberRow> _phoneRows;
        internal enum enMode { AddNew = 0, Update = 1 };

        internal enMode Mode;

        internal clsPerson _Person;

        private class PhoneNumberRow
        {
            public Label lblPhoneNumber { get; set; }
            public Label lblCountryCode { get; set; }
            public RadioButton rbPreferred { get; set; }
            public System.Windows.Forms.Button btnUpdate { get; set; }

            public int PhoneIndex;
        }
        public ctrlAddUpdatePerson()
        {
            InitializeComponent();
        }

        private void _ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            clsUtility.ValidateEmptyTextBox((Control)sender, errorProvider1);
        }

        private async void ctrlAddUpdatePerson_Load(object sender, EventArgs e)
        {
            await clsUtility.FillCountriesInComboBox(cbCountry);
            _PopulatePhoneNumbersRows();
        }

        //This checks if email is not empty, but will not set an error again as it should have been set already by validating property
        //Checks if there's any other person with this email address, and whether email is in correct format.

        private async Task<bool> ValidateEmailAsync()
        {
            string email = txtEmail.Text.Trim();

            if (!clsUtility.ValidateEmptyTextBox(txtEmail, errorProvider1))
            {
                return false;
            }

            if (!clsUtility.IsValidEmail(email))
            {
                errorProvider1.SetError(txtEmail, "Please enter the email in a correct format.");
                return false;
            }

            //We send here no personID to make checking general. 
            if (Mode == enMode.AddNew)
            {
                if (await clsPerson.IsEmailExist(txtEmail.Text.Trim(), -1))
                {
                    errorProvider1.SetError(txtEmail, "This email is used already. Please enter a different email.");
                    return false;
                }
            }
            //Here, a personID is sent to check if the email address is used by anyone else other than current person.
            else
            {
                if (await clsPerson.IsEmailExist(txtEmail.Text.Trim(), _Person.PersonID))
                {
                    errorProvider1.SetError(txtEmail, "This email is used already. Please enter a different email.");
                    return false;
                }
            }

            errorProvider1.SetError(txtEmail, null);
            return true;
        }
        private async void txtEmail_Validated(object sender, EventArgs e)
        {
            await ValidateEmailAsync();
        }

        private void _PopulatePhoneNumbersRows()
        {
            // We fill the relevant phone number rows with each other for ease of access and update
            _phoneRows = new List<PhoneNumberRow>()
            {
                new PhoneNumberRow()
                {
                    lblPhoneNumber = lblPhoneNumber1,
                    lblCountryCode = lblCountryCode1,
                    rbPreferred = rbPreferred1,
                    btnUpdate = btnUpdatePhoneNumber1
                },
                new PhoneNumberRow()
                {
                    lblPhoneNumber = lblPhoneNumber2,
                    lblCountryCode = lblCountryCode2,
                    rbPreferred = rbPreferred2,
                    btnUpdate = btnUpdatePhoneNumber2
                },
                new PhoneNumberRow()
                {
                    lblPhoneNumber = lblPhoneNumber3,
                    lblCountryCode = lblCountryCode3,
                    rbPreferred = rbPreferred3,
                    btnUpdate = btnUpdatePhoneNumber3
                },
                new PhoneNumberRow()
                {
                    lblPhoneNumber = lblPhoneNumber4,
                    lblCountryCode = lblCountryCode4,
                    rbPreferred = rbPreferred4,
                    btnUpdate = btnUpdatePhoneNumber4
                },
                new PhoneNumberRow()
                {
                    lblPhoneNumber = lblPhoneNumber5,
                    lblCountryCode = lblCountryCode5,
                    rbPreferred = rbPreferred5,
                    btnUpdate = btnUpdatePhoneNumber5
                }
            };
        }
        
        internal void LoadPersonInfo(clsPerson Person)
        {
            _Person = Person;
            txtFirstName.Text = Person.FirstName;
            txtLastName.Text = Person.LastName;
            txtEmail.Text = Person.Email;
            if (Person.Address != "")
                txtAddress.Text = Person.Address;
            cbCountry.SelectedItem = cbCountry.FindString(Person.Country.CountryName);
            //This will pull up the corresponding creation and modification info. 
            ctrlCreatedUpdatedAt1.DisplayCreationUpdateInfo(Person.CreationModificationInfo);
            FillPhoneNumbers();
        }

        internal void FillPhoneNumbers()
        { // Fill phone numbers into corresponding rows
            if (_Person.PhoneNumbers != null)
            {
                for (int i = 0; i < _Person.PhoneNumbers.Count; i++)
                {
                    _phoneRows[i].lblPhoneNumber.Text = _Person.PhoneNumbers[i].PhoneNumber;
                    _phoneRows[i].lblCountryCode.Text = _Person.PhoneNumbers[i].CountryCode.CountryCode;
                    _phoneRows[i].rbPreferred.Checked = _Person.PhoneNumbers[i].IsPreferred;
                    _phoneRows[i].PhoneIndex = i;
                    _phoneRows[i].btnUpdate.Enabled = true;
                }
                btnAddNewPhoneNumber.Enabled = _Person.PhoneNumbers.Count < _phoneRows.Count;
            }
        }

        private void btnUpdatePhoneNumber_Click(object sender, EventArgs e)
        { // We here get the corresponding label, through it, we get the phone number object from person class, and send it
            // to update form.
            PhoneNumberRow row = null;

            foreach (PhoneNumberRow PhoneRow in _phoneRows)
            {
                if (PhoneRow.btnUpdate == (System.Windows.Forms.Button)sender)
                {
                    row = PhoneRow;
                    break;
                }
            }
            if (row == null)
                return;
            int index = row.PhoneIndex;
            frmAddUpdatePhoneNumber form = new frmAddUpdatePhoneNumber(_Person.PhoneNumbers[index], _Person.PhoneNumbers);
            form.ShowDialog();
            _Person.UpdatePreferredPhoneNumber(index);
            FillPhoneNumbers();
        }

        private void _FrmOnPhoneNumberAdded(object sender, clsPhoneNumber phone)
        {
            // sender is frmAddUpdatePhoneNumber
            // phone is the created clsPhoneNumber object // we send index of newly inserted item
            _Person.PhoneNumbers.Add(phone);
            _Person.UpdatePreferredPhoneNumber(_Person.PhoneNumbers.Count - 1);
            // refresh UI
            FillPhoneNumbers();

        }

        private void btnAddNewPhoneNumber_Click(object sender, EventArgs e)
        {
            frmAddUpdatePhoneNumber frm = new frmAddUpdatePhoneNumber(_Person.PhoneNumbers);
            //subscribe to get phone number from the form.
            frm.OnPhoneNumberAdded += _FrmOnPhoneNumberAdded;
            frm.ShowDialog();
        }

        internal async Task<bool> ValidateAllControlsAsync()
        { //ensures we check the special validations for the email.
            return clsUtility.ValidateTextBoxes(pnlTextBoxes, errorProvider1) && await ValidateEmailAsync();
        }

        internal void Save()
        {
            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.Country.CountryID = Convert.ToInt16(cbCountry.SelectedIndex + 1);
            if (Mode == enMode.AddNew)
            {
                _Person.CreationModificationInfo.CreatedByUserID = clsGlobalUser.CurrentUser.UserID;
                _Person.CreationModificationInfo.CreatedAt = DateTime.Now;
            }
            else
            {
                _Person.CreationModificationInfo.UpdatedByUserID = clsGlobalUser.CurrentUser.UserID;
                _Person.CreationModificationInfo.UpdatedAt = DateTime.Now;
            }
        }

        internal void UpdateCreationModification()
        {
            ctrlCreatedUpdatedAt1.DisplayCreationUpdateInfo(_Person.CreationModificationInfo);
        }
    }

}
