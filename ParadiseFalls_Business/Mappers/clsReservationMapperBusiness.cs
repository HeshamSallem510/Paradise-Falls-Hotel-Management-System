using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Business.Mappers
{
    public static class clsReservationMapperBusiness
    {
        public static clsReservationDTO ToDTO(clsReservation Reservation)
        {
            clsReservationStatusDTO ReservationStatusDTO = new clsReservationStatusDTO
            (
                clsReservationStatusDTO.enStatusID.Confirmed
            );
            //Updated by and updated at are -1 and null in add new mode.
            clsCreationModificationInfoDTO CreationModificationDTO = new clsCreationModificationInfoDTO
            (
                Reservation.CreationModificationInfo.CreatedByUserID,
                Reservation.CreationModificationInfo.UpdatedByUserID,
                Reservation.CreationModificationInfo.CreatedAt,
                Reservation.CreationModificationInfo.UpdatedAt
            );
            clsCountryDTO CountryDTO = new clsCountryDTO
            (
                Reservation.ReservationGuestDetails.Country.CountryID
            );
            clsReservationGuestDetailsDTO ReservationGuestDetailsDTO = new clsReservationGuestDetailsDTO
            (
                Reservation.ReservationGuestDetails.GuestIDNoMembership,
                Reservation.ReservationGuestDetails.FirstName,
                Reservation.ReservationGuestDetails.LastName,
                Reservation.ReservationGuestDetails.Email,
                Reservation.ReservationGuestDetails.Address,
                CountryDTO
            );
            List<clsReservationItemDTO> ReservationRooms = new List<clsReservationItemDTO>();
            foreach (clsReservationItem ReservationItem in Reservation.ReservationRooms)
            {
                List<clsReservationItemRateDTO> RoomRates = new List<clsReservationItemRateDTO>();
                foreach (clsReservationItemRate ReservationItemRate in ReservationItem.RoomRates)
                {
                    clsReservationItemRateDTO ReservationItemRateDTO = new clsReservationItemRateDTO
                    (
                        ReservationItemRate.Night,
                        ReservationItemRate.NightlyRate,
                        (clsReservationItemRateDTO.enRateType)ReservationItemRate.RateType
                    );
                    RoomRates.Add( ReservationItemRateDTO );
                }
                clsReservationItemDTO ReservationItemDTO = new clsReservationItemDTO
                (
                    ReservationItem.RoomTypeID,
                    ReservationItem.RoomTypeName,
                    ReservationItem.IsActive,
                    ReservationItem.Adults,
                    ReservationItem.Children,
                    RoomRates
                );
                ReservationRooms.Add( ReservationItemDTO );
            }
            clsReservationDTO ReservationDTO = new clsReservationDTO
            (
                -1, 
                Reservation.ReservationNumber,
                Reservation.CheckInDate,
                Reservation.CheckOutDate,
                Reservation.SpecialRequests,
                Reservation.GuestMembershipID,
                ReservationStatusDTO,
                CreationModificationDTO,
                ReservationGuestDetailsDTO,
                ReservationRooms
            );
            return ReservationDTO;
        }

    }
}
