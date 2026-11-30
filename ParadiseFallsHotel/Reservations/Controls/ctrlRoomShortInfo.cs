using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParadiseFalls.Reservations.Controls
{
    public partial class ctrlRoomShortInfo : UserControl
    {
        clsReservationItem _ReservationItem;
        public ctrlRoomShortInfo()
        {
            InitializeComponent();
        }

        public bool SetToCancelled
        {
            set => lblActiveCancelled.Text = "Cancelled";
        }

        public ctrlRoomShortInfo(clsReservationItem ReservationItem)
        {
            InitializeComponent();
            _ReservationItem = ReservationItem;
            _FillRoomInfo();
        }

        private void _FillRoomInfo()
        {
            lblActiveCancelled.Text = _ReservationItem.IsActive == true ? "Active" : "Cancelled";
            lblRoomName.Text = _ReservationItem.RoomTypeName;
            lblAdults.Text = _ReservationItem.Adults.ToString();
            lblChildren.Text = _ReservationItem.Children.ToString();
            lblNightlyRate.Text = _ReservationItem.AvgNightlyRate.ToString();
            lblTotalRate.Text = _ReservationItem.TotalRate.ToString();
        }
    }
}
