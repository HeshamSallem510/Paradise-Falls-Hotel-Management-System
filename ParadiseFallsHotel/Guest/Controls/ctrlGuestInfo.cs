

using Microsoft.VisualBasic.ApplicationServices;
using ParadiseFalls.Global;

namespace ParadiseFalls.Guest.Controls
{
    public partial class ctrlGuestInfo : UserControl
    {
        public event Action<object, bool> OnGuestFound;
        public ctrlGuestInfo()
        {
            InitializeComponent();
        }

        public async Task LoadGuestInfoByLoyaltyNumber(string LoyaltyNumber)
        {
            clsGlobalGuest.CurrentGuest = await clsGuest.FindByLoyaltyNumberAsync(LoyaltyNumber);

            if (clsGlobalGuest.CurrentGuest == null)
            {
                _ResetGuestInfo();
                MaterialMessageBox.Show("No Guest with this Loyalty Number was found.",
                "Try again.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillGuestInfo();
            if (OnGuestFound != null)
                RaiseOnGuestUpdatedComplete(this, true);
        }

        public async Task LoadGuestInfoByEmail(string Email)
        {
            clsGlobalGuest.CurrentGuest = await clsGuest.FindByEmailAsync(Email);

            if (clsGlobalGuest.CurrentGuest == null)
            {
                _ResetGuestInfo();
                MaterialMessageBox.Show("No Guest with this email was found.",
                "Try again.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillGuestInfo();
            if (OnGuestFound != null)
                RaiseOnGuestUpdatedComplete(this, true);
        }

        public void LoadGuestInfoByObject()
        {
            //The current guest is already referenced, will fill right away. 
            _FillGuestInfo();
            //ensure buttons outside are handled. 
            if (OnGuestFound != null)
                RaiseOnGuestUpdatedComplete(this, true);
        }

        private void _ResetGuestInfo()
        {
            lblFullName.Text = "-";
            lblEmail.Text = "-";
            lblAddress.Text = "-";
            lblParadiseRewards.Text = "-";
            lblEnrollmentDate.Text = "-";
            lblTier.Text = "-";
            lblTotalPoints.Text = "-";
            lblTotalNights.Text = "-";
            lblPhone.Text = "-";
            clsGlobalGuest.CurrentGuest = null;
            //we put it here to ensure even if user clicks reset, we send the flag as well.
            if (OnGuestFound != null)
                RaiseOnGuestUpdatedComplete(this, false);
        }

        private void _FillGuestInfo()
        {
            lblFullName.Text = clsGlobalGuest.CurrentGuest.FullName;
            lblEmail.Text = clsGlobalGuest.CurrentGuest.Email;
            if (clsGlobalGuest.CurrentGuest.Address != "")
                lblAddress.Text = clsGlobalGuest.CurrentGuest.Address;
            lblParadiseRewards.Text = clsGlobalGuest.CurrentGuest.LoyaltyNumber;
            lblEnrollmentDate.Text = clsGlobalGuest.CurrentGuest.EnrollmentDate.ToShortDateString();
            lblTier.Text = clsGlobalGuest.CurrentGuest.Membership.Tier.TierName;
            lblTotalPoints.Text = clsGlobalGuest.CurrentGuest.TotalPoints.ToString();
            lblTotalNights.Text = clsGlobalGuest.CurrentGuest.Membership.NumberOfNights.ToString();
            ctrlCreatedUpdatedAt1.DisplayCreationUpdateInfo(clsGlobalGuest.CurrentGuest.CreationModificationInfo);
            if (clsGlobalGuest.CurrentGuest.PhoneNumbers != null)
            {
                for (int i = 0; i < clsGlobalGuest.CurrentGuest.PhoneNumbers.Count; i++)
                {
                    if (clsGlobalGuest.CurrentGuest.PhoneNumbers[i].IsPreferred)
                    {
                        lblPhone.Text = clsGlobalGuest.CurrentGuest.PhoneNumbers[i].PhoneNumber;
                        break;
                    }
                }
            }
        }

        protected virtual void RaiseOnGuestUpdatedComplete(object sender, bool IsFound)
        {
            Action<object, bool> handler = OnGuestFound;
            if (handler != null)
                handler(sender, IsFound);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            _ResetGuestInfo();
        }


    }
}
