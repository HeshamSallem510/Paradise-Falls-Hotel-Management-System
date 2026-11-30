using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Business
{//This class represents a room in the reservation.
    public class clsReservationItem
    {
        public int ReservationItemID { get; set; }
        public int ReservationID { get; set; }
        public int RoomTypeID { get; set; }
        public string RoomTypeName { get; set; }
        public bool IsActive { get; set; }
        public byte Adults {  get; set; }
        public byte Children { get; set; }
        public List<clsReservationItemRate> RoomRates { get; set; }

        public decimal AvgNightlyRate => RoomRates.Average(RoomRate => RoomRate.NightlyRate);
        public decimal TotalRate => RoomRates.Sum(RoomRate => RoomRate.NightlyRate);
        public clsReservationItem()
        {
            ReservationItemID = -1;
            ReservationID = -1;
            RoomTypeID = -1;
            RoomTypeName = "";
            IsActive = true;
            Adults = 1;
            Children = 0;
            RoomRates = new List<clsReservationItemRate>();
        }
        //This constructor is for find mode
        public clsReservationItem(clsReservationItemDTO ReservationDTO)
        {
            ReservationItemID = ReservationDTO.ReservationItemID;
            ReservationID = ReservationDTO.ReservationID;
            RoomTypeID = ReservationDTO.RoomTypeID;
            RoomTypeName = ReservationDTO.RoomTypeName;
            IsActive = ReservationDTO.IsActive;
            Adults = ReservationDTO.Adults;
            Children = ReservationDTO.Children;
            RoomRates = new List<clsReservationItemRate>();
            foreach (clsReservationItemRateDTO ReservationItemRateDTO in ReservationDTO.RoomRates)
            {
                RoomRates.Add(new clsReservationItemRate(ReservationItemRateDTO));
            }
        }

    }
}
