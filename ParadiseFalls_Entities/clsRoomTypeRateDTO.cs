using ParadiseFalls_Entities.Rates;

namespace ParadiseFalls_Entities
{
    public class clsRoomTypeRateDTO
    {
        public byte RoomTypeID { get; set; }
        public List<clsRateDTO> RateDTOs { get; set; } = new List<clsRateDTO>();
    }
}
