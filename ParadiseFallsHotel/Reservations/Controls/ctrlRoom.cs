using ParadiseFalls.Global;
using ParadiseFalls_Business.Rates;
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
    public partial class ctrlRoom : UserControl
    {
        public clsRoomType roomType { get; set; }
        public ctrlRoom(clsRoomType roomtype)
        {
            InitializeComponent();
            roomType = roomtype;
            _FillRoomControl();
        }

        public event Action<ctrlRoom, List<clsRate>> OnRateSelected;
        public event Action<ctrlRoom> OnRoomRemoved;
        //We get corresponding room control, rates per night based on the rate type. 
        protected virtual void RateSelected(ctrlRoom Room, List<clsRate> ChosenRatesType)
        {
            Action<ctrlRoom, List<clsRate>> handler = OnRateSelected;
            if (handler != null)
                handler(Room, ChosenRatesType);
        }

        protected virtual void RoomRemoved(ctrlRoom Room)
        {
            Action<ctrlRoom> handler = OnRoomRemoved;
            if (handler != null)
                handler(Room);
        }

        public bool Deselect
        {
            get => btnDeselect.Visible;
            set => btnDeselect.Visible = value;
        }

        public bool ShowRatesPanel
        {
            get => pnlRates.Enabled;
            set => pnlRates.Enabled = value;
        }

        private void _FillRoomControl()
        {
            if (roomType != null)
            {
                pbRoomPicture.ImageLocation = roomType.ImagePath;
                lblRoomName.Text = roomType.RoomTypeName;
                txtRoomDescription.Text = roomType.RoomDescription;
                btnStandardRate.Text = $"Standard Rate - {roomType.RoomRates.AverageBestAvailableRateForStay:F2}";
                btnParadiseDiscount.Text = $"Paradise Discount - {roomType.RoomRates.AverageMembershipRateForStay:F2}";
                lblOccupancy.Text = roomType.Occupancy.ToString();
                lblAvailableRooms.Text = roomType.AvailableRooms.ToString();
            }
        }

        public void DisableParadiseDiscount()
        {
            btnParadiseDiscount.Enabled = false;
        }

        private void btnStandardRate_Click(object sender, EventArgs e)
        {
            RateSelected(this, roomType.RoomRates.GetNightlyBestAvailableRates);
        }

        private void btnParadiseDiscount_Click(object sender, EventArgs e)
        {
            RateSelected(this, roomType.RoomRates.GetNightlyMembershipRates);
        }

        private void btnDeselect_Click(object sender, EventArgs e)
        {
            RoomRemoved(this);
        }

    }
}
