using ParadiseFalls.Global;
using ParadiseFalls.Reservations.Controls;
using ParadiseFalls_Business.Rates;
using ParadiseFalls_Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParadiseFalls.Reservations
{
    public partial class frmMakeaNewReservation : Form
    {
        private clsReservationSession _ReservationSession;

        private int _CurrentStep = 0;
        public frmMakeaNewReservation()
        {
            InitializeComponent();
            InitializeDatePickers();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void InitializeDatePickers()
        {
            // 1) Check-in starts from today
            dtpCheckIn.MinDate = DateTime.Today;
            dtpCheckIn.Value = DateTime.Today;

            // 2) Check-out must be at least one day after
            dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            // Always ensure checkout minimum is +1 day
            dtpCheckOut.MinDate = dtpCheckIn.Value.Date.AddDays(1);

            // If check-in becomes >= checkout, reset checkout
            EnsureCheckOutDateAfterCheckInDate();
        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
            // Prevent invalid checkout manually
            EnsureCheckOutDateAfterCheckInDate();
        }

        private void EnsureCheckOutDateAfterCheckInDate()
        {
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                dtpCheckOut.Value = dtpCheckIn.Value.Date.AddDays(1);
            }
        }

        private void cbNumberOfRooms_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbNumberOfRooms.SelectedIndex)
            {
                case 0:
                    pnlRoom2.Visible = false;
                    pnlRoom3.Visible = false;
                    pnlRoom4.Visible = false;
                    pnlRoom5.Visible = false;
                    break;
                case 1:
                    pnlRoom2.Visible = true;
                    pnlRoom3.Visible = false;
                    pnlRoom4.Visible = false;
                    pnlRoom5.Visible = false;
                    break;
                case 2:
                    pnlRoom2.Visible = true;
                    pnlRoom3.Visible = true;
                    pnlRoom4.Visible = false;
                    pnlRoom5.Visible = false;
                    break;
                case 3:
                    pnlRoom2.Visible = true;
                    pnlRoom3.Visible = true;
                    pnlRoom4.Visible = true;
                    pnlRoom5.Visible = false;
                    break;
                case 4:
                    pnlRoom2.Visible = true;
                    pnlRoom3.Visible = true;
                    pnlRoom4.Visible = true;
                    pnlRoom5.Visible = true;
                    break;
            }
        }

        private void txtRoomAdults_Validated(object sender, EventArgs e)
        {
            TextBox txtbox = (TextBox)sender;
            if (string.IsNullOrEmpty(txtbox.Text) || txtbox.Text.StartsWith("0"))
                errorProvider1.SetError(txtbox, "Invalid value");
            else
                errorProvider1.SetError(txtbox, "");
            HandleDetailsProceedButton();
        }

        private void txtRoomChildren_Validated(object sender, EventArgs e)
        {
            clsUtility.ValidateEmptyTextBox((Control)sender, errorProvider1);
            HandleDetailsProceedButton();
        }

        private void HandleDetailsProceedButton()
        {
            foreach (Control ctrl in pnlDetails.Controls)
            {
                if (ctrl is Panel)
                {
                    if (ctrl.Visible == true)
                    {
                        foreach (Control textbox in ctrl.Controls)
                        {
                            if (textbox is TextBox)
                            {
                                //Adult textboxes have a tag of 1 to distinguish them
                                if (textbox.Tag != null && Convert.ToInt32(textbox.Tag) == 1)
                                {
                                    if (!clsUtility.ValidateEmptyTextBox(textbox, errorProvider1) || textbox.Text.StartsWith("0"))
                                    {
                                        btnProceedDetails.Enabled = false;
                                        return;
                                    }
                                }
                                else
                                {
                                    if (!clsUtility.ValidateEmptyTextBox(textbox, errorProvider1))
                                    {
                                        btnProceedDetails.Enabled = false;
                                        return;
                                    }
                                }
                            }

                        }
                    }
                }
            }
            btnProceedDetails.Enabled = true;
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            //Current step is used to track which tab we are on, and to prevent the user from selecting the tab higher in hierarchy
            //User can only select backward, in that case, we update the current step to reflect the preivous tab, to prevent user from going
            //forward again
            if (e.TabPageIndex > _CurrentStep)
                e.Cancel = true;
            else
                _CurrentStep = e.TabPageIndex;
        }
        //This function fills the occupancy of each room and moves to the rooms tab

        private void btnProceedDetails_Click(object sender, EventArgs e)
        {
            _ResetRoomsTab();
            foreach (Control ctrl in pnlDetails.Controls)
            {
                if (ctrl is Panel && ctrl.Visible)
                {
                    byte adults = 0;
                    byte children = 0;

                    foreach (Control textbox in ctrl.Controls)
                    {
                        if (textbox is TextBox)
                        {
                            if (textbox.Tag != null && Convert.ToInt32(textbox.Tag) == 1)
                                adults = Convert.ToByte(textbox.Text);
                            else if (!string.IsNullOrEmpty(textbox.Text.Trim()))
                                children = Convert.ToByte(textbox.Text);
                        }

                    }

                    _ReservationSession.RequestedRooms.Add(new clsRequestedRoom
                    (
                        adults,
                        children
                    ));
                }
            }
            _CurrentStep++;
            tabControl1.SelectedIndex++;
            _GetRoomsAvailability();
            _FillRequiredRoomsPanel();
        }
        //This function fills the layout panel with room controls

        private async void _GetRoomsAvailability()
        {
            List<clsRoomType> Rooms = await clsRoomType.GetRoomTypesAvailability(dtpCheckIn.Value, dtpCheckOut.Value);
            foreach (clsRoomType room in Rooms)
            {
                ctrlRoom RoomControl = new ctrlRoom(room);
                //If there's no current guest selected, disable the special rate.
                if (clsGlobalGuest.CurrentGuest == null)
                    RoomControl.DisableParadiseDiscount();
                //Subscribe to the click event, so each rate click fires the onrateselected function
                RoomControl.OnRateSelected += OnRoomSelect;
                RoomControl.OnRoomRemoved += OnRoomDeselect;
                flpRooms.Controls.Add(RoomControl);
            }
            _DecideWhetherToShowOrHideRates();
        }
        //This function fills the rooms and the corresponding occupancy for each

        private void _FillRequiredRoomsPanel()
        {
            lblRoomsRequired.Text = _ReservationSession.RequestedRooms.Count.ToString();
            int x = 6;
            for (int i = 0; i < _ReservationSession.RequestedRooms.Count; i++)
            {
                Label lbl = new Label();

                lbl.AutoSize = true;
                lbl.Location = new Point(x, 12);
                lbl.Font = new Font("Roboto", 10, FontStyle.Regular);

                lbl.Text = $"{_ReservationSession.RequestedRooms[i].Adults}A, {_ReservationSession.RequestedRooms[i].Children}C";

                pnlRequestedRooms.Controls.Add(lbl);

                x += 50;
            }
        }
        //This function fires on rate selection

        private void OnRoomSelect(ctrlRoom Room, List<clsRate> NightlyRates)
        {
            //We disable for last selected room before selecting a new one
            _DisableDeselectionButtonForLastSelectedRoom();
            clsRequestedRoom RequestedRoom = _ReservationSession.GetNextUnassignedRoom();
            //Ensures we show the deselection button
            RequestedRoom.SelectedRoom = Room;
            //Placed after assigning the selected room to avoid an exception
            RequestedRoom.SelectedRoom.Deselect = true;
            RequestedRoom.SelectedRates = NightlyRates;
            Room.roomType.AvailableRooms--;
            _UpdateUIOnSelect(Room);
        }

        private void OnRoomDeselect(ctrlRoom Room)
        {
            //This gets the room we are deselecting
            clsRequestedRoom LastRoom = _ReservationSession.GetLastAssignedRoom();
            //Ensures we hide the deselection button, placed before nullifying the selected room to avoid an exception
            LastRoom.SelectedRoom.Deselect = false;
            LastRoom.SelectedRoom = null;
            LastRoom.SelectedRates = new List<clsRate>();
            Room.roomType.AvailableRooms++;
            //We enable for last selected room after deselecting the current one and nullifying it
            _EnableDeselectionButtonForRoomBeforeLastSelectedRoom();
            _UpdateUIOnDeselect(Room);
        }
        //This function fills the selected rooms label upon each selection

        private void _UpdateUIOnSelect(ctrlRoom Room)
        {
            //Updates the total price
            lblTotalPrice.Text = $"{_ReservationSession.TotalPrice:F2} EGP";
            //Updates available rooms
            Room.lblAvailableRooms.Text = Room.roomType.AvailableRooms.ToString();
            _UpdateSelectedRoomsLabel();
            _CheckIfAllowedToProceedToConfirmTab();
        }

        private void _UpdateUIOnDeselect(ctrlRoom Room)
        {
            //Updates the total price
            lblTotalPrice.Text = $"{_ReservationSession.TotalPrice:F2} EGP";
            Room.lblAvailableRooms.Text = Room.roomType.AvailableRooms.ToString();
            _UpdateSelectedRoomsLabel();
            _CheckIfAllowedToProceedToConfirmTab();
        }

        private void _UpdateSelectedRoomsLabel()
        {
            //Ensures we show the names of the rooms
            StringBuilder sb = new StringBuilder();
            foreach (clsRequestedRoom RequestedRoom in _ReservationSession.RequestedRooms)
            {
                if (RequestedRoom.SelectedRoom != null)
                {
                    if (sb.Length > 0)
                        sb.Append(", ");
                    sb.Append(RequestedRoom.SelectedRoom.roomType.RoomTypeName);
                }
            }
            lblSelectedRooms.Text = sb.ToString();
        }

        private void _CheckIfAllowedToProceedToConfirmTab()
        {
            //If we selected all required rooms, disable further selections
            if (_ReservationSession.IsComplete)
            {
                _HideAllRates();
                btnProceedRooms.Enabled = true;
            }
            // If not, disable proceed button
            else
            {
                _DecideWhetherToShowOrHideRates();
                btnProceedRooms.Enabled = false;
            }
        }

        private void _HideAllRates()
        {
            foreach (ctrlRoom Room in flpRooms.Controls)
            {
                Room.ShowRatesPanel = false;
            }
        }

        private void _DisableDeselectionButtonForLastSelectedRoom()
        {
            //This function ensures we hide the deselection button for the last room we selected, upon a new selection
            clsRequestedRoom LastRoom = _ReservationSession.GetLastAssignedRoom();
            if (LastRoom != null)
            {
                LastRoom.SelectedRoom.Deselect = false;
            }
        }

        private void _EnableDeselectionButtonForRoomBeforeLastSelectedRoom()
        {
            //This function ensures we show the deselection button for the room before the room we deselected
            //Already nullified the room we are deselecting, so the method shall bring the room before it
            clsRequestedRoom LastRoom = _ReservationSession.GetLastAssignedRoom();
            if (LastRoom != null)
            {
                LastRoom.SelectedRoom.Deselect = true;
            }
        }

        private void _DecideWhetherToShowOrHideRates()
        {
            //If current selection occupancy exceeds the occupancy of a room, disable the option to select this room
            //If no available rooms for that rooms anymore, hide it. 
            clsRequestedRoom NextRoom = _ReservationSession.GetNextUnassignedRoom();
            if (NextRoom != null)
            {
                foreach (ctrlRoom Room in flpRooms.Controls)
                {
                    if (Room.roomType.Occupancy < NextRoom.Occupancy || Room.roomType.AvailableRooms <= 0)
                        Room.ShowRatesPanel = false;
                    else
                        Room.ShowRatesPanel = true;
                }
            }
        }

        private void _ResetRoomsTab()
        {
            _ReservationSession = new clsReservationSession();
            flpRooms.Controls.Clear();
            lblTotalPrice.Text = "0";
            lblSelectedRooms.Text = "";
            pnlRequestedRooms.Controls.Clear();
        }

        private async void btnProceedRooms_Click(object sender, EventArgs e)
        {
            _CurrentStep++;
            tabControl1.SelectedIndex++;
            await _FillConfirmTab();
        }

        private async Task _FillConfirmTab()
        {
            Task FillCountriesTask = clsUtility.FillCountriesInComboBox(cbCountry);
            lblRooms.Text = _ReservationSession.RequestedRooms.Count.ToString();
            lblAdults.Text = _ReservationSession.AllAdults.ToString();
            lblChildren.Text = _ReservationSession.AllChildren.ToString();
            lblCheckIn.Text = dtpCheckIn.Value.ToShortDateString();
            lblCheckOut.Text = dtpCheckOut.Value.ToShortDateString();
            await FillCountriesTask;
            if (clsGlobalGuest.CurrentGuest != null)
            {
                txtFirstName.Text = clsGlobalGuest.CurrentGuest.FirstName;
                txtLastName.Text = clsGlobalGuest.CurrentGuest.LastName;
                txtEmail.Text = clsGlobalGuest.CurrentGuest.Email;
                txtPhoneNumber.Text = clsGlobalGuest.CurrentGuest.GetPreferredPhoneNumber?.PhoneNumber;
                cbCountry.SelectedItem = cbCountry.FindString(clsGlobalGuest.CurrentGuest.Country.CountryName);
                txtAddress.Text = clsGlobalGuest.CurrentGuest.Address;
            }
            lblTotal.Text = $"{_ReservationSession.TotalPrice:F2} EGP";
            txtFirstName.Focus();
        }

        private void _ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            clsUtility.ValidateEmptyTextBox((Control)sender, errorProvider1);
        }

        private bool _EnsureEmailCorrectFormat()
        {
            if (!clsUtility.IsValidEmail(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "Please ensure email is in correct format");
                return false;
            }
            else
            {
                errorProvider1.SetError(txtEmail, "");
            }
            return true;
        }

        private bool _EnsureCreditCardCorrectFormat(Control sender, EventArgs e)
        {
            if (sender.Text.Length < 13)
            {
                errorProvider1.SetError(sender, "Credit Card number is too short");
                return false;
            }
            else
            {
                errorProvider1.SetError(sender, "");
                return true;
            }
        }

        private bool _EnsureCVVCorrectFormat(Control sender, EventArgs e)
        {
            if (sender.Text.Length < 3)
            {
                errorProvider1.SetError(sender, "CVV is too short");
                return false;
            }
            else
            {
                errorProvider1.SetError(sender, "");
                return true;
            }
        }
        
        private bool _EnsureExpYearCorrectFormat(Control sender, EventArgs e)
        {
            int currentyear = int.Parse(DateTime.Now.ToString("yy"));
            if (int.TryParse(sender.Text.Trim(), out int enteredyear))
            {
                if (enteredyear < currentyear || enteredyear > currentyear + 10)
                {
                    errorProvider1.SetError(sender, "Year is invalid");
                    return false;
                }
                else
                {
                    errorProvider1.SetError(sender, "");
                    return true;
                }
            }
            return false;

        }

        private bool _EnsureExpMonthCorrectFormat(Control sender, EventArgs e)
        {
            int currentmonth = int.Parse(DateTime.Now.ToString("MM"));
            int currentyear = int.Parse(DateTime.Now.ToString("yy"));

            if (int.TryParse(sender.Text.Trim(), out int enteredmonth) && int.TryParse(txtExpiryYear.Text.Trim(), out int enteredyear))
            {
                if ((enteredyear == currentyear && enteredmonth < currentmonth) || enteredmonth > 12)
                {
                    errorProvider1.SetError(sender, "Date is invalid");
                    return false;
                }
                else
                {
                    errorProvider1.SetError(sender, "");
                    return true;
                }
            }

            return false;
        }

        private void txtEmail_Validated(object sender, EventArgs e)
        {
            _EnsureEmailCorrectFormat();
        }

        private void txtCreditCard_Validated(object sender, EventArgs e)
        {
            _EnsureCreditCardCorrectFormat((Control)sender, e);
        }

        private void txtCVV_Validated(object sender, EventArgs e)
        {
            _EnsureCVVCorrectFormat((Control)sender, e);
        }

        private void txtCreditCard_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsUtility.HandleNumberEntering(sender, e);
        }

        private void txtCVV_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsUtility.HandleNumberEntering(sender, e);
        }

        private void txtExpiryYear_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsUtility.HandleNumberEntering(sender, e);
        }

        private void txtExpiryYear_Validated(object sender, EventArgs e)
        {
            _EnsureExpYearCorrectFormat((Control)sender, e);
        }

        private void txtExpiryMonth_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsUtility.HandleNumberEntering(sender, e);
        }

        private void txtExpiryMonth_Validated(object sender, EventArgs e)
        {
            _EnsureExpMonthCorrectFormat((Control)sender, e);
        }

        private async void btnConfirm_Click(object sender, EventArgs e)
        {
            if (!clsUtility.ValidateTextBoxes(pnlGuestInfo, errorProvider1) ||
                !clsUtility.ValidateTextBoxes(pnlGuestCC, errorProvider1) || !_EnsureEmailCorrectFormat() ||
                !_EnsureCreditCardCorrectFormat(txtCreditCard, null) || !_EnsureExpYearCorrectFormat(txtExpiryYear, null)
                || !_EnsureExpMonthCorrectFormat(txtExpiryMonth, null)
                || !_EnsureCVVCorrectFormat(txtCVV, null))
            {
                MaterialMessageBox.Show("Please ensure all fields are valid",
            "Cannot confirm", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            clsReservation Reservation = new clsReservation();
            Reservation.CheckInDate = dtpCheckIn.Value;
            Reservation.CheckOutDate = dtpCheckOut.Value;
            Reservation.SpecialRequests = txtNotes.Text.Trim();
            if (clsGlobalGuest.CurrentGuest != null)
                Reservation.GuestMembershipID = clsGlobalGuest.CurrentGuest.GuestID;
            Reservation.Mode = clsReservation.enMode.AddNew;
            Reservation.ReservationStatus.StatusID = clsReservationStatus.enStatusID.Confirmed;
            Reservation.CreationModificationInfo.CreatedAt = DateTime.Now;
            Reservation.CreationModificationInfo.CreatedByUserID = clsGlobalUser.CurrentUser.UserID;
            Reservation.ReservationGuestDetails.FirstName = txtFirstName.Text.Trim();
            Reservation.ReservationGuestDetails.LastName = txtLastName.Text.Trim();
            Reservation.ReservationGuestDetails.Email = txtEmail.Text.Trim();
            Reservation.ReservationGuestDetails.Address = txtAddress.Text.Trim();
            Reservation.ReservationGuestDetails.Country.CountryID = Convert.ToInt16(cbCountry.SelectedIndex + 1);
            foreach (clsRequestedRoom RequestedRoom in _ReservationSession.RequestedRooms)
            {
                clsReservationItem ReservationItem = new clsReservationItem();
                ReservationItem.RoomTypeID = RequestedRoom.SelectedRoom.roomType.RoomTypeID;
                ReservationItem.RoomTypeName = RequestedRoom.SelectedRoom.roomType.RoomTypeName;
                ReservationItem.IsActive = true;
                ReservationItem.Adults = RequestedRoom.Adults;
                ReservationItem.Children = RequestedRoom.Children;
                foreach (clsRate Rate in RequestedRoom.SelectedRates)
                {
                    clsReservationItemRate ReservationItemRate = new clsReservationItemRate();
                    ReservationItemRate.Night = Rate.CheckInDate;
                    ReservationItemRate.NightlyRate = Rate.Rate;
                    //will be refactored when option to book with points is added.
                    ReservationItemRate.RateType = clsReservationItemRate.enRateType.Money;
                    ReservationItem.RoomRates.Add(ReservationItemRate);
                }
                Reservation.ReservationRooms.Add(ReservationItem);
            }
            if (await Reservation.SaveAsync())
            {
                MaterialMessageBox.Show("Reservation completed.",
                "Success.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmModifyExistingReservation frm = new frmModifyExistingReservation(Reservation.ReservationNumber);
                frm.Show();
                this.Close();
            }
            else
                MaterialMessageBox.Show("An error occurred while saving.",
                "Error.", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
