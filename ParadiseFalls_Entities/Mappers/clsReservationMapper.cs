using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Entities.Mappers
{
    public class clsReservationMapper
    {
        public static clsReservationDTO ToDTO(SqlDataReader Reader)
        {
            clsCountryDTO CountryDTO = new clsCountryDTO
            (
                Reader.GetInt16(Reader.GetOrdinal("CountryID")),
                Reader.GetString(Reader.GetOrdinal("CountryName"))
            );
            clsCreationModificationInfoDTO CreationInfoDTO = new clsCreationModificationInfoDTO
            (
                Reader.GetInt32(Reader.GetOrdinal("CreatedByUserID")),
                Reader.IsDBNull(Reader.GetOrdinal("UpdatedByUserID"))
                ? -1 : Reader.GetInt32(Reader.GetOrdinal("UpdatedByUserID")),
                Reader.GetDateTime(Reader.GetOrdinal("CreatedAt")),
                Reader.IsDBNull(Reader.GetOrdinal("UpdatedAt"))
                ? null : Reader.GetDateTime(Reader.GetOrdinal("UpdatedAt"))
            );
            clsReservationStatusDTO ReservationStatusDTO = new clsReservationStatusDTO
            (
                (clsReservationStatusDTO.enStatusID)Reader.GetByte(Reader.GetOrdinal("StatusID"))
            );
            
            clsReservationGuestDetailsDTO ReservationGuestDetailsDTO = new clsReservationGuestDetailsDTO
            (
                Reader.GetInt32(Reader.GetOrdinal("GuestIDNoMembership")),
                Reader.GetString(Reader.GetOrdinal("FirstName")),
                Reader.GetString(Reader.GetOrdinal("LastName")),
                Reader.GetString(Reader.GetOrdinal("Email")),
                Reader.IsDBNull(Reader.GetOrdinal("Address"))
                ? "" : Reader.GetString(Reader.GetOrdinal("Address")),
                CountryDTO
            );
            clsReservationDTO ReservationDTO = new clsReservationDTO
            (
                Reader.GetInt32(Reader.GetOrdinal("ReservationID")),
                Reader.GetString(Reader.GetOrdinal("ReservationNumber")),
                Reader.GetDateTime(Reader.GetOrdinal("CheckInDate")),
                Reader.GetDateTime(Reader.GetOrdinal("CheckOutDate")),
                Reader.GetString(Reader.GetOrdinal("SpecialRequests")),
                Reader.IsDBNull(Reader.GetOrdinal("GuestID")) ? -1 : Reader.GetInt32(Reader.GetOrdinal("GuestID")),
                ReservationStatusDTO,
                CreationInfoDTO,
                ReservationGuestDetailsDTO,
                new List<clsReservationItemDTO>()
            );
            return ReservationDTO;
        }
    }
}
