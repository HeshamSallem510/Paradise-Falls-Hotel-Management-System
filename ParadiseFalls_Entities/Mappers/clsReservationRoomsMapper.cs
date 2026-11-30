using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Entities.Mappers
{
    public class clsReservationRoomsMapper
    {
        public async static Task<List<clsReservationItemDTO>> ToDTO(SqlDataReader Reader)
        {
            Dictionary<int, clsReservationItemDTO> ReservationItemDTOKeyValuePair = new Dictionary<int, clsReservationItemDTO>();

            while (await Reader.ReadAsync())
            {
                int ReservationItemID = Reader.GetInt32(Reader.GetOrdinal("ReservationItemID"));
                clsReservationItemDTO ReservationItemDTO = new clsReservationItemDTO
                (
                    ReservationItemID,
                    Reader.GetInt32(Reader.GetOrdinal("ReservationID")),
                    Reader.GetByte(Reader.GetOrdinal("RoomTypeID")),
                    Reader.GetString(Reader.GetOrdinal("RoomTypeName")),
                    Reader.GetBoolean(Reader.GetOrdinal("IsActive")),
                    Reader.GetByte(Reader.GetOrdinal("Adults")),
                    Reader.GetByte(Reader.GetOrdinal("Children")),
                    new List<clsReservationItemRateDTO>()
                );
                ReservationItemDTOKeyValuePair.Add(ReservationItemID, ReservationItemDTO);
            }

            await Reader.NextResultAsync();

            while (await Reader.ReadAsync())
            {
                clsReservationItemRateDTO ReservationItemRateDTO = new clsReservationItemRateDTO
                (
                    Reader.GetInt32(Reader.GetOrdinal("ReservationRateID")),
                    Reader.GetInt32(Reader.GetOrdinal("ReservationItemID")),
                    Reader.GetDateTime(Reader.GetOrdinal("Night")),
                    Reader.GetDecimal(Reader.GetOrdinal("NightlyRate")),
                    (clsReservationItemRateDTO.enRateType)Reader.GetByte(Reader.GetOrdinal("RateType"))
                );
                if (ReservationItemDTOKeyValuePair.TryGetValue(ReservationItemRateDTO.ReservationItemID, out clsReservationItemDTO
                    ReservationItemDTO))
                {
                    ReservationItemDTO.RoomRates.Add(ReservationItemRateDTO);
                }
            }

            return ReservationItemDTOKeyValuePair.Values.ToList();
        }
    }
}
