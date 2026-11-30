using ParadiseFalls.Global;
using ParadiseFalls.Reservations.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParadiseFalls.Reservations
{
    public partial class frmModifyExistingReservation : Form
    {
        private clsReservation _Reservation;
        public frmModifyExistingReservation(string ReservationNumber)
        {
            InitializeComponent();
            _Reservation = new clsReservation();
            _Reservation.ReservationNumber = ReservationNumber;
        }

        public frmModifyExistingReservation(clsReservation Reservation)
        {
            InitializeComponent();
            this._Reservation = Reservation;
            _FillReservationInfo();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _FillReservationInfo()
        {
            lblConfirmationNumber.Text = _Reservation.ReservationNumber;
            lblFirstName.Text = _Reservation.ReservationGuestDetails.FirstName;
            lblLastName.Text = _Reservation.ReservationGuestDetails.LastName;
            lblEmail.Text = _Reservation.ReservationGuestDetails.Email;
            lblCountry.Text = _Reservation.ReservationGuestDetails.Country.CountryName;
            lblAddress.Text = _Reservation.ReservationGuestDetails.Address;
            lblRooms.Text = _Reservation.TotalRooms.ToString();
            lblAdults.Text = _Reservation.TotalAdults.ToString();
            lblChildren.Text = _Reservation.TotalChildren.ToString();
            lblCheckIn.Text = _Reservation.CheckInDate.ToShortDateString();
            lblCheckOut.Text = _Reservation.CheckOutDate.ToShortDateString();
            lblTotalNights.Text = _Reservation.TotalNights.ToString();
            lblTotalForStay.Text = _Reservation.TotalForStay.ToString();
            lblSpecialRequests.Text = _Reservation.SpecialRequests;
            _FillRooms();
            ctrlCreatedUpdatedAt1.DisplayCreationUpdateInfo(_Reservation.CreationModificationInfo);
        }

        private void _FillRooms()
        {
            flpRooms.Controls.Clear();
            foreach (clsReservationItem ReservationItem in _Reservation.ReservationRooms)
            {
                ctrlRoomShortInfo Room = new ctrlRoomShortInfo(ReservationItem);
                flpRooms.Controls.Add(Room);
            }
        }

        private void _CancelRoomsInUI()
        {
            foreach (ctrlRoomShortInfo Room in flpRooms.Controls)
            {
                if (Room != null)
                {
                    Room.SetToCancelled = true;
                }
            }
        }

        private async void frmModifyExistingReservation_Load(object sender, EventArgs e)
        {
            _Reservation = await clsReservation.FindAsync(_Reservation.ReservationNumber);
            if (_Reservation == null)
            {
                MaterialMessageBox.Show("Could not find a reservation with this reservation number.",
                "Failed.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            _FillReservationInfo();
        }

        private async void btnCancelReservation_Click(object sender, EventArgs e)
        {
            if (await _Reservation.CancelReservationAsync(clsGlobalUser.CurrentUser.UserID))
            {
                ReservationPanel.BackColor = Color.Red;
                btnCancelReservation.Enabled = false;
                btnModifyReservation.Enabled = false;
                btnChangeMembership.Enabled = false;
                btnChangeGuestInfo.Enabled = false;
                _CancelRoomsInUI();
            }
            else
                MaterialMessageBox.Show("Could not cancel this reservation.",
                "Failed.", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
