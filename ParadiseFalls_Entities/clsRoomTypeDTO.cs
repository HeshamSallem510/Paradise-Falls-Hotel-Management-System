using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Entities
{
    public class clsRoomTypeDTO
    {
        public byte RoomTypeID { get; set; }
        public string RoomTypeName { get; set; }
        public string RoomDescription { get; set; }
        public byte Occupancy { get; set; }
        public string ImagePath { get; set; }
        public int AvailableRooms { get; set; }
        //no need to put room rates as we map/attach them in the business class
        public clsRoomTypeDTO (byte RoomTypeID, string RoomTypeName, string RoomDescription, byte Occupancy, string ImagePath, int AvailableRooms)
        {
            this.RoomTypeID = RoomTypeID;
            this.RoomTypeName = RoomTypeName;
            this.RoomDescription = RoomDescription;
            this.Occupancy = Occupancy;
            this.ImagePath = ImagePath;
            this.AvailableRooms = AvailableRooms;
        }
    }
}
