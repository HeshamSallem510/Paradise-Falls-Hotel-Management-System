using Microsoft.VisualBasic.ApplicationServices;
using ParadiseFalls.Global;
using ParadiseFalls.Person;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParadiseFalls.Guest
{
    public partial class frmAddUpdateGuest : Form
    {
        public event Action<object, clsGuest> OnGuestUpdated;

        private int _GuestID;

        private clsGuest _Guest;

        public frmAddUpdateGuest()
        {
            InitializeComponent();
            ctrlAddUpdatePerson1.Mode = ctrlAddUpdatePerson.enMode.AddNew;
            _Guest = new clsGuest();
        }

        public frmAddUpdateGuest(int GuestID)
        {
            InitializeComponent();
            _GuestID = GuestID;
            ctrlAddUpdatePerson1.Mode = ctrlAddUpdatePerson.enMode.Update;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddUpdateGuest_Load(object sender, EventArgs e)
        {
            ctrlAddUpdatePerson1._Person = _Guest;
            if (ctrlAddUpdatePerson1.Mode == ctrlAddUpdatePerson.enMode.Update)
                _LoadData();
        }

        private async void _LoadData()
        {
            _Guest = await clsGuest.FindByGuestIDAsync(_GuestID);

            if (_Guest == null)
            {
                MaterialMessageBox.Show("No guest found!",
                "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlAddUpdatePerson1.LoadPersonInfo(_Guest);

            lblAddUpdateGuest.Text = "Update Guest";
            lblLoyaltyNumber.Text = _Guest.LoyaltyNumber;
        }

        protected virtual void RaiseOnGuestUpdatedComplete(object sender, clsGuest Guest)
        {
            Action<object, clsGuest> handler = OnGuestUpdated;
            if (handler != null)
                handler(sender, Guest);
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
            //To ensure it is the exact moment the user presses the button. 
            if (_Guest.Mode == clsPerson.enMode.AddNew)
                _Guest.EnrollmentDate = DateTime.Now;

            if (await _Guest.SaveAsync())
            {
                lblLoyaltyNumber.Text = _Guest.LoyaltyNumber;
                ctrlAddUpdatePerson1.Mode = ctrlAddUpdatePerson.enMode.Update;
                lblAddUpdateGuest.Text = "Update Guest";
                //I only update the creation and modification info upon successfully saving.
                ctrlAddUpdatePerson1.UpdateCreationModification();
                if (OnGuestUpdated != null)
                    RaiseOnGuestUpdatedComplete(this, _Guest);
                MaterialMessageBox.Show("Guest saved successfully",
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
            return true;
        }
    }
}
