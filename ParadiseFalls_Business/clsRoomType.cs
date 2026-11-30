
using ParadiseFalls_Business.Rates;

namespace ParadiseFalls_Business
{
    public class clsRoomType
    {
        public byte RoomTypeID { get; set; }
        public string RoomTypeName { get; set; }
        public string RoomDescription { get; set; }
        public byte Occupancy { get; set; }
        public string ImagePath { get; set; }
        public clsRoomTypeRate RoomRates { get; set; }
        public int AvailableRooms { get; set; }

        public clsRoomType(byte RoomTypeID, string RoomTypeName, string RoomDescription, byte Occupancy, string ImagePath, int AvailableRooms)
        {
            this.RoomTypeID = RoomTypeID;
            this.RoomTypeName = RoomTypeName;
            this.RoomDescription = RoomDescription;
            this.Occupancy = Occupancy;
            this.ImagePath = ImagePath;
            RoomRates = new clsRoomTypeRate();
            this.AvailableRooms = AvailableRooms;
        }

        public static async Task<List<clsRoomType>> GetRoomTypesAvailability(DateTime RequestedCheckIn, DateTime RequestedCheckOut)
        {
            Task<List<clsRoomType>> t1 = GetRoomTypes(RequestedCheckIn, RequestedCheckOut);
            Task<Dictionary<byte, clsRoomTypeRate>> t2 = clsRoomTypeRate.GetRoomsRates(RequestedCheckIn, RequestedCheckOut);

            await Task.WhenAll(t1, t2);

            List<clsRoomType> RoomTypes = await t1 ?? new List<clsRoomType>();
            Dictionary<byte, clsRoomTypeRate> Rates = await t2 ?? new Dictionary<byte, clsRoomTypeRate>();

            return AttachRatesToRoomTypes(RoomTypes, Rates);
        }

        private static List<clsRoomType> AttachRatesToRoomTypes(List<clsRoomType> RoomTypes, Dictionary<byte, clsRoomTypeRate> RoomsRates)
        {
            foreach (clsRoomType RoomType in RoomTypes)
            {
                if (RoomsRates.TryGetValue(RoomType.RoomTypeID, out clsRoomTypeRate item))
                {
                    RoomType.RoomRates = item;
                }

            }

            return RoomTypes;
        }

        public static async Task<List<clsRoomType>> GetRoomTypes(DateTime RequestedCheckIn, DateTime RequestedCheckOut)
        {
            List<clsRoomTypeDTO> RoomTypeDTOs = await clsRoomTypeDataAccess.GetRoomTypes(RequestedCheckIn, RequestedCheckOut);
            return _ToclsRoomType(RoomTypeDTOs);
        }

        private static List<clsRoomType> _ToclsRoomType(List<clsRoomTypeDTO> RoomTypeDTOs)
        {
            List<clsRoomType> RoomTypes = new List<clsRoomType>();
            foreach (clsRoomTypeDTO RoomTypeDTO in RoomTypeDTOs)
            {
                clsRoomType RoomType = new clsRoomType
                (
                    RoomTypeDTO.RoomTypeID,
                    RoomTypeDTO.RoomTypeName,
                    RoomTypeDTO.RoomDescription,
                    RoomTypeDTO.Occupancy,
                    RoomTypeDTO.ImagePath,
                    RoomTypeDTO.AvailableRooms
                );
                RoomTypes.Add(RoomType);
            }
            return RoomTypes;
        }

    }
}
