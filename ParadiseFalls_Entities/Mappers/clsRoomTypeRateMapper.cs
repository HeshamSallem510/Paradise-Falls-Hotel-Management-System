using Microsoft.Identity.Client;
using ParadiseFalls_Entities.Rates;
using System.Reflection.PortableExecutable;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ParadiseFalls_Entities.Mappers
{
    public class clsRoomTypeRateMapper
    {
        public static async Task<Dictionary<byte, clsRoomTypeRateDTO>> ToDTO(SqlDataReader Reader)
        {
            Dictionary<byte, clsRoomTypeRateDTO> dict = new Dictionary<byte, clsRoomTypeRateDTO>();

            while (await Reader.ReadAsync())
            {
                DateTime CheckInDate = Reader.GetDateTime(Reader.GetOrdinal("CheckInDate"));
                byte RoomTypeID = Reader.GetByte(Reader.GetOrdinal("RoomTypeID"));

                if (!dict.TryGetValue(RoomTypeID, out var item))
                {
                    item = new clsRoomTypeRateDTO
                    {
                        RoomTypeID = RoomTypeID
                    };
                    dict.Add(RoomTypeID, item);
                }

                item.RateDTOs.AddRange(new clsRateDTO[]
                {
                    new clsBestAvailableRateDTO
                    {
                        Rate = Reader.GetDecimal(Reader.GetOrdinal("BestAvailableRate")),
                        CheckInDate = CheckInDate,
                        RateType = clsRateDTO.enRateType.BestAvailable
                    },
                    new clsMembershipRateDTO
                    {
                        Rate = Reader.GetDecimal(Reader.GetOrdinal("MembershipRate")),
                        CheckInDate = CheckInDate,
                        RateType = clsRateDTO.enRateType.Membership
                    },
                    new clsPointsRateDTO
                    {
                        Rate = Reader.GetDecimal(Reader.GetOrdinal("PointsRate")),
                        CheckInDate = CheckInDate,
                        RateType = clsRateDTO.enRateType.Points
                    }
                });
            }

            return dict;
        }
    }
}
