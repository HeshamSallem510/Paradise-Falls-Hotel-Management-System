using ParadiseFalls.Global;
using ParadiseFalls.Guest;
using ParadiseFalls.Login;
using ParadiseFalls.Person;
using ParadiseFalls.Reservations;
using ParadiseFalls.Users;
using System.Diagnostics.Eventing.Reader;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ParadiseFallsHotel
{
    public partial class frmMain : Form
    {
        private frmLogin _frmLogin;
        public frmMain(frmLogin Login)
        {
            InitializeComponent();
            _frmLogin = Login;
        }

        private void btnFindExistingReservation_Click(object sender, EventArgs e)
        {
            if (!clsUtility.CheckAccessRights(clsUser.enPermission.BookAndModify))
                return;
            frmFindExistingReservation frm = new frmFindExistingReservation();
            frm.ShowDialog();
        }

        private void btnOtherUsers_Click(object sender, EventArgs e)
        {
            if (!clsUtility.CheckAccessRights(clsUser.enPermission.ModifyUsers))
                return;
            frmUsersOptions frm = new frmUsersOptions();
            frm.ShowDialog();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            clsGlobalUser.CurrentUser = null;
            _frmLogin.Show(); // we send the login form so that we can call it again here.
            this.Close();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            gbOptions.Text = "Welcome, " + clsGlobalUser.CurrentUser.FirstName;
        }

        private void btnCurrentUser_Click(object sender, EventArgs e)
        {
            frmFindUser frm = new frmFindUser(clsGlobalUser.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            if (!clsUtility.ValidateEmptyTextBox(txtSearchLoyaltyNumberEmail, errorProvider1))
            {
                return;
            }

            else if (txtSearchLoyaltyNumberEmail.Text.All(char.IsDigit))
            {
                await ctrlGuestInfo1.LoadGuestInfoByLoyaltyNumber(txtSearchLoyaltyNumberEmail.Text.Trim());
            }
            else
            {
                if (!clsUtility.IsValidEmail(txtSearchLoyaltyNumberEmail.Text.Trim()))
                {
                    errorProvider1.SetError(txtSearchLoyaltyNumberEmail, "Please enter the email in a correct format.");
                    return;
                }
                else
                    errorProvider1.SetError(txtSearchLoyaltyNumberEmail, null);
                await ctrlGuestInfo1.LoadGuestInfoByEmail(txtSearchLoyaltyNumberEmail.Text.Trim());
            }
        }

        private void ctrlGuestInfo1_OnGuestFound(object obj, bool IsFound)
        {
            if (IsFound)
            {
                ctrlGuestInfo1.Visible = true;
                btnManageParadiseRewards.Visible = true;
                btnUpdateParadiseRewards.Visible = true;
                btnSearch.Visible = false;
                txtSearchLoyaltyNumberEmail.Visible = false;
                btnEnrollinParadiseRewards.Visible = false;
            }
            else
            {
                btnSearch.Visible = true;
                txtSearchLoyaltyNumberEmail.Visible = true;
                btnEnrollinParadiseRewards.Visible = true;
                ctrlGuestInfo1.Visible = false;
                btnManageParadiseRewards.Visible = false;
                btnUpdateParadiseRewards.Visible = false;
            }
        }

        private void btnUpdateParadiseRewards_Click(object sender, EventArgs e)
        {
            frmAddUpdateGuest frm = new frmAddUpdateGuest(clsGlobalGuest.CurrentGuest.GuestID);
            frm.OnGuestUpdated += OnGuestAddedUpdated;
            frm.ShowDialog();
        }

        private void btnEnrollinParadiseRewards_Click(object sender, EventArgs e)
        {
            frmAddUpdateGuest frm = new frmAddUpdateGuest();
            frm.OnGuestUpdated += OnGuestAddedUpdated;
            frm.ShowDialog();
        }

        private void OnGuestAddedUpdated(object sender, clsGuest Guest)
        {
            // ensure we fill it into ctrl guest info
            clsGlobalGuest.CurrentGuest = Guest;
            ctrlGuestInfo1.LoadGuestInfoByObject();
        }

        private void btnMakeNewReservation_Click(object sender, EventArgs e)
        {
            if (!clsUtility.CheckAccessRights(clsUser.enPermission.BookAndModify))
                return;
            frmMakeaNewReservation frm = new frmMakeaNewReservation();
            frm.ShowDialog();
        }
    }
}
