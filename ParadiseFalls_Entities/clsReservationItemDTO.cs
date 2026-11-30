using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Entities
{
    public class clsReservationItemDTO
    {
        public int ReservationItemID { get; set; }
        public int ReservationID { get; set; }
        public int RoomTypeID { get; set; }
        public string RoomTypeName { get; set; }
        public bool IsActive { get; set; }
        public byte Adults { get; set; }
        public byte Children { get; set; }
        public List<clsReservationItemRateDTO> RoomRates { get; set; }
        //This is for add new mode
        public clsReservationItemDTO(int RoomTypeID, string RoomTypeName, bool IsActive, byte Adults, byte Children,
            List<clsReservationItemRateDTO> RoomRates) 
        {
            this.RoomTypeID = RoomTypeID;
            this.RoomTypeName = RoomTypeName;
            this.IsActive = IsActive;
            this.Adults = Adults;
            this.Children = Children;
            this.RoomRates = RoomRates;
        }

        //This is for find mode
        public clsReservationItemDTO(int ReservationItemID, int ReservationID,
            int RoomTypeID, string RoomTypeName, bool IsActive, byte Adults, byte Children,
            List<clsReservationItemRateDTO> RoomRates)
        {
            this.ReservationItemID = ReservationItemID;
            this.ReservationID = ReservationID;
            this.RoomTypeID = RoomTypeID;
            this.RoomTypeName = RoomTypeName;
            this.IsActive = IsActive;
            this.Adults = Adults;
            this.Children = Children;
            this.RoomRates = RoomRates;
        }
    }
}
